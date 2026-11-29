# TheLastEngineer/Assets/Tests/EditMode/TubeLightSequenceTests.cs

- TubeLightSequenceTests · class · L4-L178 — public class TubeLightSequenceTests
- Constructor_NegativeCount_Throws · method · L9-L13 — [Test]
- Start_EmptyList_ReturnsNoTube · method · L15-L23 — [TestCase(true)]
- Start_FillFromIdle_ReturnsFirstTube · method · L25-L33 — [Test]
- Start_DrainFromIdle_ReturnsLastTube · method · L35-L42 — [Test]
- Advance_Fill_GoesForwardThenFinishes · method · L44-L54 — [Test]
- Advance_Drain_GoesBackwardThenFinishes · method · L56-L66 — [Test]
- Advance_WhenIdle_ReturnsNoTube · method · L68-L75 — [Test]
- Start_SingleTube_UsesIndexZeroAndFinishesOnAdvance · method · L77-L85 — [TestCase(true)]
- Start_InterruptFillWithDrain_KeepsCurrentTubeAndGoesBackward · method · L87-L97 — [Test]
- Start_InterruptDrainWithFill_KeepsCurrentTubeAndGoesForward · method · L99-L109 — [Test]
- Start_SameDirectionWhileRunning_KeepsCurrentTube · method · L111-L120 — [Test]
- Start_TwoInterruptionsInARow_FollowsLastDirection · method · L122-L133 — [Test]
- FullCycle_FillThenDrain_StartFromOppositeEnds · method · L135-L145 — [Test]
- InterruptedFillThenDrainCompletes_NextFillStartsAtFirstTube · method · L148-L159 — [Test]
- Stop_WhileRunning_NextStartBeginsAtEnd · method · L161-L172 — [Test]
- RunToEnd · method · L174-L177 — private static void RunToEnd(TubeLightSequence sequence)
