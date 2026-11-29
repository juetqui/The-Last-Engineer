# TheLastEngineer/Assets/Inspection System/Corruption/CorruptionGenerator.cs

- CorruptionGenerator · class · L6-L158 — public class CorruptionGenerator : MonoBehaviour
- TotalInstances · variable · L22-L22 — public int TotalInstances { get { return _totalInstances; } }
- CleanedInstances · variable · L23-L23 — public int CleanedInstances { get { return _cleanedInstances; } }
- Start · method · L28-L32 — void Start()
- SetUpObjectCorruption · method · L34-L50 — private void SetUpObjectCorruption()
- CalculateTriangleAreas · method · L52-L77 — private void CalculateTriangleAreas(Mesh targetMesh)
- GetRandomPointOnMesh · method · L79-L117 — private (Vector3 point, Vector3 normal) GetRandomPointOnMesh(Mesh mesh)
- IsTriangleFacingOut · method · L119-L125 — private bool IsTriangleFacingOut(Vector3 a, Vector3 b, Vector3 c, Vector3 meshCenter)
- RefreshCorruptionVisual · method · L127-L140 — public void RefreshCorruptionVisual(Corruption corruption)
- SetUpNextCorruption · method · L142-L149 — private void SetUpNextCorruption()
- RemoveCorruption · method · L151-L157 — public void RemoveCorruption()
