# TheLastEngineer/Assets/Tests/EditMode/CameraBasisHoldTests.cs

- CameraBasisHoldTests · class · L4-L108 — public class CameraBasisHoldTests
- Resolve · method · L15-L16 — private static void Resolve(CameraBasisHold hold, Vector3 input, out Vector3 forward, out Vector3 right) =>
- Resolve_NoCameraChange_UsesLiveCamera · method · L18-L27 — [Test]
- Resolve_InputHeldAfterCameraChange_KeepsPreviousBasis · method · L29-L39 — [Test]
- Resolve_InputReleased_AdoptsLiveCamera · method · L41-L51 — [Test]
- Resolve_ReleasedThenPressedAgain_StaysOnLiveCamera · method · L53-L63 — [Test]
- Resolve_DirectionTurnsPastAngle_AdoptsLiveCamera · method · L65-L74 — [Test]
- Resolve_DirectionTurnsWithinAngle_KeepsPreviousBasis · method · L76-L85 — [Test]
- OnCameraChanged_NoInput_DoesNotHold · method · L87-L95 — [Test]
- OnCameraChanged_WhileHolding_KeepsFirstBasis · method · L97-L107 — [Test]
