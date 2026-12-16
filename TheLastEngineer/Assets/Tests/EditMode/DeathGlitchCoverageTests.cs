using NUnit.Framework;

public class DeathGlitchCoverageTests
{
    [TestCase(1f)]
    [TestCase(1.5f)]
    public void Evaluate_FullCoverage_BothLevelsAreExactlyOne(float coverage)
    {
        DeathGlitchCoverage.Evaluate(coverage, out float fullScreenColor, out float noGlitchInScreen);

        Assert.That(fullScreenColor, Is.EqualTo(1f));
        Assert.That(noGlitchInScreen, Is.EqualTo(1f));
    }

    [TestCase(0f)]
    [TestCase(-0.5f)]
    public void Evaluate_NoCoverage_BothLevelsAreZero(float coverage)
    {
        DeathGlitchCoverage.Evaluate(coverage, out float fullScreenColor, out float noGlitchInScreen);

        Assert.That(fullScreenColor, Is.EqualTo(0f));
        Assert.That(noGlitchInScreen, Is.EqualTo(0f));
    }

    [Test]
    public void Evaluate_RisingCoverage_LevelsNeverDrop()
    {
        const int steps = 100;
        float previousFullScreen = 0f;
        float previousNoGlitch = 0f;

        for (int i = 0; i <= steps; i++)
        {
            DeathGlitchCoverage.Evaluate(i / (float)steps, out float fullScreenColor, out float noGlitchInScreen);

            Assert.That(fullScreenColor, Is.GreaterThanOrEqualTo(previousFullScreen));
            Assert.That(noGlitchInScreen, Is.GreaterThanOrEqualTo(previousNoGlitch));
            previousFullScreen = fullScreenColor;
            previousNoGlitch = noGlitchInScreen;
        }
    }
}
