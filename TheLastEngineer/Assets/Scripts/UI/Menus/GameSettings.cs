using System;
using UnityEngine;

/// <summary>
/// The player's options, kept in PlayerPrefs. Static because PlayerPrefs already is a process-wide
/// store and the readers (mixer, camera, options panel) live in different scenes and prefabs.
/// </summary>
public static class GameSettings
{
    private const string CameraSensitivityKey = "Options.CameraSensitivity";
    private const string MasterVolumeKey = "Options.MasterVolume";
    private const string MusicVolumeKey = "Options.MusicVolume";
    private const string SfxVolumeKey = "Options.SfxVolume";

    /// <summary>Raised with the setting whose value changed.</summary>
    public static event Action<GameSetting> Changed;

    /// <summary>Always one of the values the slider can show, even if the saved one is not.</summary>
    public static float Get(GameSetting setting) =>
        OptionsRules.Snap(setting, PlayerPrefs.GetFloat(KeyOf(setting), OptionsRules.DefaultOf(setting)));

    public static void Set(GameSetting setting, float value)
    {
        float snapped = OptionsRules.Snap(setting, value);
        if (Mathf.Approximately(Get(setting), snapped)) return;

        PlayerPrefs.SetFloat(KeyOf(setting), snapped);
        Changed?.Invoke(setting);
    }

    /// <summary>Raises <see cref="Changed"/> for every setting, so each listener applies its value again.</summary>
    public static void ReapplyAll()
    {
        foreach (GameSetting setting in Enum.GetValues(typeof(GameSetting)))
            Changed?.Invoke(setting);
    }

    /// <summary>Writes to disk; Set only keeps the value in memory.</summary>
    public static void Save() => PlayerPrefs.Save();

    private static string KeyOf(GameSetting setting) => setting switch
    {
        GameSetting.CameraSensitivity => CameraSensitivityKey,
        GameSetting.MasterVolume => MasterVolumeKey,
        GameSetting.MusicVolume => MusicVolumeKey,
        GameSetting.SfxVolume => SfxVolumeKey,
        _ => throw new ArgumentOutOfRangeException(nameof(setting), setting, null)
    };

    // With domain reload off, a static event would keep the listeners of the last Play session.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetListeners() => Changed = null;
}
