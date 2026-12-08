using System.Collections.Generic;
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

/// <summary>One oriented box of a room's volume, in world space.</summary>
public struct OrientedBox
{
    public Vector3 Center;
    public Quaternion Rotation;
    public Vector3 Size;

    public OrientedBox(Vector3 center, Quaternion rotation, Vector3 size)
    {
        Center = center;
        Rotation = rotation;
        Size = size;
    }

    public bool IsValid => Size.x > 0f && Size.y > 0f && Size.z > 0f;
    public float Volume => Mathf.Abs(Size.x * Size.y * Size.z);
}

/// <summary>
/// Pure framing math for the Room Overview camera: how far back a camera with a given orientation
/// has to sit so a room's volume fits its view. A volume is the union of one or more oriented boxes
/// (any rotation each); the single-box overloads are that union with one box. No scene access.
/// </summary>
public static class RoomOverviewFramingRules
{
    public const float MinPitch = 30f;
    public const float MaxPitch = 90f;
    public const float MinPadding = 1f;
    public const float MinFieldOfView = 1f;
    public const float MaxFieldOfView = 179f;

    /// <summary>Most boxes one room volume can have: the overview shaders test this many per pixel.</summary>
    public const int MaxRoomBoxes = 8;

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
        return FitPerspectiveDistance(focus, view, new OrientedBox(boxCenter, boxRotation, boxSize), 0f, verticalFov, aspect, padding);
    }

    /// <summary>Like the single-box overload, fitting every box of <paramref name="boxes"/>.</summary>
    public static float FitPerspectiveDistance(
        Vector3 focus, Quaternion view, IReadOnlyList<OrientedBox> boxes, float verticalFov, float aspect, float padding)
    {
        float distance = 0f;
        for (int i = 0; i < boxes.Count; i++)
            distance = FitPerspectiveDistance(focus, view, boxes[i], distance, verticalFov, aspect, padding);
        return distance;
    }

    // Grows distance (the fit so far) until every corner of box is in view.
    private static float FitPerspectiveDistance(
        Vector3 focus, Quaternion view, OrientedBox box, float distance, float verticalFov, float aspect, float padding)
    {
        float tanV = Mathf.Max(MinTangent, Mathf.Tan(0.5f * Mathf.Clamp(verticalFov, MinFieldOfView, MaxFieldOfView) * Mathf.Deg2Rad));
        float tanH = Mathf.Max(MinTangent, tanV * Mathf.Max(MinAspect, aspect));
        float pad = Mathf.Max(MinPadding, padding);
        Quaternion toView = Quaternion.Inverse(view);

        for (int i = 0; i < BoxCornerCount; i++)
        {
            // Corner in camera space, relative to the focus (z = depth along the view).
            Vector3 p = toView * (Corner(box.Center, box.Rotation, box.Size, i) - focus);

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
        return FitOrthographicSize(cameraPosition, view, new OrientedBox(boxCenter, boxRotation, boxSize), 0f, aspect, padding);
    }

    /// <summary>Like the single-box overload, fitting every box of <paramref name="boxes"/>.</summary>
    public static float FitOrthographicSize(
        Vector3 cameraPosition, Quaternion view, IReadOnlyList<OrientedBox> boxes, float aspect, float padding)
    {
        float size = 0f;
        for (int i = 0; i < boxes.Count; i++)
            size = FitOrthographicSize(cameraPosition, view, boxes[i], size, aspect, padding);
        return size;
    }

    private static float FitOrthographicSize(
        Vector3 cameraPosition, Quaternion view, OrientedBox box, float size, float aspect, float padding)
    {
        float safeAspect = Mathf.Max(MinAspect, aspect);
        float pad = Mathf.Max(MinPadding, padding);
        Quaternion toView = Quaternion.Inverse(view);

        for (int i = 0; i < BoxCornerCount; i++)
        {
            Vector3 p = toView * (Corner(box.Center, box.Rotation, box.Size, i) - cameraPosition);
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
        return FitOrthographicDistance(focus, view, new OrientedBox(boxCenter, boxRotation, boxSize), 0f, clearance);
    }

    /// <summary>Like the single-box overload, keeping every box of <paramref name="boxes"/> in front.</summary>
    public static float FitOrthographicDistance(
        Vector3 focus, Quaternion view, IReadOnlyList<OrientedBox> boxes, float clearance)
    {
        float distance = 0f;
        for (int i = 0; i < boxes.Count; i++)
            distance = FitOrthographicDistance(focus, view, boxes[i], distance, clearance);
        return distance;
    }

    private static float FitOrthographicDistance(
        Vector3 focus, Quaternion view, OrientedBox box, float distance, float clearance)
    {
        Quaternion toView = Quaternion.Inverse(view);

        for (int i = 0; i < BoxCornerCount; i++)
        {
            Vector3 p = toView * (Corner(box.Center, box.Rotation, box.Size, i) - focus);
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

    /// <summary>True when <paramref name="point"/> lies inside any box of <paramref name="boxes"/>.</summary>
    public static bool UnionContains(IReadOnlyList<OrientedBox> boxes, Vector3 point)
    {
        for (int i = 0; i < boxes.Count; i++)
        {
            OrientedBox box = boxes[i];
            if (BoxContains(box.Center, box.Rotation, box.Size, point)) return true;
        }
        return false;
    }

    /// <summary>
    /// Summed volume of <paramref name="boxes"/>; overlaps count twice. Only used to pick the smaller
    /// of two rooms that both contain the player, where that is good enough.
    /// </summary>
    public static float UnionVolume(IReadOnlyList<OrientedBox> boxes)
    {
        float volume = 0f;
        for (int i = 0; i < boxes.Count; i++) volume += boxes[i].Volume;
        return volume;
    }

    /// <summary>World axis-aligned bounds enclosing every box; zero-size at the origin when empty.</summary>
    public static Bounds UnionWorldBounds(IReadOnlyList<OrientedBox> boxes)
    {
        if (boxes.Count == 0) return new Bounds(Vector3.zero, Vector3.zero);

        Bounds bounds = BoxWorldBounds(boxes[0].Center, boxes[0].Rotation, boxes[0].Size);
        for (int i = 1; i < boxes.Count; i++)
            bounds.Encapsulate(BoxWorldBounds(boxes[i].Center, boxes[i].Rotation, boxes[i].Size));
        return bounds;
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
