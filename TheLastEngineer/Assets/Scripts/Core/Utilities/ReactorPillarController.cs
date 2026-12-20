using PrimeTween;
using UnityEngine;

/// <summary>
/// Liquid, emissive parts and lights of one reactor pillar. The emissives and lights start Glitched.
/// While enabled it registers with its <see cref="ReactorCleaningController"/> (a reactor can have many
/// pillars); on <see cref="ReactorCleaningController.FeedbackStopRequested"/> it turns Clean, with the
/// reactor's duration and ease, and reports back when the change finishes. Its optional sound rises with
/// the change and then fades out on its own.
/// </summary>
public class ReactorPillarController : MonoBehaviour
{
    private const float TransitionStart = 0f;
    private const float TransitionEnd = 1f;
    private const float Silent = 0f;

    private static readonly int LiquidColorId = Shader.PropertyToID("_Liquid_Color");
    private static readonly int FluidColorId = Shader.PropertyToID("_Fluid_Color");
    private static readonly int EmissiveColorId = Shader.PropertyToID("_EmissiveColor");

    [Tooltip("The reactor whose cleaning sequence turns this pillar Clean.")]
    [SerializeField] private ReactorCleaningController _reactorCleaning;
    [SerializeField] private Renderer[] _liquids;
    [Tooltip("Their _EmissiveColor is set to Glitched on Awake and turns Clean with the liquid.")]
    [SerializeField] private Renderer[] _emissives;
    [Tooltip("Their color is set to Glitched on Awake and turns Clean with the liquid.")]
    [SerializeField] private Light[] _lights;

    [Header("Audio")]
    [Tooltip("Optional. Played when the pillar starts turning Clean. Its clip must last the rise plus the fade-out, or loop.")]
    [SerializeField] private AudioSource _audioSource;
    [Tooltip("Volume reached when the pillar finishes turning Clean (same duration and ease as its color).")]
    [SerializeField, Range(0f, 1f)] private float _targetVolume = 1f;
    [Tooltip("Seconds the sound takes to go back to silence right after reaching the target volume.")]
    [SerializeField, Min(0f)] private float _volumeFadeOutDuration = 1f;

    private Color[] _startLiquidColors;
    private Color[] _startFluidColors;
    private Color[] _startEmissiveColors;
    private Color[] _startLightColors;
    private Color _cleanLiquidColor;
    private Color _cleanLightColor;
    private Color _cleanFluidColor;
    private Color _cleanEmissiveColor;
    private MaterialPropertyBlock _block;
    private Tween _transitionTween;
    private Sequence _audioSequence;

    private void Awake()
    {
        _block = new MaterialPropertyBlock();
        GlitchPalette palette = GlitchPalette.Default;

        _cleanLiquidColor = palette.ColorFor(GlitchState.Clean);
        _cleanFluidColor = palette.EmissionFor(GlitchState.Clean);
        _cleanEmissiveColor = palette.EmissionFor(GlitchState.Clean);

        _startLiquidColors = new Color[Count(_liquids)];
        _startFluidColors = new Color[Count(_liquids)];
        _startEmissiveColors = new Color[Count(_emissives)];
        _startLightColors = new Color[_lights != null ? _lights.Length : 0];

        // Light.color is LDR (brightness is its intensity), so lights take the plain palette color.
        _cleanLightColor = palette.ColorFor(GlitchState.Clean);
        Color glitchedLightColor = palette.ColorFor(GlitchState.Glitched);
        for (int i = 0; i < _startLightColors.Length; i++)
        {
            if (_lights[i] == null)
                Debug.LogWarning($"[{nameof(ReactorPillarController)}] '{name}': light {i} is missing; it is skipped.", this);
            else
                _lights[i].color = glitchedLightColor;
        }

        WarnIfInvalid(_liquids, LiquidColorId, "_Liquid_Color");
        WarnIfInvalid(_liquids, FluidColorId, "_Fluid_Color");
        WarnIfInvalid(_emissives, EmissiveColorId, "_EmissiveColor");

        SetColor(_emissives, EmissiveColorId, palette.EmissionFor(GlitchState.Glitched));

        if (_reactorCleaning == null)
            Debug.LogWarning($"[{nameof(ReactorPillarController)}] '{name}': assign its reactor; it will stay Glitched.", this);
    }

    private void OnEnable()
    {
        if (_reactorCleaning == null) return;
        _reactorCleaning.RegisterStopParticipant(this);
        _reactorCleaning.FeedbackStopRequested += HandleStopRequested;
    }

    // Unregistering also releases a pending report, so a pillar disabled mid-change never holds the sequence.
    private void OnDisable()
    {
        _transitionTween.Stop();
        StopTransitionSound();
        if (_reactorCleaning == null) return;
        _reactorCleaning.FeedbackStopRequested -= HandleStopRequested;
        _reactorCleaning.UnregisterStopParticipant(this);
    }

    private void HandleStopRequested()
    {
        PlayTransitionSound(_reactorCleaning.PillarColorDuration, _reactorCleaning.PillarEase);

        Tween transition = TransitionToClean(_reactorCleaning.PillarColorDuration, _reactorCleaning.PillarEase);
        if (transition.isAlive)
            transition.OnComplete(this, pillar => pillar.ReportStopToReactor());
        else
            ReportStopToReactor();
    }

    private void ReportStopToReactor()
    {
        if (_reactorCleaning != null) _reactorCleaning.ReportFeedbackStopped(this);
    }

    // Rises with the color change, then fades out on its own: the report to the reactor doesn't wait for it.
    private void PlayTransitionSound(float riseDuration, Ease ease)
    {
        if (_audioSource == null) return;

        _audioSequence.Stop();
        _audioSource.volume = Silent;
        _audioSource.Play();

        _audioSequence = Sequence.Create()
            .Chain(Tween.AudioVolume(_audioSource, Silent, _targetVolume, riseDuration, ease))
            .Chain(Tween.AudioVolume(_audioSource, _targetVolume, Silent, _volumeFadeOutDuration, ease))
            .OnComplete(_audioSource, source => source.Stop());
    }

    private void StopTransitionSound()
    {
        _audioSequence.Stop();
        if (_audioSource != null) _audioSource.Stop();
    }

    // Moves every liquid and emissive from its current color to the palette's Clean color.
    // Returns the running tween; default (not alive) when the change was applied at once.
    private Tween TransitionToClean(float duration, Ease ease)
    {
        _transitionTween.Stop();

        CaptureCurrent(_liquids, LiquidColorId, _startLiquidColors);
        CaptureCurrent(_liquids, FluidColorId, _startFluidColors);
        CaptureCurrent(_emissives, EmissiveColorId, _startEmissiveColors);
        for (int i = 0; i < _startLightColors.Length; i++)
            if (_lights[i] != null) _startLightColors[i] = _lights[i].color;

        if (duration <= 0f || !isActiveAndEnabled)
        {
            ApplyTransition(this, TransitionEnd);
            return default;
        }

        _transitionTween = Tween.Custom(this, TransitionStart, TransitionEnd, duration, ApplyTransition, ease);
        return _transitionTween;
    }

    private static void ApplyTransition(ReactorPillarController pillar, float t)
    {
        Renderer[] liquids = pillar._liquids;
        Renderer[] emissives = pillar._emissives;
        MaterialPropertyBlock block = pillar._block;

        for (int i = 0; i < Count(liquids); i++)
        {
            Renderer liquid = liquids[i];
            if (liquid == null) continue;

            liquid.GetPropertyBlock(block);
            block.SetColor(LiquidColorId, Color.Lerp(pillar._startLiquidColors[i], pillar._cleanLiquidColor, t));
            block.SetColor(FluidColorId, Color.Lerp(pillar._startFluidColors[i], pillar._cleanFluidColor, t));
            liquid.SetPropertyBlock(block);
        }

        for (int i = 0; i < Count(emissives); i++)
        {
            Renderer emissive = emissives[i];
            if (emissive == null) continue;

            emissive.GetPropertyBlock(block);
            block.SetColor(EmissiveColorId, Color.Lerp(pillar._startEmissiveColors[i], pillar._cleanEmissiveColor, t));
            emissive.SetPropertyBlock(block);
        }

        Light[] lights = pillar._lights;
        for (int i = 0; i < pillar._startLightColors.Length; i++)
        {
            Light light = lights[i];
            if (light == null) continue;

            light.color = Color.Lerp(pillar._startLightColors[i], pillar._cleanLightColor, t);
        }
    }

    // The current value is the property block's override when there is one, else the material's.
    private void CaptureCurrent(Renderer[] renderers, int propertyId, Color[] into)
    {
        for (int i = 0; i < Count(renderers); i++)
        {
            Renderer renderer = renderers[i];
            if (renderer == null || renderer.sharedMaterial == null) continue;

            renderer.GetPropertyBlock(_block);
            into[i] = _block.HasColor(propertyId)
                ? _block.GetColor(propertyId)
                : renderer.sharedMaterial.GetColor(propertyId);
        }
    }

    private void SetColor(Renderer[] renderers, int propertyId, Color color)
    {
        for (int i = 0; i < Count(renderers); i++)
        {
            Renderer renderer = renderers[i];
            if (renderer == null) continue;

            renderer.GetPropertyBlock(_block);
            _block.SetColor(propertyId, color);
            renderer.SetPropertyBlock(_block);
        }
    }

    private void WarnIfInvalid(Renderer[] renderers, int propertyId, string propertyName)
    {
        for (int i = 0; i < Count(renderers); i++)
        {
            Renderer renderer = renderers[i];
            if (renderer == null || renderer.sharedMaterial == null)
                Debug.LogWarning($"[{nameof(ReactorPillarController)}] '{name}': renderer {i} has no material; it is skipped.", this);
            else if (!renderer.sharedMaterial.HasProperty(propertyId))
                Debug.LogWarning($"[{nameof(ReactorPillarController)}] '{name}': material '{renderer.sharedMaterial.name}' lacks {propertyName}.", this);
        }
    }

    private static int Count(Renderer[] renderers) => renderers != null ? renderers.Length : 0;
}
