using Unity.Cinemachine;
using UnityEngine;

/// <summary>
/// Scales the look gain of the camera's input axes by the sensitivity option. The gains set in the
/// prefab are the 1x reference.
/// </summary>
[RequireComponent(typeof(CinemachineInputAxisController))]
public class CameraSensitivityApplier : MonoBehaviour
{
    private CinemachineInputAxisController _axisController;
    private float[] _baseGains;

    private void Awake()
    {
        _axisController = GetComponent<CinemachineInputAxisController>();
    }

    private void OnEnable() => GameSettings.Changed += OnSettingChanged;

    private void OnDisable() => GameSettings.Changed -= OnSettingChanged;

    private void Start()
    {
        var controllers = _axisController.Controllers;
        _baseGains = new float[controllers.Count];
        for (int i = 0; i < controllers.Count; i++)
            _baseGains[i] = controllers[i].Input.Gain;

        ApplySensitivity();
    }

    private void OnSettingChanged(GameSetting setting)
    {
        if (setting == GameSetting.CameraSensitivity) ApplySensitivity();
    }

    private void ApplySensitivity()
    {
        if (_baseGains == null) return;

        float sensitivity = GameSettings.Get(GameSetting.CameraSensitivity);
        var controllers = _axisController.Controllers;
        int count = Mathf.Min(controllers.Count, _baseGains.Length);

        for (int i = 0; i < count; i++)
            controllers[i].Input.Gain = OptionsRules.ScaleGain(_baseGains[i], sensitivity);
    }
}
