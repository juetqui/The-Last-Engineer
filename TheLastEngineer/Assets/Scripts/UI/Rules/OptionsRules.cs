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
