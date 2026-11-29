# TheLastEngineer/Assets/Scripts/Core/Utilities/LineOfSightChecker.cs

- LineOfSightChecker · class · L20-L72 — public class LineOfSightChecker : IObstructionChecker
- HeightOffset · variable · L29-L29 — public float HeightOffset => _heightOffset;
- LineOfSightChecker · method · L31-L36 — public LineOfSightChecker(LayerMask obstacleMask, float heightOffset = 2f, float endMargin = 0.25f)
- IsObstructed · method · L38-L39 — public bool IsObstructed(Vector3 from, Transform target)
- IsObstructed · method · L47-L69 — public bool IsObstructed(Vector3 from, Transform target, Vector3 aimPoint)
- DefaultAimPoint · method · L71-L71 — private Vector3 DefaultAimPoint(Transform target) => target.position + Vector3.up * _heightOffset;
