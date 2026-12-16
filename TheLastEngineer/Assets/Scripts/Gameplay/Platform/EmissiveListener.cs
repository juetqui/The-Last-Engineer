using UnityEngine;

/// <summary>
/// Fades this renderer's emissive to the glitch palette color of the level its connection requires when a correct
/// node is plugged, and to the disabled color when it is unplugged.
/// </summary>
public class EmissiveListener : MonoBehaviour
{
    private static readonly int EmissiveColorId = Shader.PropertyToID("_EmissiveColor");

    [Tooltip("Takes the connection from the PlatformController above this object instead of the one assigned here.")]
    [SerializeField] private bool _isPlatformChildren = false;

    [SerializeField] private Connection _connection;
    
    [ColorUsageAttribute(true, true)]
    [SerializeField] private Color _disabledColor;
    
    [Tooltip("Seconds each fade between the enabled and disabled colors takes.")]
    [SerializeField] private float _lerpTime = 1f;

    private Material _material = default;

    // From the glitch palette. Without a connection it is never shown.
    private Color _enabledColor;
    private Color _startColor;
    private Color _targetColor;
    private float _timer = 0f;
    private bool _changeColor = false;

    void Awake()
    {
        if (_isPlatformChildren)
            InheritPlatformConnection();

        _material = GetComponent<Renderer>().material;
        CheckConnectedNode(GlitchState.Clean, false);

        if (_connection != null)
        {
            _enabledColor = GlitchPalette.Default.ColorFor(_connection.RequiredLevel);
            _connection.OnInitialized += Initialize;
        }
    }

    private void InheritPlatformConnection()
    {
        PlatformController platform = GetComponentInParent<PlatformController>();

        if (platform == null)
        {
            Debug.LogWarning($"{nameof(EmissiveListener)} on '{name}' is marked as a platform child but has no {nameof(PlatformController)} above it; keeping its own connection.", this);
            return;
        }

        _connection = platform.Connection;
    }

    private void Initialize()
    {
        _connection.OnNodeConnected += CheckConnectedNode;
    }

    private void Update()
    {
        if (_changeColor)
            LerpColors();
    }

    // Every change fades from the color shown right now, so one that interrupts another doesn't jump.
    private void CheckConnectedNode(GlitchState nodeType, bool connected)
    {
        _startColor = _material.GetColor(EmissiveColorId);
        _targetColor = connected ? _enabledColor : _disabledColor;
        _timer = 0f;
        _changeColor = true;
    }

    private void LerpColors()
    {
        _timer += Time.deltaTime;

        float progress = _lerpTime > 0f ? Mathf.Clamp01(_timer / _lerpTime) : 1f;
        _material.SetColor(EmissiveColorId, Color.Lerp(_startColor, _targetColor, progress));

        if (progress >= 1f)
            _changeColor = false;
    }
}
