using System.Collections.Generic;
using PrimeTween;
using Unity.Cinemachine;
using UnityEngine;

/// <summary>
/// Once, when the player enters its trigger: holds the player's input, switches the camera priorities and,
/// after a delay, moves this object to a target position, animating the gears meanwhile. On arrival the
/// input is given back only if <see cref="_returnInputOnArrival"/> is set.
/// <see cref="AttachPlayer"/> carries the player. No Animator may animate this object's position: it
/// would overwrite the tween.
/// </summary>
public class ElevatorMover : MonoBehaviour
{
    private const float MinDuration = 0.01f;

    private static readonly int AnimateHash = Animator.StringToHash("Animate");
    private static readonly int AnimateAltHash = Animator.StringToHash("AnimateAlt");

    [Header("Movement")]
    [SerializeField] private Transform _target;
    [SerializeField, Min(MinDuration)] private float _easeTime = 3f;
    [SerializeField] private Ease _easeType = Ease.InOutSine;

    [Header("Cameras")]
    [SerializeField] private CinemachineCamera _currentCamera;
    [SerializeField] private CinemachineCamera _targetCamera;
    [SerializeField] private int _currentCamPriority = RoomCameraSwitcher.InactivePriority;
    [SerializeField] private int _targetCamPriority = RoomCameraSwitcher.DefaultActivePriority;
    [Tooltip("Seconds between the camera switch and the start of the movement. The player's input is already blocked meanwhile.")]
    [SerializeField, Min(MinDuration)] private float _startDelay = 2f;

    [Header("Player Input")]
    [Tooltip("Give the player's input back when the elevator arrives. If off, it stays blocked until this object is disabled or destroyed: use it when a cinematic or a scene change follows.")]
    [SerializeField] private bool _returnInputOnArrival = true;

    [Header("Gears")]
    [SerializeField] private List<Animator> _gears = new();
    [SerializeField] private List<Animator> _gearsAlt = new();

    // The start delay first, then the movement.
    private Tween _activeTween;
    private InputHandler _blockedInput;
    private bool _hasBeenTriggered;

    private void OnTriggerEnter(Collider other)
    {
        if (_hasBeenTriggered || !other.TryGetComponent(out PlayerController player) || player.IsDead)
            return;

        if (_target == null)
        {
            Debug.LogError($"[ElevatorMover] '{name}' has no target assigned.", this);
            return;
        }

        if (_currentCamera == null || _targetCamera == null)
        {
            Debug.LogError($"[ElevatorMover] '{name}' needs both the current and the target camera assigned.", this);
            return;
        }

        _hasBeenTriggered = true;
        BlockInput(player.InputHandler);

        _currentCamera.Priority = _currentCamPriority;
        _targetCamera.Priority = _targetCamPriority;

        _activeTween = Tween.Delay(this, _startDelay, mover => mover.StartMoving());
    }

    private void OnDisable()
    {
        _activeTween.Stop();
        ReleaseInput();
    }

    private void StartMoving()
    {
        SetGearsAnimating(true);

        // The end position is read once, so the target may be a child of this object.
        _activeTween = Tween.Position(transform, _target.position, _easeTime, _easeType)
            .OnComplete(this, mover => mover.Arrive());
    }

    private void Arrive()
    {
        SetGearsAnimating(false);

        if (_returnInputOnArrival)
            ReleaseInput();
    }

    private void BlockInput(InputHandler input)
    {
        if (input == null)
            return;

        _blockedInput = input;
        _blockedInput.AddGameplayBlocker(this);
    }

    private void ReleaseInput()
    {
        if (_blockedInput != null)
            _blockedInput.RemoveGameplayBlocker(this);

        _blockedInput = null;
    }

    private void SetGearsAnimating(bool isAnimating)
    {
        SetBool(_gears, AnimateHash, isAnimating);
        SetBool(_gearsAlt, AnimateAltHash, isAnimating);
    }

    private static void SetBool(List<Animator> animators, int parameterHash, bool value)
    {
        foreach (Animator animator in animators)
        {
            if (animator != null)
                animator.SetBool(parameterHash, value);
        }
    }
}
