using RimMind.Application.Common.Interfaces.Extension;
using RimMind.Presentation.Api;

namespace RimMind.Personality
{
    internal sealed class PersonalityModCooldown : IModCooldown
    {
        // Id matches envelope ModId so Core's QueueCircuitBreaker resolves cooldowns cleanly,
        // while OwnerModId matches PersonalityRequestDefaults.OwnerModId for UnregisterByOwner tracking.
        public string Id => PersonalityRequestDefaults.ModId;
        public string OwnerModId => PersonalityRequestDefaults.OwnerModId;
        public int CooldownTicks => RimMindAPI.Settings.ScaleCooldown(1200);
    }
}
