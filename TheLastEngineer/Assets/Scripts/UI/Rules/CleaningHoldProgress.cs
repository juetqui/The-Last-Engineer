using System;

/// <summary>
/// Normalized progress (0..1) of the hold that removes one corruption. While held it follows the
/// remover's timer; once the hold ends it falls back to 0 over the duration given when it ended:
/// the hold time if it was cancelled (letting go halfway takes half a hold to return) and a shorter
/// one if it was completed. Pure so it can be tested in EditMode.
/// </summary>
public sealed class CleaningHoldProgress
{
    public const float MinValue = 0f;
    public const float MaxValue = 1f;

    // Guards the division when a duration is configured as 0.
    private const float MinDuration = 0.0001f;

    private float _reverseDuration = MinDuration;

    public float Value { get; private set; } = MinValue;
    public bool IsHolding { get; private set; }

    /// <summary>A new hold starts from 0: the remover's timer also restarts on every press.</summary>
    public void Press()
    {
        IsHolding = true;
        Value = MinValue;
    }

    /// <summary>Follows the remover's timer (seconds) while the hold lasts; ignored once it ended.</summary>
    public void Hold(float timer, float holdTime)
    {
        if (!IsHolding) return;

        Value = Clamp01(timer / SafeDuration(holdTime));
    }

    /// <summary>
    /// The hold was cancelled: reverses over <paramref name="reverseDuration"/> (a full 1→0).
    /// Ignored when the hold already ended, so the button release that follows a completion
    /// doesn't slow down its reverse.
    /// </summary>
    public void Release(float reverseDuration)
    {
        if (!IsHolding) return;

        EndHold(reverseDuration);
    }

    /// <summary>The corruption was removed: reverses over <paramref name="reverseDuration"/> (a full 1→0).</summary>
    public void Complete(float reverseDuration)
    {
        EndHold(reverseDuration);
    }

    /// <summary>Reverses the progress at the rate set when the hold ended; does nothing while held.</summary>
    public void Tick(float deltaTime)
    {
        if (IsHolding || Value <= MinValue) return;
        if (float.IsNaN(deltaTime) || deltaTime <= 0f) return;

        Value = Math.Max(MinValue, Value - deltaTime / _reverseDuration);
    }

    /// <summary>Back to the start at once, for when the inspection closes and nothing is visible.</summary>
    public void Reset()
    {
        IsHolding = false;
        Value = MinValue;
    }

    private void EndHold(float reverseDuration)
    {
        IsHolding = false;
        _reverseDuration = SafeDuration(reverseDuration);
    }

    private static float SafeDuration(float duration) =>
        float.IsNaN(duration) ? MinDuration : Math.Max(duration, MinDuration);

    private static float Clamp01(float value) =>
        float.IsNaN(value) ? MinValue : Math.Min(MaxValue, Math.Max(MinValue, value));
}
