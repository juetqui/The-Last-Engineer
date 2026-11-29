using UnityEngine;

/// <summary>
/// The space a camera may occupy in one area, described as the union of several convex colliders
/// (boxes, spheres, capsules or convex meshes) so concave rooms (L, U, pillars) can be confined.
/// Read by <c>UnionConfiner3D</c>; drawn in the Scene view so designers see the confined space.
/// </summary>
[DisallowMultipleComponent]
public class ConfinerVolumeSet : MonoBehaviour
{
    private const float FillAlpha = 0.06f;
    private const float SelectedFillAlpha = 0.18f;

    [Tooltip("Convex pieces whose union is the allowed camera space. Use triggers on a layer that doesn't collide with the player.")]
    [SerializeField] private Collider[] _volumes = new Collider[0];
    [SerializeField] private Color _gizmoColor = new Color(0.2f, 0.8f, 1f, 1f);

    private Vector3[] _closestPoints = new Vector3[0];

    /// <summary>
    /// Offset that brings <paramref name="position"/> into the union of the active volumes.
    /// Zero when it is already inside, or when no volume is usable.
    /// </summary>
    public Vector3 ComputeCorrection(Vector3 position)
    {
        if (_volumes == null) return Vector3.zero;
        if (_closestPoints.Length != _volumes.Length) _closestPoints = new Vector3[_volumes.Length];

        int count = 0;
        foreach (Collider volume in _volumes)
        {
            if (!IsUsable(volume)) continue;
            _closestPoints[count++] = volume.ClosestPoint(position);
        }

        return CameraConfinerRules.SelectCorrection(position, _closestPoints, count);
    }

    private static bool IsUsable(Collider volume) =>
        volume != null && volume.enabled && volume.gameObject.activeInHierarchy && !IsConcaveMesh(volume);

    // Collider.ClosestPoint only supports primitives and convex meshes.
    private static bool IsConcaveMesh(Collider volume) => volume is MeshCollider mesh && !mesh.convex;

    private void OnValidate()
    {
        if (_volumes == null) return;

        for (int i = 0; i < _volumes.Length; i++)
        {
            Collider volume = _volumes[i];
            if (volume == null)
                Debug.LogWarning($"[{nameof(ConfinerVolumeSet)}] '{name}': volume {i} is empty.", this);
            else if (IsConcaveMesh(volume))
                Debug.LogWarning($"[{nameof(ConfinerVolumeSet)}] '{name}': '{volume.name}' is a non-convex MeshCollider and will be ignored. Mark it Convex or split it into convex pieces.", volume);
            else if (!volume.isTrigger)
                Debug.LogWarning($"[{nameof(ConfinerVolumeSet)}] '{name}': '{volume.name}' is not a trigger and will block physics.", volume);
        }
    }

    private void OnDrawGizmos() => DrawVolumes(FillAlpha);

    private void OnDrawGizmosSelected() => DrawVolumes(SelectedFillAlpha);

    private void DrawVolumes(float fillAlpha)
    {
        if (_volumes == null) return;
        foreach (Collider volume in _volumes)
            ColliderGizmos.Draw(volume, _gizmoColor, fillAlpha);
    }
}
