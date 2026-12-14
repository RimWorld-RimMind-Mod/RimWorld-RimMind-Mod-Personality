using System;

namespace RimMind.Personality
{
    /// <summary>
    /// Maps AI-returned intensity (-3..+3) to RimWorld mood offset values.
    /// Pure static helper with no RimWorld dependencies for direct unit testing.
    /// </summary>
    public static class MoodOffsetCalculator
    {
        // -3 => -10, -2 => -3, -1 => -1, 0 => 0, +1 => +1, +2 => +3, +3 => +10
        private static readonly float[] MoodTable = { -10f, -3f, -1f, 0f, +1f, +3f, +10f };

        /// <summary>
        /// Rounds and clamps a raw AI intensity into the integer domain [-3, +3],
        /// mapping NaN/Infinity safely to 0.
        /// </summary>
        public static int NormalizeIntensity(float intensity)
        {
            if (float.IsNaN(intensity) || float.IsInfinity(intensity))
                return 0;

            int rounded = (int)Math.Round(intensity, MidpointRounding.AwayFromZero);
            return Math.Max(-3, Math.Min(3, rounded));
        }

        /// <summary>
        /// Computes the RimWorld mood offset for the given AI intensity, rounding to the
        /// nearest integer, clamping out-of-range values to [-3, 3], and returning 0f for NaN/Infinity.
        /// </summary>
        public static float CalcMoodOffset(float intensity)
        {
            return MoodTable[NormalizeIntensity(intensity) + 3];
        }
    }
}
