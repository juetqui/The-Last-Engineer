using Unity.Cinemachine;
using UnityEngine;

/// <summary>
/// Temporarily collapses the camera composer's dead zone to (0, 0) so the camera tracks the
/// target continuously (player teleport), then puts back the size it had before.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(CinemachineCamera), typeof(CinemachineRotationComposer))]
public class CameraDeadzoneOverride : MonoBehaviour
{
    private const float DefaultSettledAngularSpeed = 1f;
    private const float DefaultSettledLinearSpeed = 0.05f;
    private const float DefaultMaxSettleTime = 1.5f;
    // Several frames in a row: on the frame the request arrives this may run before the Brain
    // has updated the camera, which reads as zero speed.
    private const int RequiredSettledFrames = 3;

    [Tooltip("The camera counts as centered once it rotates slower than this (degrees/second).")]
    [SerializeField, Min(0f)] private float _settledAngularSpeed = DefaultSettledAngularSpeed;
    [Tooltip("...and moves slower than this (units/second).")]
    [SerializeField, Min(0f)] private float _settledLinearSpeed = DefaultSettledLinearSpeed;
    [Tooltip("Restores the dead zone after this long even if the camera is still moving (seconds).")]
    [SerializeField, Min(0f)] private float _maxSettleTime = DefaultMaxSettleTime;

    private CinemachineCamera _camera;
    private CinemachineRotationComposer _composer;
    private Vector2 _savedSize;
    private bool _isSuspended;

    private bool _restorePending;
    private float _settleTimer;
    private int _settledFrames;
    private Quaternion _lastOrientation;
    private Vector3 _lastPosition;

    private void Awake()
    {
        _camera = GetComponent<CinemachineCamera>();
        _composer = GetComponent<CinemachineRotationComposer>();
    }

    // A scene unload or a disabled camera mid-teleport must not leave the dead zone at zero.
    private void OnDisable()
    {
        Restore();
    }

    private void LateUpdate()
    {
        if (!_restorePending) return;

        CameraState state = _camera.State;
        Quaternion orientation = state.RawOrientation;
        Vector3 position = state.RawPosition;

        float deltaTime = Time.deltaTime;
        _settleTimer += deltaTime;

        bool settled = false;
        if (deltaTime > 0f)
        {
            float angularSpeed = Quaternion.Angle(_lastOrientation, orientation) / deltaTime;
            float linearSpeed = Vector3.Distance(_lastPosition, position) / deltaTime;
            settled = angularSpeed <= _settledAngularSpeed && linearSpeed <= _settledLinearSpeed;
        }

        _lastOrientation = orientation;
        _lastPosition = position;

        _settledFrames = settled ? _settledFrames + 1 : 0;

        if (_settledFrames >= RequiredSettledFrames || _settleTimer >= _maxSettleTime)
            Restore();
    }

    public void Suspend()
    {
        _restorePending = false;

        if (_isSuspended || _composer == null) return;

        _savedSize = _composer.Composition.DeadZone.Size;
        SetSize(Vector2.zero);
        _isSuspended = true;
    }

    /// <summary>
    /// Keeps the dead zone at zero until the composer's damping has finished centering the
    /// target, then restores it. Restoring while the camera still lags would freeze the target
    /// off-center, inside the restored dead zone.
    /// </summary>
    public void RestoreWhenSettled()
    {
        if (!_isSuspended || _restorePending) return;

        _restorePending = true;
        _settleTimer = 0f;
        _settledFrames = 0;
        _lastOrientation = _camera.State.RawOrientation;
        _lastPosition = _camera.State.RawPosition;
    }

    public void Restore()
    {
        _restorePending = false;

        if (!_isSuspended || _composer == null) return;

        SetSize(_savedSize);
        _isSuspended = false;
    }

    private void SetSize(Vector2 size)
    {
        // Composition and DeadZone are structs: write the copy back.
        var composition = _composer.Composition;
        composition.DeadZone.Size = size;
        _composer.Composition = composition;
    }
}
