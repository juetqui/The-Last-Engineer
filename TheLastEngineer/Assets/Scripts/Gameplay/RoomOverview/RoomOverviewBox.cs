using UnityEngine;

/// <summary>
/// One box of a Room Overview room's volume. Put it on a child GameObject of the room's
/// <see cref="RoomOverviewConfig"/>; the room is the union of its boxes, so several of them cover
/// L, T or irregular shapes. The box follows this transform's position, rotation and scale, so it is
/// edited with the usual Move / Rotate / Scale tools. Only data: the config collects it on demand.
/// </summary>
[DisallowMultipleComponent]
public class RoomOverviewBox : MonoBehaviour
{
    [Tooltip("Center of the box, relative to this transform.")]
    [SerializeField] private Vector3 _center = Vector3.zero;
    [Tooltip("Size of the box in this transform's local units (it follows its rotation and scale).")]
    [SerializeField] private Vector3 _size = new Vector3(10f, 6f, 10f);

    /// <summary>The box in world space. Check <see cref="OrientedBox.IsValid"/>: a non-positive size is ignored.</summary>
    public OrientedBox WorldBox
    {
        get
        {
            Vector3 size = Vector3.Scale(_size, transform.lossyScale);
            size = new Vector3(Mathf.Abs(size.x), Mathf.Abs(size.y), Mathf.Abs(size.z));
            return new OrientedBox(transform.TransformPoint(_center), transform.rotation, size);
        }
    }

    /// <summary>Sets the local box; used when converting a room's single legacy box into a child.</summary>
    public void SetLocalBox(Vector3 center, Vector3 size)
    {
        _center = center;
        _size = size;
    }

    private void OnValidate()
    {
        if (_size.x <= 0f || _size.y <= 0f || _size.z <= 0f)
            Debug.LogWarning($"[{nameof(RoomOverviewBox)}] '{name}': the size must be positive on every axis, or this box is ignored.", this);
        if (GetComponentInParent<RoomOverviewConfig>(true) == null)
            Debug.LogWarning($"[{nameof(RoomOverviewBox)}] '{name}': put this under a {nameof(RoomOverviewConfig)}; on its own it belongs to no room.", this);
    }
}
