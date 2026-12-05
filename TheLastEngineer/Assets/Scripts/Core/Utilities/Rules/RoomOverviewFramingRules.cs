using UnityEngine;

/// <summary>Camera pose and lens the Room Overview camera takes for one room.</summary>
public struct RoomOverviewShot
{
    public Vector3 Position;
    public Quaternion Rotation;
    public bool Orthographic;
    public float FieldOfView;
    public float OrthographicSize;
}

/// <summary>
/// Pure framing math for the Room Overview camera: how far back a camera with a given orientation
/// has to sit so a room's box (oriented, any rotation) fits its view. No scene access.
/// </summary>
public static class RoomOverviewFramingRules
{
    public const float MinPitch = 30f;
    public const float MaxPitch = 90f;
    public const float MinPadding = 1f;
    public const float MinFieldOfView = 1f;
    public const float MaxFieldOfView = 179f;

    private const int BoxCornerCount = 8;
    private const float MinTangent = 1e-4f;
    private const float MinAspect = 1e-3f;

    /// <summary>
    /// Look-down orientation: <paramref name="pitch"/> degrees below the horizon (clamped to
    /// [<see cref="MinPitch"/>, <see cref="MaxPitch"/>]; 90 is straight top-down) and
    /// <paramref name="yaw"/> degrees around world up.
    /// </summary>
    public static Quaternion Orientation(float pitch, float yaw)
    {
        return Quaternion.Euler(Mathf.Clamp(pitch, MinPitch, MaxPitch), yaw, 0f);
    }

    /// <summary>Distance along the view axis that puts the camera <paramref name="height"/> above its focus.</summary>
    public static float DistanceForHeight(float height, float pitch)
    {
        float sin = Mathf.Sin(Mathf.Clamp(pitch, MinPitch, MaxPitch) * Mathf.Deg2Rad);
        return Mathf.Max(0f, height) / sin;
    }

    /// <summary>Camera position <paramref name="distance"/> behind <paramref name="focus"/> along the view.</summary>
    public static Vector3 PositionFor(Vector3 focus, Quaternion view, float distance)
    {
        return focus - view * Vector3.forward * distance;
    }

    /// <summary>
    /// Smallest distance behind <paramref name="focus"/> at which a perspective camera looking along
    /// <paramref name="view"/> sees the whole box, enlarged by <paramref name="padding"/> (1 = tight).
    /// Never negative.
    /// </summary>
    public static float FitPerspectiveDistance(
        Vector3 focus, Quaternion view, Vector3 boxCenter, Quaternion boxRotation, Vector3 boxSize,
        float verticalFov, float aspect, float padding)
    {
        float tanV = Mathf.Max(MinTangent, Mathf.Tan(0.5f * Mathf.Clamp(verticalFov, MinFieldOfView, MaxFieldOfView) * Mathf.Deg2Rad));
        float tanH = Mathf.Max(MinTangent, tanV * Mathf.Max(MinAspect, aspect));
        float pad = Mathf.Max(MinPadding, padding);
        Quaternion toView = Quaternion.Inverse(view);

        float distance = 0f;
        for (int i = 0; i < BoxCornerCount; i++)
        {
            // Corner in camera space, relative to the focus (z = depth along the view).
            Vector3 p = toView * (Corner(boxCenter, boxRotation, boxSize, i) - focus);

            // Visible when |x| <= (z + d) tanH and |y| <= (z + d) tanV.
            distance = Mathf.Max(distance, Mathf.Abs(p.x) * pad / tanH - p.z);
            distance = Mathf.Max(distance, Mathf.Abs(p.y) * pad / tanV - p.z);
        }
        return distance;
    }

    /// <summary>
    /// Orthographic size (half the view height) that fits the whole box for a camera at
    /// <paramref name="cameraPosition"/> looking along <paramref name="view"/>, enlarged by <paramref name="padding"/>.
    /// </summary>
    public static float FitOrthographicSize(
        Vector3 cameraPosition, Quaternion view, Vector3 boxCenter, Quaternion boxRotation, Vector3 boxSize,
        float aspect, float padding)
    {
        float safeAspect = Mathf.Max(MinAspect, aspect);
        float pad = Mathf.Max(MinPadding, padding);
        Quaternion toView = Quaternion.Inverse(view);

        float size = 0f;
        for (int i = 0; i < BoxCornerCount; i++)
        {
            Vector3 p = toView * (Corner(boxCenter, boxRotation, boxSize, i) - cameraPosition);
            size = Mathf.Max(size, Mathf.Abs(p.y) * pad);
            size = Mathf.Max(size, Mathf.Abs(p.x) * pad / safeAspect);
        }
        return size;
    }

    /// <summary>
    /// Distance behind <paramref name="focus"/> that leaves the whole box in front of an orthographic
    /// camera by at least <paramref name="clearance"/> (orthographic size doesn't depend on distance).
    /// </summary>
    public static float FitOrthographicDistance(
        Vector3 focus, Quaternion view, Vector3 boxCenter, Quaternion boxRotation, Vector3 boxSize, float clearance)
    {
        Quaternion toView = Quaternion.Inverse(view);

        float distance = 0f;
        for (int i = 0; i < BoxCornerCount; i++)
        {
            Vector3 p = toView * (Corner(boxCenter, boxRotation, boxSize, i) - focus);
            distance = Mathf.Max(distance, Mathf.Max(0f, clearance) - p.z);
        }
        return distance;
    }

    /// <summary>True when <paramref name="point"/> lies inside the oriented box (faces included).</summary>
    public static bool BoxContains(Vector3 boxCenter, Quaternion boxRotation, Vector3 boxSize, Vector3 point)
    {
        Vector3 local = Quaternion.Inverse(boxRotation) * (point - boxCenter);
        Vector3 half = Abs(boxSize) * 0.5f;
        return Mathf.Abs(local.x) <= half.x && Mathf.Abs(local.y) <= half.y && Mathf.Abs(local.z) <= half.z;
    }

    /// <summary>World axis-aligned bounds enclosing the oriented box.</summary>
    public static Bounds BoxWorldBounds(Vector3 boxCenter, Quaternion boxRotation, Vector3 boxSize)
    {
        var bounds = new Bounds(Corner(boxCenter, boxRotation, boxSize, 0), Vector3.zero);
        for (int i = 1; i < BoxCornerCount; i++)
            bounds.Encapsulate(Corner(boxCenter, boxRotation, boxSize, i));
        return bounds;
    }

    /// <summary>Corner <paramref name="index"/> (0-7) of the oriented box; each bit picks the - or + side of one axis.</summary>
    public static Vector3 Corner(Vector3 boxCenter, Quaternion boxRotation, Vector3 boxSize, int index)
    {
        Vector3 half = Abs(boxSize) * 0.5f;
        Vector3 local = new Vector3(
            (index & 1) == 0 ? -half.x : half.x,
            (index & 2) == 0 ? -half.y : half.y,
            (index & 4) == 0 ? -half.z : half.z);
        return boxCenter + boxRotation * local;
    }

    private static Vector3 Abs(Vector3 v) => new Vector3(Mathf.Abs(v.x), Mathf.Abs(v.y), Mathf.Abs(v.z));
}
