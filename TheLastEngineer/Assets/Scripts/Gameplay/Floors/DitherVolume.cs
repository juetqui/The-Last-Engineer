using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Hand-placed box (rotated with its Transform) whose contents get dithered while it sits between the
/// gameplay camera and the player. It only describes the box; <see cref="FloorDitherManager"/> runs the
/// line check and publishes the shader globals. Everything inside dithers, the player included, so keep
/// the box tight to the wall.
/// </summary>
[ExecuteAlways]
public class DitherVolume : MonoBehaviour
{
    private const float MinSize = 0.01f;
    private static readonly Color GizmoIdleColor = new(1f, 0.75f, 0f, 0.8f);
    private static readonly Color GizmoActiveColor = new(1f, 0.2f, 0.2f, 1f);

    // Static registry instead of a scene search: volumes can enable before the manager wakes up.
    private static readonly List<DitherVolume> ActiveVolumes = new();
    private static int _nextId;

    [SerializeField] private Vector3 center;
    [SerializeField] private Vector3 size = Vector3.one;

    public static IReadOnlyList<DitherVolume> Active => ActiveVolumes;

    /// <summary>Unique while enabled; never <see cref="DitherVolumeSlots.NoOwner"/>.</summary>
    public int Id { get; private set; }

    public Vector3 Center
    {
        get => center;
        set => center = value;
    }

    public Vector3 Size
    {
        get => size;
        set => size = ClampSize(value);
    }

    /// <summary>Maps world space to the unit box ([-0.5, 0.5] on every axis) that the shader tests.</summary>
    public Matrix4x4 WorldToUnitBox => LocalBoxToWorld.inverse;

    private Matrix4x4 LocalBoxToWorld => transform.localToWorldMatrix * Matrix4x4.TRS(center, Quaternion.identity, size);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetRegistry()
    {
        // Enter Play Mode without a domain reload keeps statics alive.
        ActiveVolumes.Clear();
        _nextId = 0;
    }

    private void OnEnable()
    {
        Id = ++_nextId;
        ActiveVolumes.Add(this);
    }

    private void OnDisable()
    {
        ActiveVolumes.Remove(this);
    }

    private void OnValidate()
    {
        size = ClampSize(size);
    }

    private static Vector3 ClampSize(Vector3 value) =>
        new(Mathf.Max(MinSize, value.x), Mathf.Max(MinSize, value.y), Mathf.Max(MinSize, value.z));

    private void OnDrawGizmos()
    {
        var manager = FloorDitherManager.Instance;
        var dithering = manager != null && manager.IsVolumeDithering(Id);

        Gizmos.color = dithering ? GizmoActiveColor : GizmoIdleColor;
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawWireCube(center, size);
        Gizmos.matrix = Matrix4x4.identity;
    }
}
