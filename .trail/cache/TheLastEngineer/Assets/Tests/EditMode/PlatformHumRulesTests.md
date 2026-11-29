# TheLastEngineer/Assets/Tests/EditMode/PlatformHumRulesTests.cs

- PlatformHumRulesTests · class · L3-L152 — public class PlatformHumRulesTests
- FullSequence_PowerOnThenStopAndRest_FadesInHoldsAndFadesOutToStop · method · L9-L30 — [Test]
- FadingOut_PoweredOnAgain_FadesBackInWithoutRestartingTheClip · method · L32-L39 — [Test]
- AlreadyPowered_PoweredOnAgain_DoesNothing · method · L41-L49 — [TestCase(HumState.On)]
- FadingIn_BecameInactive_FadesOutFromWhereItIs · method · L51-L58 — [Test]
- Silent_SignalOtherThanPoweredOn_StaysSilent · method · L60-L68 — [TestCase(HumSignal.BecameInactive)]
- FadingOut_BecameInactiveAgain_KeepsFading · method · L70-L77 — [Test]
- ScaledDuration_FromSilenceToFullVolume_IsTheFullDuration · method · L79-L83 — [Test]
- ScaledDuration_FromHalfVolume_IsHalfTheDuration · method · L85-L92 — [Test]
- ScaledDuration_AlreadyAtTarget_IsZero · method · L94-L98 — [Test]
- ScaledDuration_DistanceBeyondFullVolume_IsClampedToTheFullDuration · method · L100-L104 — [Test]
- LoadedPitch_Endpoints_ReturnEmptyAndLoadedPitch · method · L106-L111 — [Test]
- LoadedPitch_LoadOutOfRange_IsClamped · method · L113-L118 — [Test]
- LoadedCutoff_HalfLoad_IsTheGeometricMean · method · L120-L127 — [Test]
- LoadedCutoff_Endpoints_ReturnEmptyAndLoadedCutoff · method · L129-L134 — [Test]
- LoadedCutoff_NonPositiveCutoff_FallsBackToLinearWithoutNaN · method · L136-L143 — [Test]
- ScaledDuration_NonPositiveRange_IsZero · method · L145-L151 — [TestCase(0f, FullDuration)]
