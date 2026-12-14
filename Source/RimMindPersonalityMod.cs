using RimMind.Application.Common.Interfaces.Extension;
using RimMind.Personality.Patches;
using RimMind.Personality.UI;
using RimMind.Presentation;
using RimMind.Presentation.Api;
using RimMind.Presentation.Settings;
using Verse;

namespace RimMind.Personality
{
    public class RimMindPersonalityMod : RimMindSubmodBase<AIPersonalitySettings>
    {
        public RimMindPersonalityMod(ModContentPack content) : base(content)
        {
            PersonalityGameEventHandlers.Register(OwnerModId);

            RimMindAPI.Context.RegisterSchema(
                PersonalityThoughtMapper.SchemaKey,
                PersonalityThoughtMapper.PersonalityOutputSchema);
            PersonalityProviderRegistrar.RegisterAll();
            RimMindAPI.UI.RegisterBioTabBadge(new PersonalityBioTabBadgeProvider());
            RimMindAPI.Extensions<ISettingsTab>().Register(new PersonalitySettingsTab());
            RimMindAPI.Extensions<IToggleBehavior>().Register(new PersonalityToggleBehavior());
            RimMindAPI.Extensions<IModCooldown>().Register(new PersonalityModCooldown());
            RimMindAPI.Extensions<ISkipCheck>().Register(new PersonalityActionSkipCheck());
            Log.Message("[RimMind-Personality] Initialized.");
        }
    }
}
