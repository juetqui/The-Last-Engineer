using UnityEngine;

/// <summary>
/// Pure math behind <c>UnionConfiner3D</c>: confining a camera to the union of several convex
/// volumes, and smoothing only the jumps of that correction (a room swap, or crossing the line
/// where the nearest volume changes) so steady confinement against a wall stays rigid.
/// </summary>
public static class CameraConfinerRules
{
    /// <summary>Squared distance under which a closest point counts as the position itself (inside).</summary>
    public const float InsideEpsilonSqr = 1e-6f;

    // -ln(0.01): after dampTime seconds only 1% of the residual is left (same convention as Cinemachine).
    private const float NegligibleResidualLog = 4.605170186f;

    /// <summary>
    /// Offset that moves <paramref name="position"/> into the union of the volumes whose closest
    /// points are given. Zero when the position is inside any volume or when there are no volumes.
    /// </summary>
    public static Vector3 SelectCorrection(Vector3 position, Vector3[] closestPoints, int count)
    {
        if (closestPoints == null || count <= 0) return Vector3.zero;

        int limit = Mathf.Min(count, closestPoints.Length);
        float bestSqr = float.MaxValue;
        Vector3 best = Vector3.zero;

        for (int i = 0; i < limit; i++)
        {
            Vector3 offset = closestPoints[i] - position;
            float sqr = offset.sqrMagnitude;
            if (sqr < InsideEpsilonSqr) return Vector3.zero;
            if (sqr < bestSqr)
            {
                bestSqr = sqr;
                best = offset;
            }
        }

        return best;
    }

    /// <summary>
    /// When the correction jumps by more than <paramref name="jumpThreshold"/> in one frame, adds the
    /// jump to the residual so the applied correction (target + residual) stays continuous.
    /// </summary>
    public static Vector3 AbsorbJump(Vector3 residual, Vector3 previousTarget, Vector3 newTarget, float jumpThreshold)
    {
        Vector3 jump = previousTarget - newTarget;
        float threshold = Mathf.Max(0f, jumpThreshold);
        return jump.sqrMagnitude > threshold * threshold ? residual + jump : residual;
    }

    /// <summary>
    /// Exponential decay of the residual towards zero; 99% gone after <paramref name="dampTime"/>.
    /// A negative deltaTime (Cinemachine's "previous state invalid") or no damping clears it.
    /// </summary>
    public static Vector3 DecayResidual(Vector3 residual, float dampTime, float deltaTime)
    {
        if (deltaTime < 0f || dampTime <= 0f) return Vector3.zero;
        return residual * Mathf.Exp(-NegligibleResidualLog * deltaTime / dampTime);
    }
}
