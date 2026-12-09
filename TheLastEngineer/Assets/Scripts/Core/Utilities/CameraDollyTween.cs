using PrimeTween;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Splines;

/// <summary>
/// Moves a CinemachineSplineDolly along its spline from start (0) to end (1) in normalized units,
/// driven by a PrimeTween with a serialized ease, duration and start delay.
/// </summary>
public class CameraDollyTween : MonoBehaviour
{
    private const float PositionStart = 0f;
    private const float PositionEnd = 1f;

    [SerializeField] private CinemachineSplineDolly _dolly;

    [SerializeField] private Ease _easeType = Ease.InOutSine;

    [Tooltip("Duration of the movement from start to end of the spline, in seconds.")]
    [Min(0f)]
    [SerializeField] private float _easeTime = 2f;

    [Tooltip("Start the movement automatically on Start.")]
    [SerializeField] private bool _playOnStart = true;

    [Tooltip("Seconds to wait before the movement starts.")]
    [Min(0f)]
    [SerializeField] private float _startDelay;

    private Tween _tween;

    private void Awake()
    {
        if (_dolly == null)
        {
            Debug.LogError($"[CameraDollyTween] '{name}' is missing its CinemachineSplineDolly reference; disabling.", this);
            enabled = false;
            return;
        }

        _dolly.PositionUnits = PathIndexUnit.Normalized;
        ApplyPosition(PositionStart);
    }

    private void Start()
    {
        if (_playOnStart)
            PlayTween();
    }

    private void OnDestroy()
    {
        _tween.Stop();
    }

    private void PlayTween()
    {
        _tween.Stop();
        _tween = Tween.Custom(this, PositionStart, PositionEnd, _easeTime,
            (owner, position) => owner.ApplyPosition(position), _easeType, startDelay: _startDelay);
    }

    private void ApplyPosition(float position)
    {
        if (_dolly == null)
            return;

        _dolly.CameraPosition = position;
    }
}
