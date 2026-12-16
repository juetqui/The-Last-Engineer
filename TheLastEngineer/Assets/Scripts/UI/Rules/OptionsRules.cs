using System;

/// <summary>The settings the options menu edits.</summary>
public enum GameSetting
{
    CameraSensitivity,
    MasterVolume,
    MusicVolume,
    SfxVolume
}

/// <summary>Ranges, defaults and conversions of the options menu. Pure so it can be tested in EditMode.</summary>
public static class OptionsRules
{
    public const float MinVolume = 0f;
    public const float MaxVolume = 1f;
    public const float DefaultVolume = 1f;

    /// <summary>Multiplier of the camera's look gain as it is set up in the prefab.</summary>
    public const float MinSensitivity = 0.25f;
    public const float MaxSensitivity = 2f;
    public const float DefaultSensitivity = 1f;

    /// <summary>Sensitivity as the player reads it. The middle of the scale is the default multiplier.</summary>
    public const float MinShownSensitivity = 0.1f;
    public const float DefaultShownSensitivity = 5f;
    public const float MaxShownSensitivity = 10f;

    private const float VolumeStep = 0.1f;
    private const float ShownSensitivityStep = 0.5f;

    /// <summary>The AudioMixer's floor: a volume of 0 is muted.</summary>
    public const float MutedDecibels = -80f;
    public const float FullDecibels = 0f;
    private const float DecibelsPerDecade = 20f;

    public static float MinOf(GameSetting setting) =>
        setting == GameSetting.CameraSensitivity ? MinSensitivity : MinVolume;

    public static float MaxOf(GameSetting setting) =>
        setting == GameSetting.CameraSensitivity ? MaxSensitivity : MaxVolume;

    public static float DefaultOf(GameSetting setting) =>
        setting == GameSetting.CameraSensitivity ? DefaultSensitivity : DefaultVolume;

    /// <summary>Saved values are untrusted: NaN/infinity fall back to the default, the rest is clamped to the range.</summary>
    public static float Clamp(GameSetting setting, float value)
    {
        if (float.IsNaN(value) || float.IsInfinity(value)) return DefaultOf(setting);

        return Math.Clamp(value, MinOf(setting), MaxOf(setting));
    }

    /// <summary>Index of the last step of the setting's slider; the first one is 0.</summary>
    public static int LastStepOf(GameSetting setting) =>
        setting == GameSetting.CameraSensitivity
            ? RoundToInt(MaxShownSensitivity / ShownSensitivityStep)
            : RoundToInt(MaxVolume / VolumeStep);

    /// <summary>The step closest to a value.</summary>
    public static int ToStep(GameSetting setting, float value)
    {
        float clamped = Clamp(setting, value);

        return setting == GameSetting.CameraSensitivity
            ? RoundToInt(ToShownSensitivity(clamped) / ShownSensitivityStep)
            : RoundToInt(clamped / VolumeStep);
    }

    public static float FromStep(GameSetting setting, int step)
    {
        int last = LastStepOf(setting);
        int clamped = Math.Clamp(step, 0, last);

        // The first sensitivity step is the scale's minimum (0.1), not 0.
        return setting == GameSetting.CameraSensitivity
            ? FromShownSensitivity(Math.Max(MinShownSensitivity, clamped * ShownSensitivityStep))
            : MaxVolume * clamped / last;
    }

    /// <summary>The closest value the slider can show; also repairs untrusted values like <see cref="Clamp"/>.</summary>
    public static float Snap(GameSetting setting, float value) => FromStep(setting, ToStep(setting, value));

    /// <summary>Gain multiplier to the 0.1..10 scale. Two linear halves, so the default multiplier reads 5.</summary>
    public static float ToShownSensitivity(float sensitivity)
    {
        float value = Clamp(GameSetting.CameraSensitivity, sensitivity);

        return value <= DefaultSensitivity
            ? Remap(value, MinSensitivity, DefaultSensitivity, MinShownSensitivity, DefaultShownSensitivity)
            : Remap(value, DefaultSensitivity, MaxSensitivity, DefaultShownSensitivity, MaxShownSensitivity);
    }

    private static float FromShownSensitivity(float shown) =>
        shown <= DefaultShownSensitivity
            ? Remap(shown, MinShownSensitivity, DefaultShownSensitivity, MinSensitivity, DefaultSensitivity)
            : Remap(shown, DefaultShownSensitivity, MaxShownSensitivity, DefaultSensitivity, MaxSensitivity);

    private static float Remap(float value, float fromMin, float fromMax, float toMin, float toMax) =>
        toMin + (value - fromMin) / (fromMax - fromMin) * (toMax - toMin);

    private static int RoundToInt(float value) => (int)Math.Round(value, MidpointRounding.AwayFromZero);

    /// <summary>Linear 0..1 slider value to mixer decibels, logarithmic so the slider sounds even.</summary>
    public static float ToDecibels(float linearVolume)
    {
        float volume = Clamp(GameSetting.MasterVolume, linearVolume);
        if (volume <= MinVolume) return MutedDecibels;

        float decibels = DecibelsPerDecade * (float)Math.Log10(volume);
        return Math.Clamp(decibels, MutedDecibels, FullDecibels);
    }

    public static float ScaleGain(float baseGain, float sensitivity) =>
        baseGain * Clamp(GameSetting.CameraSensitivity, sensitivity);
}
