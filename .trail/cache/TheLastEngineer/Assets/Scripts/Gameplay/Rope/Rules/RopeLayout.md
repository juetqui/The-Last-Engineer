# TheLastEngineer/Assets/Scripts/Gameplay/Rope/Rules/RopeLayout.cs

- RopeLayout · class · L7-L59 — public static class RopeLayout
- RopeLength · method · L11-L11 — public static float RopeLength(float distance, float slack) => distance * (1f + Mathf.Max(0f, slack));
- SegmentCount · method · L13-L19 — public static int SegmentCount(float ropeLength, float segmentLength, int maxSegments)
- SagDepth · method · L25-L30 — public static float SagDepth(float distance, float ropeLength)
- FillPoints · method · L33-L48 — public static void FillPoints(Vector3 start, Vector3 end, float sag, Vector3 down, Vector3[] points)
- SagDirection · method · L51-L58 — public static Vector3 SagDirection(Vector3 span, Vector3 down)
