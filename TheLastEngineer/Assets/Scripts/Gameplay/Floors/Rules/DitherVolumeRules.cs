using System;
using System.Numerics;

/// <summary>
/// Geometry for dither volumes. A volume is handled in its own unit-box space: the box is centered on
/// the origin and spans [-<see cref="HalfExtent"/>, <see cref="HalfExtent"/>] on every axis, so a rotated,
/// scaled box in the world becomes an axis-aligned test here.
/// </summary>
public static class DitherVolumeRules
{
    /// <summary>Half the side of the unit box; the shader uses the same bound.</summary>
    public const float HalfExtent = 0.5f;

    /// <summary>Below this, a segment is treated as parallel to an axis' slab.</summary>
    private const float ParallelEpsilon = 1e-6f;

    /// <summary>
    /// True when the segment from <paramref name="start"/> to <paramref name="end"/> (both in unit-box space)
    /// touches the box, including when either end is inside it. Slab test, no allocations.
    /// </summary>
    public static bool SegmentIntersectsUnitBox(Vector3 start, Vector3 end)
    {
        var direction = end - start;
        var tMin = 0f;
        var tMax = 1f;

        return ClipAxis(start.X, direction.X, ref tMin, ref tMax)
               && ClipAxis(start.Y, direction.Y, ref tMin, ref tMax)
               && ClipAxis(start.Z, direction.Z, ref tMin, ref tMax);
    }

    private static bool ClipAxis(float origin, float direction, ref float tMin, ref float tMax)
    {
        if (Math.Abs(direction) < ParallelEpsilon)
            return origin >= -HalfExtent && origin <= HalfExtent;

        var inverse = 1f / direction;
        var tNear = (-HalfExtent - origin) * inverse;
        var tFar = (HalfExtent - origin) * inverse;
        if (tNear > tFar) (tNear, tFar) = (tFar, tNear);

        if (tNear > tMin) tMin = tNear;
        if (tFar < tMax) tMax = tFar;
        return tMin <= tMax;
    }
}
