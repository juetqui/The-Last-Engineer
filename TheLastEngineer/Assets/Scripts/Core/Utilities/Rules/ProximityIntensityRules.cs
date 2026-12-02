using UnityEngine;

/// <summary>
/// Pure math for proximity feedback: how close the player is to an objective, as 0..1, measured
/// against a fixed reference distance (where the search starts). 0 = at or beyond the reference,
/// 1 = on the objective. Kept out of the MonoBehaviour so EditMode tests can cover it.
/// </summary>
public static class ProximityIntensityRules
{
    /// <summary>Reference distances below this have no usable range: the player counts as on the objective.</summary>
    public const float MinReferenceDistance = 1e-4f;

    /// <summary>Linear closeness: 1 - distance / reference, clamped to 0..1.</summary>
    public static float Closeness(float distance, float referenceDistance)
    {
        if (referenceDistance < MinReferenceDistance) return 1f;
        return 1f - Mathf.Clamp01(distance / referenceDistance);
    }

    /// <summary>
    /// <see cref="Closeness"/> shaped by <paramref name="response"/> (x = closeness, y = intensity),
    /// clamped to 0..1. A null or empty curve leaves the response linear.
    /// </summary>
    public static float Evaluate(float distance, float referenceDistance, AnimationCurve response)
    {
        float closeness = Closeness(distance, referenceDistance);
        if (response == null || response.length == 0) return closeness;
        return Mathf.Clamp01(response.Evaluate(closeness));
    }
}
