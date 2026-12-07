using UnityEngine;
using UnityEngine.Audio;

/// <summary>Drives the AudioMixer's exposed volumes from <see cref="GameSettings"/>.</summary>
public class AudioSettingsApplier : MonoBehaviour
{
    // Exposed parameter names in AudioMixer.mixer.
    private const string MasterVolumeParameter = "MasterVolume";
    private const string MusicVolumeParameter = "MusicVolume";
    private const string SfxVolumeParameter = "SFXVolume";

    [SerializeField] private AudioMixer _mixer;

    private void Awake()
    {
        if (_mixer != null) return;

        Debug.LogError($"{nameof(AudioSettingsApplier)} on '{name}' has no AudioMixer; volume options won't apply.", this);
        enabled = false;
    }

    private void OnEnable() => GameSettings.Changed += Apply;

    private void OnDisable() => GameSettings.Changed -= Apply;

    // Not in Awake: AudioMixer.SetFloat is ignored there.
    private void Start()
    {
        Apply(GameSetting.MasterVolume);
        Apply(GameSetting.MusicVolume);
        Apply(GameSetting.SfxVolume);
    }

    private void Apply(GameSetting setting)
    {
        string parameter = ParameterOf(setting);
        if (parameter == null) return;

        float decibels = OptionsRules.ToDecibels(GameSettings.Get(setting));
        if (!_mixer.SetFloat(parameter, decibels))
            Debug.LogWarning($"{nameof(AudioSettingsApplier)}: the mixer has no exposed parameter '{parameter}'.", this);
    }

    private static string ParameterOf(GameSetting setting) => setting switch
    {
        GameSetting.MasterVolume => MasterVolumeParameter,
        GameSetting.MusicVolume => MusicVolumeParameter,
        GameSetting.SfxVolume => SfxVolumeParameter,
        _ => null
    };
}
