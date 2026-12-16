using UnityEngine;
using Unity.Cinemachine;
using System.Collections;
using UnityEngine.InputSystem;
using PrimeTween;

public class FollowController : MonoBehaviour
{
    private const float DefaultRespawnPanDuration = 1f;
    private const float LookAtReleaseDelay = 1f;

    [SerializeField] private Transform lookAtObject;
    [SerializeField] private float easeTime = 0.75f;

    [Header("Respawn pan")]
    [Tooltip("Fixed duration (seconds) of the pan from the death spot to the player at the checkpoint, whatever the distance. 0 = cut. The death effect covers the screen until it ends.")]
    [SerializeField, Min(0f)] private float _respawnPanDuration = DefaultRespawnPanDuration;
    [SerializeField] private Ease _respawnPanEase = Ease.InOutSine;
    [SerializeField] private RespawnCameraPan _respawnPan;

    private Coroutine _stopLookingRoutine;

    private CinemachineCamera _camera;
    private CinemachineOrbitalFollow _orbitalFollow;
    private PlayerController _player;

    private bool _canRotate = true;
    private bool _isAnimating;

    public float CurrentYaw => _orbitalFollow.HorizontalAxis.Value;
    // PanToTarget clears this flag; Cinemachine sets it back once the camera has been recomputed.
    public bool IsSettled => _camera.PreviousStateIsValid;
    private float _elapsedTime;
    private float _startCameraAngle;
    private float _targetCameraAngle;
    private float _startObjectAngle;
    private float _targetObjectAngle;

    // Own references in Awake: RoomCameraSwitcher and PlayerController may read the basis before Start.
    private void Awake()
    {
        _camera = GetComponent<CinemachineCamera>();
        _orbitalFollow = GetComponent<CinemachineOrbitalFollow>();
    }

    private void Start()
    {
        _player = PlayerController.Instance;

        // The live camera resumes through PanToTarget, driven by PlayerController's respawn
        // sequence; the other room cameras resume on OnRespawned so they aren't left targetless.
        _player.OnDied += StopFollowing;
        _player.OnRespawned += ResumeFollowing;

        // InputManager.Instance.cameraRight.started += RotateRight;
        // InputManager.Instance.cameraLeft.started += RotateLeft;

        if (_respawnPan == null)
            Debug.LogError($"{nameof(FollowController)}: {nameof(RespawnCameraPan)} is not assigned; respawn will cut without a pan.", this);

        StartFollowing();
    }

    private void OnDestroy()
    {
        if (_player == null) return;
        _player.OnDied -= StopFollowing;
        _player.OnRespawned -= ResumeFollowing;
    }

    private void ResumeFollowing()
    {
        CancelStopLooking();
        StartFollowing();
    }

    private void CancelStopLooking()
    {
        if (_stopLookingRoutine == null) return;
        StopCoroutine(_stopLookingRoutine);
        _stopLookingRoutine = null;
    }

    /// <summary>Pose this camera is showing now (frozen on death while it doesn't follow).</summary>
    public void GetFrozenPose(out Vector3 position, out Quaternion orientation)
    {
        CameraState state = _camera.State;
        position = state.GetFinalPosition();
        orientation = state.GetFinalOrientation();
    }

    private void StopFollowing()
    {
        _camera.Follow = null;
        _stopLookingRoutine = StartCoroutine(StopLooking());
    }

    private void StartFollowing()
    {
        _camera.Follow = lookAtObject;
        _camera.LookAt = lookAtObject;
    }

    private IEnumerator StopLooking()
    {
        yield return new WaitForSeconds(LookAtReleaseDelay);
        _camera.LookAt = null;
        _stopLookingRoutine = null;
    }

    // Pans from where the camera froze on death to the player, over a fixed duration, and ends
    // framed by the composer with no leftover offset. Yield on it to wait for the pan to finish.
    public IEnumerator PanToTarget()
    {
        GetFrozenPose(out var frozenPosition, out var frozenOrientation);
        return PanToTarget(frozenPosition, frozenOrientation);
    }

    // Same pan, starting from a pose given by the caller: the respawn takes it from the camera that
    // was live at death when the checkpoint belongs to another room's camera.
    public IEnumerator PanToTarget(Vector3 frozenPosition, Quaternion frozenOrientation)
    {
        CancelStopLooking();
        StartFollowing();

        // Next update ignores the stale previous frame: the composer snaps the player to the
        // screen position (CenterOnActivate) and the orbital follow skips its damping.
        _camera.PreviousStateIsValid = false;

        if (_respawnPan == null || _respawnPanDuration <= 0f) yield break;

        _respawnPan.Begin(frozenPosition, frozenOrientation);
        yield return Tween.Custom(_respawnPan, 0f, 1f, _respawnPanDuration,
            (pan, weight) => pan.Weight = weight, _respawnPanEase).ToYieldInstruction();
        _respawnPan.End();
    }

    private void RotateRight(InputAction.CallbackContext context)
    {
        OrientateCamera(_orbitalFollow.HorizontalAxis.Value - 90f);
    }
    
    private void RotateLeft(InputAction.CallbackContext context)
    {
        OrientateCamera(_orbitalFollow.HorizontalAxis.Value + 90f);
    }

    private void OrientateCamera(float angle)
    {
        if (!_canRotate) return;

        _startCameraAngle = _orbitalFollow.HorizontalAxis.Value;
        _targetCameraAngle = angle;
        _startObjectAngle = lookAtObject.eulerAngles.y;
        _targetObjectAngle = angle;
        _elapsedTime = 0f;
        _canRotate = false;
        _isAnimating = true;
    }

    private void Update()
    {
        if (!_isAnimating) return;

        _elapsedTime += Time.deltaTime;

        var t = Mathf.Clamp01(_elapsedTime / easeTime);
        var easedT = EaseInOutSine(t);

        UpdateCameraOrientation(Mathf.Lerp(_startCameraAngle, _targetCameraAngle, easedT));
        UpdateObjectOrientation(Mathf.Lerp(_startObjectAngle, _targetObjectAngle, easedT));

        if (t < 1f) return;

        UpdateCameraOrientation(_targetCameraAngle);
        UpdateObjectOrientation(_targetObjectAngle);
        _isAnimating = false;
        _canRotate = true;
    }

    private static float EaseInOutSine(float t)
    {
        return -(Mathf.Cos(Mathf.PI * t) - 1f) / 2f;
    }

    private void UpdateObjectOrientation(float angle)
    {
        lookAtObject.localRotation = Quaternion.Euler(0f, angle, 0f);
    }
    
    private void UpdateCameraOrientation(float angle)
    {
        _orbitalFollow.HorizontalAxis.Value = angle;
    }
    
    /// <summary>
    /// Turns the orbit so the camera looks along <paramref name="viewDirection"/> (horizontal only;
    /// a direction with no horizontal part keeps the current yaw). Call it before this camera goes
    /// live so the Brain's blend or the respawn pan does the visible turn; its own next update skips
    /// damping from the stale pose it had while inactive.
    /// </summary>
    public void AimAlong(Vector3 viewDirection)
    {
        if (_orbitalFollow == null || _camera == null) return;

        _isAnimating = false;
        _canRotate = true;
        _orbitalFollow.HorizontalAxis.Value = CameraYawRules.YawBehind(viewDirection, _orbitalFollow.HorizontalAxis.Value);
        _camera.PreviousStateIsValid = false;
    }

    public void GetCameraBasis(out Vector3 forward, out Vector3 right)
    {
        var yaw = this.CurrentYaw;
        var camYaw = Quaternion.Euler(0f, yaw, 0f);

        forward = camYaw * Vector3.forward;
        right = camYaw * Vector3.right;
    }
}
