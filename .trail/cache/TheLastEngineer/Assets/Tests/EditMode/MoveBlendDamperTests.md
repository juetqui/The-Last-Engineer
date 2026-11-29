# TheLastEngineer/Assets/Tests/EditMode/MoveBlendDamperTests.cs

- MoveBlendDamperTests · class · L3-L100 — public class MoveBlendDamperTests
- LoadPlayerData · method · L14-L15 — [SetUp]
- SettleBudget · variable · L17-L17 — private float SettleBudget => _data.MoveAnimBlendDampTime * SettleTimeConstants;
- Run · method · L20-L27 — private float Run(float from, float target, float seconds, float fps)
- ReleasingFromWalk_ReachesIdleExactly · method · L29-L35 — [TestCase(30f)]
- ReleasingFromRun_ReachesIdleExactly · method · L37-L43 — [TestCase(30f)]
- AtIdle_StaysExactlyAtIdle · method · L45-L49 — [Test]
- PressingFromIdle_ReachesWalkExactly · method · L51-L55 — [Test]
- FirstFrames_MoveTowardsTheTargetWithoutJumping · method · L57-L64 — [Test]
- ZeroDampTime_JumpsToTheTarget · method · L66-L70 — [Test]
- ReleasingTheStick_AfterMoving_SettlesOnIdle · method · L76-L99 — [TestCase(0.5f)]
