using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// The options page: one slider per <see cref="GameSetting"/>, applied live and saved on <see cref="Commit"/>.
/// It knows nothing about who opened it; the Back button only raises <see cref="BackRequested"/>.
/// A <see cref="MenuPanel"/> beside it is optional: only menus driven by a MenuNavigator (pause) need one;
/// <see cref="Panel"/> is null without it.
/// </summary>
public class OptionsPanel : MonoBehaviour
{
    private const float PercentScale = 100f;
    private const string PercentFormat = "{0:0}%";
    private const string MultiplierFormat = "{0:0.00}x";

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

            entry.Slider.wholeNumbers = false;
            entry.Slider.minValue = OptionsRules.MinOf(entry.Setting);
            entry.Slider.maxValue = OptionsRules.MaxOf(entry.Setting);

            var setting = entry.Setting;
            _handlers[i] = value => GameSettings.Set(setting, value);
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

    private void RaiseBack() => BackRequested?.Invoke();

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
        entry.Slider.SetValueWithoutNotify(value);

        if (entry.ValueLabel != null) entry.ValueLabel.text = Format(entry.Setting, value);
    }

    private static string Format(GameSetting setting, float value) =>
        setting == GameSetting.CameraSensitivity
            ? string.Format(MultiplierFormat, value)
            : string.Format(PercentFormat, value * PercentScale);
}
