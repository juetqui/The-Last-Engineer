using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Shows the progress of the corruption being removed: the canvas cursor shrinks and spins
/// clockwise and a radial image fills. Both follow the hold; a cancelled hold reverses at the
/// cleaning speed and a removed corruption reverses faster (see <see cref="CleaningHoldProgress"/>).
/// </summary>
public class CleaningProgressFeedback : MonoBehaviour
{
    private const float FallbackHoldTime = 1f;

    [SerializeField] private Image _filler = default;
    [Tooltip("Cursor scale, relative to its own, when the corruption is fully removed.")]
    [SerializeField, Range(0f, 1f)] private float _cursorEndScale = 0.25f;
    [Tooltip("Z rotation in degrees (negative is clockwise) when the corruption is fully removed.")]
    [SerializeField] private float _cursorEndRotationZ = -360f;
    [Tooltip("Seconds to go back from full to the start once a corruption is removed. A cancelled hold goes back at the cleaning speed instead.")]
    [SerializeField, Min(0f)] private float _completeReverseDuration = 0.15f;

    private readonly CleaningHoldProgress _progress = new CleaningHoldProgress();

    private RectTransform _cursor = default;
    private Vector3 _cursorStartScale = Vector3.one;
    private Quaternion _cursorStartRotation = Quaternion.identity;
    private float _appliedValue = -1f;
    private bool _listening = false;

    // Start and not OnEnable: UI objects start active, before CorruptionRemover's Awake sets Instance.
    private void Start()
    {
        if (CorruptionRemover.Instance == null)
        {
            Debug.LogWarning($"{name}: no {nameof(CorruptionRemover)} in the scene, cleaning feedback disabled.", this);
            return;
        }

        CorruptionRemover.Instance.OnCorruptionHit += HandleHit;
        CorruptionRemover.Instance.OnHittingCorruption += HandleHolding;
        CorruptionRemover.Instance.OnCorruptionRemoved += HandleRemoved;
        _listening = true;

        Apply();
    }

    private void OnDestroy()
    {
        RestoreCursor();

        if (!_listening || CorruptionRemover.Instance == null) return;

        CorruptionRemover.Instance.OnCorruptionHit -= HandleHit;
        CorruptionRemover.Instance.OnHittingCorruption -= HandleHolding;
        CorruptionRemover.Instance.OnCorruptionRemoved -= HandleRemoved;
        _listening = false;
    }

    private void Update()
    {
        // The canvas is hidden by disabling the Canvas, not this object, so closing the inspection
        // doesn't reach OnDisable: the reverse would play unseen and could show on the next open.
        if (GamepadCursor.Instance == null || !GamepadCursor.Instance.IsInspecting)
        {
            if (_progress.Value > CleaningHoldProgress.MinValue || _progress.IsHolding) _progress.Reset();
        }
        else
        {
            _progress.Tick(Time.unscaledDeltaTime);
        }

        Apply();
    }

    private void HandleHit(Corruption corruption)
    {
        // The remover sends null when the button is released. After a completion this arrives
        // late and is ignored by the progress, so the fast reverse keeps its speed.
        if (corruption == null) _progress.Release(GetHoldTime());
        else _progress.Press();
    }

    private void HandleHolding(float timer) => _progress.Hold(timer, GetHoldTime());

    private void HandleRemoved(Corruption corruption) => _progress.Complete(_completeReverseDuration);

    private void Apply()
    {
        RefreshCursor();

        float value = _progress.Value;
        if (Mathf.Approximately(value, _appliedValue)) return;

        _appliedValue = value;

        if (_filler != null) _filler.fillAmount = value;
        if (_cursor == null) return;

        _cursor.localScale = _cursorStartScale * Mathf.Lerp(1f, _cursorEndScale, value);
        _cursor.localRotation = _cursorStartRotation * Quaternion.Euler(0f, 0f, _cursorEndRotationZ * value);
    }

    // The cursor lives in the player's GamepadCursor, which can be replaced when a scene loads:
    // the start values are taken from whichever cursor is current.
    private void RefreshCursor()
    {
        RectTransform current = GamepadCursor.Instance != null ? GamepadCursor.Instance.CursorTransform : null;
        if (current == _cursor) return;

        RestoreCursor();

        _cursor = current;
        _appliedValue = -1f;

        if (_cursor == null) return;

        _cursorStartScale = _cursor.localScale;
        _cursorStartRotation = _cursor.localRotation;
    }

    private void RestoreCursor()
    {
        if (_cursor == null) return;

        _cursor.localScale = _cursorStartScale;
        _cursor.localRotation = _cursorStartRotation;
    }

    private static float GetHoldTime() =>
        CorruptionRemover.Instance != null ? CorruptionRemover.Instance.HoldTimer : FallbackHoldTime;
}
