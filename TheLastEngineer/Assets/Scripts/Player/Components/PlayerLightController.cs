using PrimeTween;
using UnityEngine;

/// <summary>
/// Drives the player's own Light from the node in hand: off (intensity 0) without a node, ramps up
/// when one is picked, and tweens its color to the node's GlitchState color whenever that changes.
/// Listens to PlayerNodeHandler.OnNodeGrabbed, raised on pick, release and every level change.
/// </summary>
[RequireComponent(typeof(Light))]
public class PlayerLightController : MonoBehaviour
{
    private const float OffIntensity = 0f;

    [Header("Intensity (pick / release)")]
    [Tooltip("Intensity while the player carries a node. Set from the Light's own intensity when the component is added.")]
    [SerializeField] private float _maxIntensity = 1f;
    [Tooltip("Seconds for a full 0 -> max (or max -> 0) ramp. An interrupted ramp takes proportionally less.")]
    [SerializeField] private float _intensityEaseTime = 0.5f;
    [SerializeField] private Ease _intensityEaseType = Ease.InOutSine;

    [Header("Color (GlitchState change)")]
    [Tooltip("Seconds to tween from the current color to the new GlitchState color.")]
    [SerializeField] private float _colorEaseTime = 0.5f;
    [SerializeField] private Ease _colorEaseType = Ease.InOutSine;

    [Tooltip("Optional. If empty, it is looked up in the parents, then PlayerNodeHandler.Instance is used.")]
    [SerializeField] private PlayerNodeHandler _nodeHandler;

    private Light _light;
    private Tween _intensityTween;
    private Tween _colorTween;
    private bool _hasNode;
    private bool _subscribed;

    private void Reset()
    {
        var light = GetComponent<Light>();
        if (light != null) _maxIntensity = light.intensity;
        _nodeHandler = GetComponentInParent<PlayerNodeHandler>();
    }

    private void OnValidate()
    {
        _maxIntensity = Mathf.Max(OffIntensity, _maxIntensity);
        _intensityEaseTime = Mathf.Max(0f, _intensityEaseTime);
        _colorEaseTime = Mathf.Max(0f, _colorEaseTime);
    }

    private void Awake()
    {
        _light = GetComponent<Light>();
        if (_nodeHandler == null) _nodeHandler = GetComponentInParent<PlayerNodeHandler>();

        // Off from the first frame, before Start reads the real state.
        _light.intensity = OffIntensity;
    }

    // In Start and not in Awake: PlayerNodeHandler.Instance is set in its own Awake.
    private void Start()
    {
        if (_nodeHandler == null) _nodeHandler = PlayerNodeHandler.Instance;

        if (_nodeHandler == null)
        {
            Debug.LogWarning($"{nameof(PlayerLightController)} on '{name}' has no PlayerNodeHandler; the light stays off.", this);
            enabled = false;
            return;
        }

        _nodeHandler.OnNodeGrabbed += OnNodeGrabbed;
        _subscribed = true;

        // Initial look without animating, read by pull: nothing raises the starting state.
        _hasNode = _nodeHandler.HasNode;
        _light.color = ColorFor(_nodeHandler.CurrentLevel);
        _light.intensity = _hasNode ? _maxIntensity : OffIntensity;
    }

    private void OnDestroy()
    {
        if (_subscribed && _nodeHandler != null) _nodeHandler.OnNodeGrabbed -= OnNodeGrabbed;
        _intensityTween.Stop();
        _colorTween.Stop();
    }

    private void OnNodeGrabbed(bool hasNode, GlitchState level)
    {
        bool hadNode = _hasNode;
        _hasNode = hasNode;

        if (!hasNode)
        {
            // Release: keep the last color while it fades out.
            TweenIntensity(OffIntensity);
            return;
        }

        if (!hadNode)
        {
            // Pick: the light is (near) off, so the color snaps and only the intensity animates.
            _colorTween.Stop();
            _light.color = ColorFor(level);
            TweenIntensity(_maxIntensity);
            return;
        }

        // Level change of the node in hand.
        TweenColor(ColorFor(level));
    }

    // From the current intensity, so an interrupted ramp reverses from where it is; the duration
    // scales with the distance left.
    private void TweenIntensity(float target)
    {
        _intensityTween.Stop();

        float remaining = Mathf.Abs(target - _light.intensity);
        float duration = _maxIntensity > OffIntensity
            ? _intensityEaseTime * Mathf.Clamp01(remaining / (_maxIntensity - OffIntensity))
            : 0f;

        if (duration <= 0f)
        {
            _light.intensity = target;
            return;
        }

        _intensityTween = Tween.LightIntensity(_light, target, duration, _intensityEaseType);
    }

    // A state change is a full color jump, so there is no "distance left" to scale by: always the
    // full ease time, starting from the current color.
    private void TweenColor(Color target)
    {
        _colorTween.Stop();

        if (_colorEaseTime <= 0f)
        {
            _light.color = target;
            return;
        }

        _colorTween = Tween.LightColor(_light, target, _colorEaseTime, _colorEaseType);
    }

    private static Color ColorFor(GlitchState level) => GlitchPalette.Default.EmissionFor(level);
}
