# TheLastEngineer/Assets/Tests/EditMode/LaserReceptorRulesTests.cs

- LaserReceptorRulesTests · class · L3-L46 — public class LaserReceptorRulesTests
- IsValidRequiredState_CleanOrIntangible_True · method · L5-L10 — [TestCase(GlitchState.Clean)]
- IsValidRequiredState_Glitched_False · method · L12-L16 — [Test]
- SanitizeRequiredState_ValidState_Unchanged · method · L18-L23 — [TestCase(GlitchState.Clean)]
- SanitizeRequiredState_Glitched_ReturnsClean · method · L25-L29 — [Test]
- AcceptsEmitter_SameState_True · method · L31-L36 — [TestCase(GlitchState.Clean)]
- AcceptsEmitter_DifferentState_False · method · L38-L45 — [TestCase(GlitchState.Clean, GlitchState.Intangible)]
