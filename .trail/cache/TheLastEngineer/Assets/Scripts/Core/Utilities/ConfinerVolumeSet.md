# TheLastEngineer/Assets/Scripts/Core/Utilities/ConfinerVolumeSet.cs

- ConfinerVolumeSet · class · L8-L71 — [DisallowMultipleComponent]
- ComputeCorrection · method · L24-L37 — public Vector3 ComputeCorrection(Vector3 position)
- IsUsable · method · L39-L40 — private static bool IsUsable(Collider volume) =>
- IsConcaveMesh · method · L43-L43 — private static bool IsConcaveMesh(Collider volume) => volume is MeshCollider mesh && !mesh.convex;
- OnValidate · method · L45-L59 — private void OnValidate()
- OnDrawGizmos · method · L61-L61 — private void OnDrawGizmos() => DrawVolumes(FillAlpha);
- OnDrawGizmosSelected · method · L63-L63 — private void OnDrawGizmosSelected() => DrawVolumes(SelectedFillAlpha);
- DrawVolumes · method · L65-L70 — private void DrawVolumes(float fillAlpha)
