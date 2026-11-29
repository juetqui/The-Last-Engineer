# TheLastEngineer/Assets/Tests/EditMode/CameraConfinerRulesTests.cs

- CameraConfinerRulesTests · class · L4-L114 — public class CameraConfinerRulesTests
- AssertVector · method · L8-L9 — private static void AssertVector(Vector3 expected, Vector3 actual) =>
- SelectCorrection_InsideAnyVolume_IsZero · method · L11-L18 — [Test]
- SelectCorrection_OutsideAll_PointsToNearestVolume · method · L20-L27 — [Test]
- SelectCorrection_IgnoresEntriesBeyondCount · method · L29-L36 — [Test]
- SelectCorrection_NoVolumes_IsZero · method · L38-L42 — [Test]
- SelectCorrection_NullBuffer_IsZero · method · L44-L48 — [Test]
- AbsorbJump_SmallChange_KeepsResidual · method · L50-L58 — [Test]
- AbsorbJump_LargeChange_KeepsAppliedCorrectionContinuous · method · L60-L70 — [Test]
- DecayResidual_AfterDampTime_LeavesOnePercent · method · L72-L80 — [Test]
- DecayResidual_ShrinksWithoutOvershoot · method · L82-L93 — [Test]
- DecayResidual_InvalidPreviousState_Clears · method · L95-L99 — [Test]
- DecayResidual_NoDamping_Clears · method · L101-L105 — [Test]
- DecayResidual_ZeroDeltaTime_KeepsResidual · method · L107-L113 — [Test]
