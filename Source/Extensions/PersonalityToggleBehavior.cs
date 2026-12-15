using RimMind.Application.Common.Interfaces.Extension;

namespace RimMind.Personality
{
    internal sealed class PersonalityToggleBehavior : IToggleBehavior
    {
        public string Id => "personality.toggle";
        public string OwnerModId => PersonalityRequestDefaults.OwnerModId;
        public bool IsActive => RimMindPersonalityMod.CurrentSettings.enablePersonality;
        public void Toggle()
        {
            RimMindPersonalityMod.CurrentSettings.enablePersonality = !RimMindPersonalityMod.CurrentSettings.enablePersonality;
            RimMindPersonalityMod.CurrentSettings.Write();
        }
    }
}
