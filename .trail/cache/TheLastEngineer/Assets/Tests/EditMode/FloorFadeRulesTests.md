# TheLastEngineer/Assets/Tests/EditMode/FloorFadeRulesTests.cs

- FloorFadeRulesTests · class · L4-L87 — public class FloorFadeRulesTests
- Compute · method · L10-L15 — private static float[] Compute(int currentFloor, int floorCount = FloorFadeRules.MaxFloors)
- MiddleFloor_IsVisible_NeighboursUseTheirOpacity_OthersHidden · method · L17-L26 — [Test]
- LowestFloor_HasNoFloorBelow · method · L28-L37 — [Test]
- HighestFloor_HasNoFloorAbove · method · L39-L48 — [Test]
- OpacitiesOutsideZeroToOne_AreClamped · method · L50-L58 — [Test]
- FewerFloorsThanMax_AreSupported · method · L60-L67 — [Test]
- CurrentFloorOutOfRange_Throws · method · L69-L74 — [TestCase(-1)]
- MoreFloorsThanTheShaderSupports_Throws · method · L76-L80 — [Test]
- NullBuffer_Throws · method · L82-L86 — [Test]
