using UnityEngine;

/// <summary>
/// Draws a horizontal direction as an arrow with Gizmos. Only call it from OnDrawGizmos* callbacks.
/// </summary>
public static class DirectionGizmos
{
    private const float HeadLengthFraction = 0.25f;
    private const float HeadAngle = 25f;

    /// <summary>
    /// Arrow from <paramref name="origin"/> along the horizontal part of <paramref name="direction"/>.
    /// Draws nothing when the direction has no horizontal part.
    /// </summary>
    public static void DrawHorizontalArrow(Vector3 origin, Vector3 direction, float length, Color color)
    {
        Vector3 flat = new Vector3(direction.x, 0f, direction.z);
        if (flat.sqrMagnitude < CameraYawRules.MinHorizontalSqr || length <= 0f) return;

        flat.Normalize();
        Vector3 tip = origin + flat * length;
        float headLength = length * HeadLengthFraction;
        Vector3 headLeft = Quaternion.AngleAxis(180f - HeadAngle, Vector3.up) * flat * headLength;
        Vector3 headRight = Quaternion.AngleAxis(180f + HeadAngle, Vector3.up) * flat * headLength;

        Color previousColor = Gizmos.color;
        Gizmos.color = color;
        Gizmos.DrawLine(origin, tip);
        Gizmos.DrawLine(tip, tip + headLeft);
        Gizmos.DrawLine(tip, tip + headRight);
        Gizmos.color = previousColor;
    }
}
