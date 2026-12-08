using UnityEngine;
using PrimeTween;

/// <summary>
/// Visual indicator of a Connection: a Point Light and an emissive Renderer that pulse while the
/// Connection waits for a node and stay on once it receives the correct one.
///
/// Both outputs are driven by one tweened level (0 = off, 1 = on) and written from a single
/// method, so they are in sync by construction instead of relying on two tweens starting together.
/// "On" colors come from GlitchPalette for the Connection's required level; only the "off" colors
/// are tuned per prefab.
///
/// The state is applied both by event and by a query in Start, so it does not matter whether
/// Connection.Start (which announces a pre-assigned node) runs before or after this view's Start.
/// </summary>
public class ConnectionIndicatorView : MonoBehaviour
{
    private const float LevelOff = 0f;
    private const float LevelOn = 1f;

    private static readonly int EmissiveColorId = Shader.PropertyToID("_EmissiveColor");

    [SerializeField] private Connection _connection;
    [SerializeField] private Light _light;
    [SerializeField] private Renderer _renderer;

    [Tooltip("Light color while the indicator is off. The 'on' color comes from GlitchPalette.")]
    [SerializeField] private Color _lightOff;

    [Tooltip("Emissive color while the indicator is off. The 'on' color comes from GlitchPalette.")]
    [ColorUsage(true, true)]
    [SerializeField] private Color _emissionOff;

    [SerializeField] private Ease _tweenType = Ease.InOutQuint;
    [SerializeField] private float _duration = 0.6f;

    // One handle only: a state change mid-transition must stop the running tween, never leave two
    // tweens writing the same colors.
    private Tween _tween;
    private Material _material;
    private Color _lightOn;
    private Color _emissionOn;
    private float _level;

    // Subscribe in Awake: every Awake runs before any Start, so the event Connection.Start raises
    // for a pre-assigned node always finds this view listening.
    private void Awake()
    {
        if (_connection == null || _light == null || _renderer == null)
        {
            Debug.LogError($"[ConnectionIndicatorView] '{name}' is missing its Connection, Light or Renderer reference; disabling.", this);
            enabled = false;
            return;
        }

        _material = _renderer.material;

        var palette = GlitchPalette.Default;
        _lightOn = palette.ColorFor(_connection.RequiredLevel);
        _emissionOn = palette.EmissionFor(_connection.RequiredLevel);

        _connection.OnNodeConnected += OnNodeConnected;
        ApplyLevel(LevelOff);
    }

    private void Start()
    {
        ApplyState(_connection.IsCorrectlyConnected);
    }

    private void OnDestroy()
    {
        _tween.Stop();

        if (_connection != null)
            _connection.OnNodeConnected -= OnNodeConnected;

        // Renderer.material made a per-instance copy; Unity does not free it with the renderer.
        if (_material != null)
            Destroy(_material);
    }

    private void OnNodeConnected(GlitchState _, bool correctlyConnected) => ApplyState(correctlyConnected);

    // Idempotent: applying it twice (event + Start) only restarts the ramp towards the same target.
    private void ApplyState(bool keepOn)
    {
        _tween.Stop();
        _tween = Tween.Custom(this, _level, LevelOn, _duration, (view, t) => view.ApplyLevel(t), _tweenType);

        if (!keepOn)
            _tween.OnComplete(this, view => view.StartPulse(), warnIfTargetDestroyed: false);
    }

    private void StartPulse()
    {
        _tween = Tween.Custom(this, LevelOn, LevelOff, _duration, (view, t) => view.ApplyLevel(t), _tweenType,
            cycles: -1, cycleMode: CycleMode.Yoyo);
    }

    // The only place that writes the light and the emission.
    private void ApplyLevel(float level)
    {
        _level = level;
        _light.color = Color.Lerp(_lightOff, _lightOn, level);
        _material.SetColor(EmissiveColorId, Color.Lerp(_emissionOff, _emissionOn, level));
    }
}
