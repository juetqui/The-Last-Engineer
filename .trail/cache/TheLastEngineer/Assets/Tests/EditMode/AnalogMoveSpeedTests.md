# TheLastEngineer/Assets/Tests/EditMode/AnalogMoveSpeedTests.cs

- AnalogMoveSpeedTests · class · L4-L77 — public class AnalogMoveSpeedTests
- LoadPlayerData · method · L9-L10 — [SetUp]
- Evaluate · method · L12-L12 — private float Evaluate(float tilt) => AnalogMoveSpeed.Evaluate(tilt, _data.MoveSpeedByTilt, _data.MinMoveSpeedFraction);
- Evaluate_NoTilt_IsZero · method · L14-L18 — [Test]
- Evaluate_TinyTilt_ReturnsTheMinimum · method · L20-L24 — [Test]
- Evaluate_HalfTilt_FollowsTheCurve · method · L26-L32 — [Test]
- Evaluate_FullTilt_IsFullSpeed · method · L34-L38 — [Test]
- Evaluate_TiltAboveOne_IsClampedToFullSpeed · method · L40-L44 — [Test]
- Evaluate_NegativeTilt_IsZero · method · L46-L50 — [Test]
- Evaluate_GrowsWithTilt · method · L52-L62 — [Test]
- Evaluate_CurveAboveOne_IsClampedToFullSpeed · method · L64-L70 — [Test]
- Evaluate_NullCurve_FallsBackToLinear · method · L72-L76 — [Test]
