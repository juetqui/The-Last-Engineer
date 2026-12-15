using System;
using PrimeTween;
using UnityEngine;

/// <summary>
/// Single clock for the blink a Connection shows while a node of the wrong level is plugged in.
///
/// Every view that blinks (indicator light, emissive mesh, wall fill shader) paints the level this
/// component publishes instead of running its own tween, so they reach red and off on the same
/// frame and the blink speed is tuned in one place.
/// </summary>
public class ConnectionErrorBlink : MonoBehaviour
{
    private const float LevelOff = 0f;
    private const float LevelOn = 1f;

    [SerializeField] private Connection _connection;

    [Tooltip("Seconds of each half blink (off to red).")]
    [SerializeField] private float _halfCycleDuration = 0.25f;

    [SerializeField] private Ease _ease = Ease.InOutQuint;

    private Tween _tween;
    private bool _isBlinking;

    /// <summary>True when the blink starts (a wrong node was plugged in), false when it stops.</summary>
    public event Action<bool> OnBlinkingChanged;

    /// <summary>Blink level every frame while blinking: 0 = off, 1 = red.</summary>
    public event Action<float> OnLevelChanged;

    // Subscribe in Awake: Connection.Start announces a pre-assigned node, and every Awake runs first.
    private void Awake()
    {
        if (_connection == null) _connection = GetComponent<Connection>();

        if (_connection == null)
        {
            Debug.LogError($"[ConnectionErrorBlink] '{name}' has no Connection to listen to; disabling.", this);
            enabled = false;
            return;
        }

        _connection.OnIncorrectConnectionChanged += SetBlinking;
    }

    private void Start()
    {
        if (_connection.IsIncorrectlyConnected) SetBlinking(true);
    }

    private void OnDestroy()
    {
        _tween.Stop();

        if (_connection != null)
            _connection.OnIncorrectConnectionChanged -= SetBlinking;
    }

    private void SetBlinking(bool blink)
    {
        if (blink == _isBlinking) return;

        _isBlinking = blink;
        _tween.Stop();
        OnBlinkingChanged?.Invoke(blink);

        if (!blink) return;

        PublishLevel(LevelOff);
        _tween = Tween.Custom(this, LevelOff, LevelOn, _halfCycleDuration, (clock, t) => clock.PublishLevel(t), _ease,
            cycles: -1, cycleMode: CycleMode.Yoyo);
    }

    private void PublishLevel(float level) => OnLevelChanged?.Invoke(level);
}
