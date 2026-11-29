# TheLastEngineer/Assets/Tests/PlayMode/PlatformCarryTests.cs

- PlatformCarryTests · class · L12-L176 — public class PlatformCarryTests
- SetUp · method · L28-L34 — [SetUp]
- TearDown · method · L36-L44 — [UnityTearDown]
- Ride_HorizontalAt144Fps_PassengerKeepsItsOffsetAndGround · method · L46-L51 — [UnityTest]
- Ride_HorizontalAt30Fps_PassengerKeepsItsOffsetAndGround · method · L53-L58 — [UnityTest]
- Ride_VerticalUpAt144Fps_PassengerStaysGroundedEveryFrame · method · L60-L65 — [UnityTest]
- Ride_VerticalUpAt30Fps_PassengerStaysGroundedEveryFrame · method · L67-L72 — [UnityTest]
- Ride_VerticalDownAt144Fps_PassengerStaysGroundedEveryFrame · method · L74-L79 — [UnityTest]
- Ride_VerticalDownAt30Fps_PassengerStaysGroundedEveryFrame · method · L81-L86 — [UnityTest]
- Ride_ToStop_PlatformEndsExactlyOnTargetAndPassengerGotTheWholePath · method · L88-L98 — [UnityTest]
- Ride_PassengerNotRegistered_IsNotCarried · method · L100-L109 — [UnityTest]
- Ride · method · L111-L141 — private IEnumerator Ride(Vector3 path, float frameDelta, bool carryPassenger, System.Action<Vector3> onStart = null)
- MaxOffsetDeviation · variable · L143-L143 — private float MaxOffsetDeviation { get; set; }
- AssertCarried · method · L145-L150 — private void AssertCarried()
- Build · method · L152-L175 — private void Build(bool carryPassenger)
