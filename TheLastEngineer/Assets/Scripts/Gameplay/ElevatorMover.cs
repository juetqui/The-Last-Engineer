using System.Collections.Generic;
using PrimeTween;
using UnityEngine;

/// <summary>
/// Moves this object to a target position, once, when the player enters its trigger, and animates the
/// gears meanwhile. <see cref="AttachPlayer"/> carries the player. No Animator may animate this
/// object's position: it would overwrite the tween.
/// </summary>
public class ElevatorMover : MonoBehaviour
{
    private const float MinEaseTime = 0.01f;

    private static readonly int AnimateHash = Animator.StringToHash("Animate");
    private static readonly int AnimateAltHash = Animator.StringToHash("AnimateAlt");

    [Header("Movement")]
    [SerializeField] private Transform _target;
    [SerializeField, Min(MinEaseTime)] private float _easeTime = 3f;
    [SerializeField] private Ease _easeType = Ease.InOutSine;

    [Header("Gears")]
    [SerializeField] private List<Animator> _gears = new();
    [SerializeField] private List<Animator> _gearsAlt = new();

    private Tween _moveTween;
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

        _hasBeenTriggered = true;
        SetGearsAnimating(true);

        // The end position is read once, so the target may be a child of this object.
        _moveTween = Tween.Position(transform, _target.position, _easeTime, _easeType)
            .OnComplete(this, mover => mover.SetGearsAnimating(false));
    }

    private void OnDisable()
    {
        _moveTween.Stop();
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
