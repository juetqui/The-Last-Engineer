using NUnit.Framework;

public class OptionsRulesTests
{
    private const float Tolerance = 1e-4f;

    [Test]
    public void ToDecibels_FullVolume_IsZero()
    {
        Assert.That(OptionsRules.ToDecibels(OptionsRules.MaxVolume), Is.EqualTo(OptionsRules.FullDecibels).Within(Tolerance));
    }

    [Test]
    public void ToDecibels_Zero_IsMuted()
    {
        Assert.That(OptionsRules.ToDecibels(0f), Is.EqualTo(OptionsRules.MutedDecibels));
    }

    [Test]
    public void ToDecibels_Half_IsAboutMinusSix()
    {
        Assert.That(OptionsRules.ToDecibels(0.5f), Is.EqualTo(-6.0206f).Within(Tolerance));
    }

    [Test]
    public void ToDecibels_Tiny_ClampsToMuted()
    {
        Assert.That(OptionsRules.ToDecibels(1e-6f), Is.EqualTo(OptionsRules.MutedDecibels));
    }

    [Test]
    public void ToDecibels_AboveOne_ClampsToZero()
    {
        Assert.That(OptionsRules.ToDecibels(3f), Is.EqualTo(OptionsRules.FullDecibels).Within(Tolerance));
    }

    [Test]
    public void Clamp_NaN_FallsBackToDefault()
    {
        Assert.That(OptionsRules.Clamp(GameSetting.CameraSensitivity, float.NaN), Is.EqualTo(OptionsRules.DefaultSensitivity));
        Assert.That(OptionsRules.Clamp(GameSetting.MusicVolume, float.PositiveInfinity), Is.EqualTo(OptionsRules.DefaultVolume));
    }

    [Test]
    public void Clamp_OutOfRange_ClampsToTheSettingRange()
    {
        Assert.That(OptionsRules.Clamp(GameSetting.CameraSensitivity, 10f), Is.EqualTo(OptionsRules.MaxSensitivity));
        Assert.That(OptionsRules.Clamp(GameSetting.CameraSensitivity, 0f), Is.EqualTo(OptionsRules.MinSensitivity));
        Assert.That(OptionsRules.Clamp(GameSetting.SfxVolume, -1f), Is.EqualTo(OptionsRules.MinVolume));
    }

    [Test]
    public void Clamp_InRange_KeepsValue()
    {
        Assert.That(OptionsRules.Clamp(GameSetting.MasterVolume, 0.3f), Is.EqualTo(0.3f));
    }

    [Test]
    public void ScaleGain_DefaultSensitivity_KeepsPrefabGain()
    {
        Assert.That(OptionsRules.ScaleGain(120f, OptionsRules.DefaultSensitivity), Is.EqualTo(120f).Within(Tolerance));
    }

    [Test]
    public void ScaleGain_OutOfRangeSensitivity_IsClamped()
    {
        Assert.That(OptionsRules.ScaleGain(120f, 5f), Is.EqualTo(240f).Within(Tolerance));
        Assert.That(OptionsRules.ScaleGain(120f, 0f), Is.EqualTo(30f).Within(Tolerance));
    }

    [Test]
    public void DefaultOf_IsInsideRange()
    {
        foreach (GameSetting setting in System.Enum.GetValues(typeof(GameSetting)))
        {
            float value = OptionsRules.DefaultOf(setting);
            Assert.That(value, Is.InRange(OptionsRules.MinOf(setting), OptionsRules.MaxOf(setting)), setting.ToString());
        }
    }

    [TestCase(0.73f, 0.7f)]
    [TestCase(0.76f, 0.8f)]
    [TestCase(0.04f, 0f)]
    [TestCase(1f, 1f)]
    public void Snap_Volume_GoesToTheClosestTenPercent(float value, float expected)
    {
        Assert.That(OptionsRules.Snap(GameSetting.MasterVolume, value), Is.EqualTo(expected).Within(Tolerance));
    }

    [Test]
    public void Snap_InvalidValue_FallsBackToDefault()
    {
        Assert.That(OptionsRules.Snap(GameSetting.CameraSensitivity, float.NaN), Is.EqualTo(OptionsRules.DefaultSensitivity).Within(Tolerance));
    }

    [TestCase(0, 0.1f)]
    [TestCase(1, 0.5f)]
    [TestCase(2, 1f)]
    [TestCase(10, 5f)]
    [TestCase(11, 5.5f)]
    [TestCase(20, 10f)]
    public void FromStep_Sensitivity_ShowsRoundNumbers(int step, float shown)
    {
        float sensitivity = OptionsRules.FromStep(GameSetting.CameraSensitivity, step);

        Assert.That(OptionsRules.ToShownSensitivity(sensitivity), Is.EqualTo(shown).Within(Tolerance));
    }

    [TestCase(OptionsRules.MinSensitivity, OptionsRules.MinShownSensitivity)]
    [TestCase(OptionsRules.DefaultSensitivity, OptionsRules.DefaultShownSensitivity)]
    [TestCase(OptionsRules.MaxSensitivity, OptionsRules.MaxShownSensitivity)]
    public void ToShownSensitivity_RangeEndsAndDefault_MatchTheScale(float sensitivity, float shown)
    {
        Assert.That(OptionsRules.ToShownSensitivity(sensitivity), Is.EqualTo(shown).Within(Tolerance));
    }

    [Test]
    public void FromStep_OutOfRange_ClampsToTheSettingRange()
    {
        Assert.That(OptionsRules.FromStep(GameSetting.CameraSensitivity, -1), Is.EqualTo(OptionsRules.MinSensitivity).Within(Tolerance));
        Assert.That(OptionsRules.FromStep(GameSetting.SfxVolume, 99), Is.EqualTo(OptionsRules.MaxVolume).Within(Tolerance));
    }

    [Test]
    public void ToStep_EveryStep_SurvivesTheRoundTrip([Values] GameSetting setting)
    {
        for (int step = 0; step <= OptionsRules.LastStepOf(setting); step++)
            Assert.That(OptionsRules.ToStep(setting, OptionsRules.FromStep(setting, step)), Is.EqualTo(step));
    }

    [Test]
    public void DefaultOf_IsAStep([Values] GameSetting setting)
    {
        float value = OptionsRules.DefaultOf(setting);

        Assert.That(OptionsRules.Snap(setting, value), Is.EqualTo(value).Within(Tolerance));
    }
}
