using System;
using PrimeTween;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// The options page: one slider per <see cref="GameSetting"/>, applied and saved on every step.
/// It knows nothing about who opened it; the Back button applies and saves every slider again, then raises <see cref="BackRequested"/>.
/// A <see cref="MenuPanel"/> beside it is optional: only menus driven by a MenuNavigator (pause) need one;
/// <see cref="Panel"/> is null without it.
/// </summary>
public class OptionsPanel : MonoBehaviour
{
    private const float PercentScale = 100f;
    private const string PercentFormat = "{0:0}%";
    private const string SensitivityFormat = "{0:0.0}";
    private const float ValuePulseScale = 1.2f;
    private const float ValuePulseSeconds = 0.15f;

    [Serializable]
    private class SettingSlider
    {
        [SerializeField] private GameSetting _setting;
        [SerializeField] private Slider _slider;
        [SerializeField] private TMP_Text _valueLabel;

        public GameSetting Setting => _setting;
        public Slider Slider => _slider;
        public TMP_Text ValueLabel => _valueLabel;
    }

    [SerializeField] private SettingSlider[] _sliders = Array.Empty<SettingSlider>();
    [SerializeField] private Button _backButton;

    private UnityAction<float>[] _handlers;
    private MenuPanel _panel;

    public event Action BackRequested;

    public MenuPanel Panel => _panel != null ? _panel : _panel = GetComponent<MenuPanel>();

    private void Awake()
    {
        _handlers = new UnityAction<float>[_sliders.Length];

        for (int i = 0; i < _sliders.Length; i++)
        {
            var entry = _sliders[i];
            if (entry.Slider == null)
            {
                Debug.LogError($"{nameof(OptionsPanel)}: the {entry.Setting} slider is not assigned.", this);
                continue;
            }

            // The slider holds step indices: with whole numbers Unity moves it one step per input.
            entry.Slider.wholeNumbers = true;
            entry.Slider.minValue = 0f;
            entry.Slider.maxValue = OptionsRules.LastStepOf(entry.Setting);
            entry.Slider.gameObject.AddComponent<SliderMoveRepeat>();

            var setting = entry.Setting;
            var valueLabel = entry.ValueLabel;
            _handlers[i] = step =>
            {
                Store(setting, step);
                GameSettings.Save();
                Pulse(valueLabel);
            };
        }

        if (_backButton == null)
            Debug.LogError($"{nameof(OptionsPanel)}: no Back button assigned; only the pause input will leave the panel.", this);
    }

    private void OnEnable()
    {
        for (int i = 0; i < _sliders.Length; i++)
        {
            if (_sliders[i].Slider != null) _sliders[i].Slider.onValueChanged.AddListener(_handlers[i]);
        }

        if (_backButton != null) _backButton.onClick.AddListener(RaiseBack);

        GameSettings.Changed += Refresh;
        RefreshAll();
    }

    private void OnDisable()
    {
        for (int i = 0; i < _sliders.Length; i++)
        {
            if (_sliders[i].Slider != null) _sliders[i].Slider.onValueChanged.RemoveListener(_handlers[i]);
        }

        if (_backButton != null) _backButton.onClick.RemoveListener(RaiseBack);

        GameSettings.Changed -= Refresh;
    }

    /// <summary>Saves the values to disk. Call when the player leaves the panel.</summary>
    public void Commit() => GameSettings.Save();

    private void RaiseBack()
    {
        ApplyAndSaveAll();
        BackRequested?.Invoke();
    }

    // Every step already applies and saves; Back does it again for all the sliders as a safety net.
    private void ApplyAndSaveAll()
    {
        foreach (var entry in _sliders)
        {
            if (entry.Slider != null) Store(entry.Setting, entry.Slider.value);
        }

        GameSettings.ReapplyAll();
        GameSettings.Save();
    }

    private static void Store(GameSetting setting, float step) =>
        GameSettings.Set(setting, OptionsRules.FromStep(setting, Mathf.RoundToInt(step)));

    private void RefreshAll()
    {
        foreach (var entry in _sliders) Show(entry);
    }

    private void Refresh(GameSetting setting)
    {
        foreach (var entry in _sliders)
        {
            if (entry.Setting == setting) Show(entry);
        }
    }

    private static void Show(SettingSlider entry)
    {
        if (entry.Slider == null) return;

        float value = GameSettings.Get(entry.Setting);
        entry.Slider.SetValueWithoutNotify(OptionsRules.ToStep(entry.Setting, value));

        if (entry.ValueLabel != null) entry.ValueLabel.text = Format(entry.Setting, value);
    }

    private static void Pulse(TMP_Text label)
    {
        if (label == null) return;

        // Steps come faster than a pulse ends: each pulse restarts from its peak and settles at rest.
        Transform target = label.transform;
        Tween.StopAll(onTarget: target);
        Tween.Scale(target, ValuePulseScale, 1f, ValuePulseSeconds, Ease.OutSine, useUnscaledTime: true);
    }

    private static string Format(GameSetting setting, float value) =>
        setting == GameSetting.CameraSensitivity
            ? string.Format(SensitivityFormat, OptionsRules.ToShownSensitivity(value))
            : string.Format(PercentFormat, value * PercentScale);
}
