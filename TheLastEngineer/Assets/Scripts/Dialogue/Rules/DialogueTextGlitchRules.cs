using UnityEngine;

namespace DialogueSystem
{
    /// <summary>
    /// Pure math of the dialogue text glitch: per-character jitter from deterministic noise,
    /// burst fade and the horizontal slice a burst displaces. No scene dependencies: tested in EditMode.
    /// </summary>
    public static class DialogueTextGlitchRules
    {
        /// <summary>Lowest jitter rate, so the step never divides time by zero.</summary>
        public const float MinJitterRate = 1f;

        // Offset between the X and Y noise channels of the same character and step.
        private const int VerticalChannelSalt = 7919;
        private const uint HashPrimeA = 374761393u;
        private const uint HashPrimeB = 668265263u;
        private const uint HashPrimeC = 1274126177u;
        private const uint HashMantissaMask = 0x00FFFFFFu;
        private const float HashMantissaRange = 16777216f;

        /// <summary>Deterministic noise in [0, 1) for a pair of integers.</summary>
        public static float Hash01(int a, int b)
        {
            unchecked
            {
                uint h = (uint)a * HashPrimeA + (uint)b * HashPrimeB;
                h = (h ^ (h >> 13)) * HashPrimeC;
                h ^= h >> 16;
                return (h & HashMantissaMask) / HashMantissaRange;
            }
        }

        /// <summary>Jitter step for a time: the offsets change only when the step changes.</summary>
        public static int JitterStep(float time, float rate) =>
            Mathf.FloorToInt(time * Mathf.Max(MinJitterRate, rate));

        /// <summary>
        /// Idle jitter of one character: X within ±<paramref name="pixels"/>,
        /// Y within ±<paramref name="pixels"/> × <paramref name="verticalRatio"/>.
        /// </summary>
        public static Vector2 JitterOffset(int characterIndex, int step, float pixels, float verticalRatio)
        {
            float x = (Hash01(characterIndex, step) * 2f - 1f) * pixels;
            float y = (Hash01(characterIndex, step + VerticalChannelSalt) * 2f - 1f) * pixels * verticalRatio;
            return new Vector2(x, y);
        }

        /// <summary>Strength of a burst: 1 when it starts, fading to 0 when it ends; 0 outside it.</summary>
        public static float BurstStrength(float time, float burstStart, float burstEnd)
        {
            if (burstEnd <= burstStart || time < burstStart || time >= burstEnd) return 0f;
            return 1f - (time - burstStart) / (burstEnd - burstStart);
        }

        /// <summary>Whether a character whose vertical center is <paramref name="y"/> is inside the burst slice.</summary>
        public static bool IsInSlice(float y, float sliceMin, float sliceMax) => y >= sliceMin && y <= sliceMax;
    }
}
