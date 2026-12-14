using RimMind.Application.Features.GameEvents;
using RimMind.Personality.Comps;
using RimMind.Presentation.Api;
using RimWorld;
using Verse;

namespace RimMind.Personality.Patches
{
    /// <summary>
    /// Subscribes RimMind-Personality to Core's canonical <see cref="RimMindAPI.GameEvents"/> bus
    /// and humanlike ThingComp registry so Personality installs zero duplicate Harmony patches.
    /// </summary>
    internal static class PersonalityGameEventHandlers
    {
        private const string IncidentOccurredKey = "RimMind.Personality.Trigger.IncidentOccurred";

        internal static void Register(string ownerModId)
        {
            RimMindAPI.GameEvents.RegisterHumanlikeComp<CompProperties_AIPersonality>(ownerModId);
            RimMindAPI.GameEvents.UnsubscribeByOwner(ownerModId);
            RimMindAPI.GameEvents.Subscribe<SkillLevelUpGameEvent>(ownerModId, OnSkillLevelUp);
            RimMindAPI.GameEvents.Subscribe<HediffAddedGameEvent>(ownerModId, OnHediffAdded);
            RimMindAPI.GameEvents.Subscribe<PawnKilledGameEvent>(ownerModId, OnPawnKilled);
            RimMindAPI.GameEvents.Subscribe<IncidentExecutedGameEvent>(ownerModId, OnIncidentExecuted);
        }

        private static void OnSkillLevelUp(SkillLevelUpGameEvent evt)
        {
            if (evt == null) return;
            var settings = RimMindPersonalityMod.CurrentSettings;
            if (!settings.enablePersonality) return;

            if (!PersonalityTriggerPolicy.ShouldTriggerSkill(
                    settings.enableSkillTrigger,
                    preLevelWasCaptured: true,
                    evt.OldLevel,
                    evt.NewLevel))
            {
                return;
            }

            var pawn = evt.PawnRef as Pawn ?? RimMindPawnLookup.FindPawnByNumber(evt.PawnId);
            if (pawn == null || !RimMindPawnLookup.IsActiveSpawnedColonist(pawn)) return;

            string skillLabel = !string.IsNullOrEmpty(evt.SkillLabel) ? evt.SkillLabel! : evt.SkillDefName;
            PersonalityTriggerHelper.TriggerForPawn(
                pawn,
                RimMindAPI.Text.TrOr(
                    "RimMind.Personality.Trigger.SkillUp",
                    "{0} skill increased to level {1} ({2}→{3})",
                    skillLabel,
                    evt.NewLevel,
                    evt.OldLevel,
                    evt.NewLevel),
                TriggerEventType.Skill);
        }

        private static void OnHediffAdded(HediffAddedGameEvent evt)
        {
            if (evt == null) return;
            var settings = RimMindPersonalityMod.CurrentSettings;
            if (!settings.enablePersonality) return;

            var pawn = evt.PawnRef as Pawn ?? RimMindPawnLookup.FindPawnByNumber(evt.PawnId);
            if (!PersonalityTriggerPolicy.ShouldTriggerInjury(
                    settings.enableInjuryTrigger,
                    hasHediff: true,
                    evt.IsBad,
                    evt.Severity,
                    PersonalityTriggerPolicy.IsEligible(pawn)))
            {
                return;
            }

            string partLabel = !string.IsNullOrEmpty(evt.PartLabel)
                ? evt.PartLabel!
                : RimMindAPI.Text.TrOr("RimMind.Personality.Trigger.FullBody", "full body");
            string hediffLabel = !string.IsNullOrEmpty(evt.HediffLabelCap)
                ? evt.HediffLabelCap!
                : (!string.IsNullOrEmpty(evt.HediffLabel) ? evt.HediffLabel : evt.HediffDefName);
            PersonalityTriggerHelper.TriggerForPawn(
                pawn!,
                RimMindAPI.Text.TrOr(
                    "RimMind.Personality.Trigger.Contracted",
                    "Suffered {0} ({1})",
                    hediffLabel,
                    partLabel),
                TriggerEventType.Injury);
        }

        private static void OnPawnKilled(PawnKilledGameEvent evt)
        {
            if (evt == null) return;
            var settings = RimMindPersonalityMod.CurrentSettings;
            if (!settings.enablePersonality || !settings.enableDeathTrigger) return;
            if (evt.RelatedColonistIds == null || evt.RelatedColonistIds.Count == 0) return;

            var killedPawn = evt.DeadPawnRef as Pawn;
            string killedName = !string.IsNullOrEmpty(evt.DeadPawnName)
                ? evt.DeadPawnName
                : (killedPawn?.Name != null ? killedPawn.Name.ToStringShort : (killedPawn?.LabelShort ?? "Colonist"));

            for (int i = 0; i < evt.RelatedColonistIds.Count; i++)
            {
                var pawn = RimMindPawnLookup.FindPawnByNumber(evt.RelatedColonistIds[i]);
                if (pawn == null || pawn == killedPawn || !PersonalityTriggerPolicy.IsEligible(pawn))
                    continue;

                string relLabel = string.Empty;
                var rel = pawn.relations?.DirectRelations;
                if (rel != null && killedPawn != null)
                {
                    for (int r = 0; r < rel.Count; r++)
                    {
                        if (rel[r].otherPawn == killedPawn)
                        {
                            relLabel = rel[r].def?.LabelCap.RawText ?? rel[r].def?.defName ?? string.Empty;
                            break;
                        }
                    }
                }

                PersonalityTriggerHelper.TriggerForPawn(
                    pawn,
                    RimMindAPI.Text.TrOr(
                        "RimMind.Personality.Trigger.RelationDeath",
                        "{0} {1} died",
                        relLabel,
                        killedName),
                    TriggerEventType.Death);
            }
        }

        private static void OnIncidentExecuted(IncidentExecutedGameEvent evt)
        {
            if (evt == null) return;
            var settings = RimMindPersonalityMod.CurrentSettings;
            if (!settings.enablePersonality) return;

            var targetMap = evt.TargetRef as Map;
            if (!PersonalityTriggerPolicy.ShouldTriggerIncident(
                    executionSucceeded: true,
                    settings.enableIncidentTrigger,
                    targetIsMap: targetMap != null,
                    evt.CategoryDefName))
            {
                return;
            }

            string incidentLabel = !string.IsNullOrEmpty(evt.IncidentLabel)
                ? evt.IncidentLabel!
                : ((evt.IncidentDefRef as IncidentDef)?.LabelCap.RawText ?? evt.IncidentDefName);
            string context = RimMindAPI.Text.TrOr(IncidentOccurredKey, "Incident occurred: {0}", incidentLabel);
            PersonalityTriggerHelper.TriggerForColonists(targetMap!, context, TriggerEventType.Incident);
        }
    }
}
