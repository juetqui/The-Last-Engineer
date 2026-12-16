using UnityEngine;

/// <summary>
/// Maps how much the death glitch covers the screen (0..1) to the two levels of its material. The
/// shader's opacity is lerp(fullScreenColor, noGlitchInScreen, noise), so the scene is guaranteed
/// hidden only while both are exactly 1.
/// </summary>
public static class DeathGlitchCoverage
{
    // First a half-transparent veil, then the burst that closes the screen.
    private const float VeilEnd = 1f / 3f;
    private const float BurstStart = 2f / 3f;
    private const float VeilLevel = 0.5f;
    private const float BurstLevel = 0.55f;

    public static void Evaluate(float coverage, out float fullScreenColor, out float noGlitchInScreen)
    {
        // Exact, not interpolated: a rounding error here would let the scene through.
        if (coverage >= 1f)
        {
            fullScreenColor = 1f;
            noGlitchInScreen = 1f;
            return;
        }

        if (coverage <= BurstStart)
        {
            fullScreenColor = 0f;
            noGlitchInScreen = Mathf.Lerp(0f, VeilLevel, coverage / VeilEnd);
            return;
        }

        float burst = Mathf.InverseLerp(BurstStart, 1f, coverage);
        fullScreenColor = Mathf.Lerp(BurstLevel, 1f, burst);
        noGlitchInScreen = Mathf.Lerp(VeilLevel, 1f, burst);
    }
}
