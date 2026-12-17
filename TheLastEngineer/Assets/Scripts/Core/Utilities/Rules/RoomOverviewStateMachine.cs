/// <summary>Phases of the Room Overview Mode. Only <see cref="Normal"/> leaves the player in control.</summary>
public enum RoomOverviewState
{
    Normal,
    EnteringOverview,
    Overview,
    ExitingOverview,
    // Before EnteringOverview: the player is held and the camera hasn't moved yet (the drone
    // flies off-screen). Appended last so existing values keep their numbers.
    PreparingOverview,
}

/// <summary>
/// Pure state and timing of the Room Overview Mode, without Unity objects so EditMode tests can
/// drive it. One transition at a time: a request that doesn't fit the current state is refused
/// (returns false) and changes nothing, so repeated presses can't stack transitions.
/// </summary>
public sealed class RoomOverviewStateMachine
{
    private float _remaining;
    private float _duration;
    // Amount when the exit began: 1 from Overview, less when an entry is reversed midway, so the
    // value never jumps.
    private float _exitStartAmount = 1f;
    // Length of the EnteringOverview that follows a PreparingOverview.
    private float _pendingEnterDuration;

    public RoomOverviewState State { get; private set; } = RoomOverviewState.Normal;

    /// <summary>Length in seconds of the running phase (preparation or transition); 0 when none runs.</summary>
    public float TransitionDuration => _duration;

    /// <summary>
    /// How far into the overview the view is, 0 (isometric) to 1 (overview), linear in time: rises
    /// while entering, falls while exiting. Callers apply the blend curve on top.
    /// </summary>
    public float OverviewAmount
    {
        get
        {
            switch (State)
            {
                case RoomOverviewState.EnteringOverview: return TransitionProgress;
                case RoomOverviewState.Overview: return 1f;
                case RoomOverviewState.ExitingOverview: return _exitStartAmount * (1f - TransitionProgress);
                default: return 0f;
            }
        }
    }

    // 0 at the start of the running transition, 1 at its end; a zero-length one is already done.
    private float TransitionProgress => _duration > 0f ? 1f - _remaining / _duration : 1f;

    /// <summary>True in every state but <see cref="RoomOverviewState.Normal"/>: the player is held.</summary>
    public bool IsActive => State != RoomOverviewState.Normal;

    public bool IsTransitioning =>
        State == RoomOverviewState.PreparingOverview ||
        State == RoomOverviewState.EnteringOverview || State == RoomOverviewState.ExitingOverview;

    /// <summary>Normal → EnteringOverview, lasting <paramref name="duration"/> seconds (negative counts as 0).</summary>
    public bool TryBeginEnter(float duration)
    {
        if (State != RoomOverviewState.Normal) return false;

        Begin(RoomOverviewState.EnteringOverview, duration);
        return true;
    }

    /// <summary>
    /// Normal → PreparingOverview for <paramref name="prepareDuration"/> seconds, then on its own
    /// to EnteringOverview for <paramref name="enterDuration"/> seconds (negatives count as 0).
    /// </summary>
    public bool TryBeginPrepare(float prepareDuration, float enterDuration)
    {
        if (State != RoomOverviewState.Normal) return false;

        _pendingEnterDuration = enterDuration;
        Begin(RoomOverviewState.PreparingOverview, prepareDuration);
        return true;
    }

    /// <summary>PreparingOverview → Normal; the camera never moved, so there is nothing to blend back.</summary>
    public bool TryCancelPrepare()
    {
        if (State != RoomOverviewState.PreparingOverview) return false;

        Reset();
        return true;
    }

    /// <summary>
    /// Overview → ExitingOverview. With <paramref name="allowFromEntering"/> it can also reverse an
    /// entry still in progress (used for external interruptions, never for the player's toggle).
    /// </summary>
    public bool TryBeginExit(float duration, bool allowFromEntering)
    {
        bool canExit = State == RoomOverviewState.Overview ||
                       (allowFromEntering && State == RoomOverviewState.EnteringOverview);
        if (!canExit) return false;

        _exitStartAmount = OverviewAmount;
        Begin(RoomOverviewState.ExitingOverview, duration);
        return true;
    }

    /// <summary>
    /// Advances the running phase. Returns true on the frame it completes (PreparingOverview →
    /// EnteringOverview, EnteringOverview → Overview, ExitingOverview → Normal).
    /// </summary>
    public bool Tick(float deltaTime)
    {
        if (!IsTransitioning) return false;

        if (deltaTime > 0f) _remaining -= deltaTime;
        if (_remaining > 0f) return false;

        if (State == RoomOverviewState.PreparingOverview)
        {
            Begin(RoomOverviewState.EnteringOverview, _pendingEnterDuration);
            return true;
        }

        _remaining = 0f;
        _duration = 0f;
        State = State == RoomOverviewState.EnteringOverview ? RoomOverviewState.Overview : RoomOverviewState.Normal;
        return true;
    }

    /// <summary>Back to Normal at once, whatever the state (scene change, death, teardown).</summary>
    public void Reset()
    {
        _remaining = 0f;
        _duration = 0f;
        State = RoomOverviewState.Normal;
    }

    private void Begin(RoomOverviewState state, float duration)
    {
        State = state;
        _duration = duration > 0f ? duration : 0f;
        _remaining = _duration;
    }
}
