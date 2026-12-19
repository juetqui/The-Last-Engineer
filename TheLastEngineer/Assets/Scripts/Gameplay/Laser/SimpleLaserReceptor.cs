using System;
using System.Collections;
using PrimeTween;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

/// <summary>
/// A simpler LaserReceptor: it charges and activates by the same rules, but shows its charge with a
/// UI Image fill, its own emissive color and a Light. All three are read straight from the current
/// load, so a beam that enters or leaves midway continues from the value shown at that moment.
/// Its particles play when the load starts rising and stop when it starts falling.
/// While empty, the light pulses between its idle intensities.
/// </summary>
public class SimpleLaserReceptor : MonoBehaviour, ILaserReceptor, IActivationSource, IGlitchRequirement
{
    private const float Empty = 0f;
    private const float Full = 1f;
    private const int InfiniteCycles = -1;

    private static readonly int EmissiveColorId = Shader.PropertyToID("_EmissiveColor");

    [Tooltip("Fill and unfill times. Its glow duration is not used here: the glow follows the load.")]
    [SerializeField] private LaserReceptorConfig _config;

    [Tooltip("Glitch state an emitting laser must be in to charge this receptor.")]
    [GlitchStateOptions(GlitchState.Clean, GlitchState.Intangible)]
    [SerializeField] private GlitchState _requiredState = GlitchState.Clean;

    [Header("Feedback")]
    [Tooltip("Its Image Type must be Filled. Tinted with the palette color of the required state.")]
    [SerializeField] private Image _fillImage;

    [Tooltip("Tinted with the palette color of the required state.")]
    [SerializeField] private Light _light;

    [Tooltip("Light intensity while fully charged.")]
    [SerializeField, Min(0f)] private float _maxIntensity = 1f;

    [Tooltip("Plays when the load starts rising, stops when it starts falling. Turn its Play On Awake off. " +
             "Tinted with the palette color of the required state.")]
    [SerializeField] private ParticleSystem _chargeParticles;

    [Header("Idle light pulse (while empty)")]
    [Tooltip("Lowest intensity of the pulse, and the one the light fades to while emptying.")]
    [FormerlySerializedAs("_minIntensity")]
    [SerializeField, Min(0f)] private float _idleMinIntensity = 0f;

    [Tooltip("Highest intensity of the pulse.")]
    [SerializeField, Min(0f)] private float _idleMaxIntensity = 0.5f;

    [SerializeField] private Ease _idleEaseType = Ease.InOutSine;

    [Tooltip("Seconds to go from the lowest to the highest intensity (half a pulse).")]
    [SerializeField, Min(0.01f)] private float _idleEaseTime = 1f;

    private Material _material;
    private AudioSource _audioSource;
    private Color _chargedColor;

    private float _currentLoad = Empty;
    private bool _isCompleted;

    // Lasers notify in enter/exit pairs with the same state, so a plain count of the valid beams
    // currently hitting is enough to know when the first arrives and the last leaves.
    private int _validHitCount;
    private bool _isCurrentlyLoading;
    private bool _isCurrentlyUnloading;
    private Coroutine _chargeRoutine;

    // The light goes from what it showed when the last charge or discharge began (a pulse can be
    // interrupted at any intensity) to the intensity of the load it is heading to.
    private Tween _idleTween;
    private float _lightStartLoad;
    private float _lightStartIntensity;
    private float _lightTargetLoad;
    private float _lightTargetIntensity;

    public bool IsActive => _isCompleted;
    // Sanitized in Awake: read it from Start onwards.
    public GlitchState RequiredState => _requiredState;
    public event Action<bool> OnActivationChanged;

    private void Awake()
    {
        // Optional: a receptor without an AudioSource is just silent.
        _audioSource = GetComponent<AudioSource>();

        if (_config == null)
            Debug.LogError($"[SimpleLaserReceptor] {name} has no LaserReceptorConfig: it will ignore lasers.", this);

        if (!LaserReceptorRules.IsValidRequiredState(_requiredState))
        {
            Debug.LogError($"[SimpleLaserReceptor] {name} cannot require {_requiredState}: using Clean.", this);
            _requiredState = LaserReceptorRules.SanitizeRequiredState(_requiredState);
        }

        _chargedColor = GlitchPalette.Default.ColorFor(_requiredState);

        SetUpMaterial();
        SetUpFillImage();
        SetUpLight();
        SetUpParticles();
        ApplyLoad();
        StartIdlePulse();
    }

    private void OnDestroy()
    {
        _idleTween.Stop();

        // renderer.material made a per-instance copy that Unity does not free with the object.
        if (_material != null) Destroy(_material);
    }

    public void LaserReceived(GlitchState emitterState)
    {
        if (_config == null) return;

        if (!LaserReceptorRules.AcceptsEmitter(_requiredState, emitterState))
        {
            OnInvalidLaser(emitterState);
            return;
        }

        _validHitCount++;

        if (_validHitCount == 1) StartCharging();
    }

    public void LaserNotReceived(GlitchState emitterState)
    {
        if (_config == null || !LaserReceptorRules.AcceptsEmitter(_requiredState, emitterState)) return;

        if (_validHitCount == 0)
        {
            Debug.LogWarning($"[SimpleLaserReceptor] {name} got a LaserNotReceived without its LaserReceived.", this);
            return;
        }

        _validHitCount--;

        if (_validHitCount == 0) StopCharging();
    }

    private void SetUpMaterial()
    {
        if (!TryGetComponent(out Renderer ownRenderer))
        {
            Debug.LogWarning($"[SimpleLaserReceptor] {name} has no Renderer: its emissive will not show the charge.", this);
            return;
        }

        _material = ownRenderer.material;

        if (!_material.HasProperty(EmissiveColorId))
            Debug.LogWarning($"[SimpleLaserReceptor] The material of {name} has no _EmissiveColor: its emissive will not show the charge.", this);
    }

    private void SetUpFillImage()
    {
        if (_fillImage == null)
        {
            Debug.LogWarning($"[SimpleLaserReceptor] {name} has no fill Image assigned.", this);
            return;
        }

        if (_fillImage.type != Image.Type.Filled)
            Debug.LogWarning($"[SimpleLaserReceptor] The Image of {name} is not of type Filled: its fill will not be visible.", this);

        Color tint = _chargedColor;
        tint.a = _fillImage.color.a;
        _fillImage.color = tint;
    }

    private void SetUpLight()
    {
        if (_light == null)
        {
            Debug.LogWarning($"[SimpleLaserReceptor] {name} has no Light assigned.", this);
            return;
        }

        _light.color = _chargedColor;
        _light.intensity = _idleMinIntensity;
        AimLight(Empty, _idleMinIntensity);
    }

    private void SetUpParticles()
    {
        if (_chargeParticles == null)
        {
            Debug.LogWarning($"[SimpleLaserReceptor] {name} has no charge particles assigned.", this);
            return;
        }

        ParticleSystem.MainModule main = _chargeParticles.main;
        Color tint = _chargedColor;
        tint.a = main.startColor.color.a;
        main.startColor = tint;
    }

    // Hook for the negative feedback. Lasers notify only when a beam enters, so this logs once per
    // entering beam, never per frame.
    private void OnInvalidLaser(GlitchState emitterState)
    {
        Debug.LogWarning($"[SimpleLaserReceptor] {name} requires a {_requiredState} laser; ignored a {emitterState} one.", this);
    }

    private void StartCharging()
    {
        // Completed means full and not emptying (emptying clears it), so there is nothing to charge.
        if (_isCurrentlyLoading || _isCompleted) return;

        _isCurrentlyUnloading = false;
        _isCurrentlyLoading = true;
        RunChargeRoutine(LoadRoutine());
    }

    private void StopCharging()
    {
        StopAudio();

        if (_isCompleted && !_config.CanBeUnfilled) return;
        if (_isCurrentlyUnloading) return;

        _isCurrentlyLoading = false;
        _isCurrentlyUnloading = true;
        SetCompleted(false);
        RunChargeRoutine(UnloadRoutine());
    }

    // Only one of Load/Unload runs at a time: a beam leaving and re-entering within one frame
    // would otherwise leave the previous routine alive next to the new one.
    private void RunChargeRoutine(IEnumerator routine)
    {
        if (_chargeRoutine != null) StopCoroutine(_chargeRoutine);

        _chargeRoutine = StartCoroutine(routine);
    }

    private IEnumerator LoadRoutine()
    {
        PlayAudio();
        if (_chargeParticles != null) _chargeParticles.Play();
        _idleTween.Stop();
        AimLight(Full, _maxIntensity);

        while (_currentLoad < Full)
        {
            SetLoad(_currentLoad + Time.deltaTime / _config.FillTime);
            yield return null;
        }

        _isCurrentlyLoading = false;
        StopAudio();
        SetCompleted(true);
    }

    private IEnumerator UnloadRoutine()
    {
        if (_chargeParticles != null) _chargeParticles.Stop();
        AimLight(Empty, _idleMinIntensity);

        while (_currentLoad > Empty)
        {
            SetLoad(_currentLoad - Time.deltaTime / _config.UnfillTime);
            yield return null;
        }

        _isCurrentlyUnloading = false;
        StartIdlePulse();
    }

    private void StartIdlePulse()
    {
        if (_light == null) return;

        _idleTween.Stop();
        _idleTween = Tween.LightIntensity(_light, _idleMinIntensity, _idleMaxIntensity, _idleEaseTime, _idleEaseType,
            cycles: InfiniteCycles, cycleMode: CycleMode.Yoyo);
    }

    private void AimLight(float targetLoad, float targetIntensity)
    {
        if (_light == null) return;

        _lightStartLoad = _currentLoad;
        _lightStartIntensity = _light.intensity;
        _lightTargetLoad = targetLoad;
        _lightTargetIntensity = targetIntensity;
    }

    private void SetLoad(float load)
    {
        _currentLoad = Mathf.Clamp01(load);
        ApplyLoad();
    }

    private void ApplyLoad()
    {
        if (_fillImage != null)
            _fillImage.fillAmount = _currentLoad;

        if (_material != null)
            _material.SetColor(EmissiveColorId, Color.Lerp(Color.black, _chargedColor, _currentLoad));

        if (_light != null)
        {
            float progress = Mathf.InverseLerp(_lightStartLoad, _lightTargetLoad, _currentLoad);
            _light.intensity = Mathf.Lerp(_lightStartIntensity, _lightTargetIntensity, progress);
        }
    }

    private void PlayAudio()
    {
        if (_audioSource == null) return;

        _audioSource.Stop();
        _audioSource.Play();
    }

    private void StopAudio()
    {
        if (_audioSource != null) _audioSource.Stop();
    }

    private void SetCompleted(bool completed)
    {
        if (_isCompleted == completed) return;

        _isCompleted = completed;
        OnActivationChanged?.Invoke(completed);
    }
}
