using NUnit.Framework;

public class CleaningHoldProgressTests
{
    private const float Tolerance = 1e-4f;
    private const float HoldTime = 2f;
    private const float CompleteDuration = 0.15f;

    [Test]
    public void Hold_FollowsTimerOverHoldTime()
    {
        var progress = new CleaningHoldProgress();
        progress.Press();

        progress.Hold(0.5f, HoldTime);

        Assert.That(progress.Value, Is.EqualTo(0.25f).Within(Tolerance));
    }

    [Test]
    public void Hold_PastHoldTime_ClampsToOne()
    {
        var progress = new CleaningHoldProgress();
        progress.Press();

        progress.Hold(HoldTime * 3f, HoldTime);

        Assert.That(progress.Value, Is.EqualTo(CleaningHoldProgress.MaxValue));
    }

    [Test]
    public void Hold_WithoutPress_IsIgnored()
    {
        var progress = new CleaningHoldProgress();

        progress.Hold(1f, HoldTime);

        Assert.That(progress.Value, Is.EqualTo(CleaningHoldProgress.MinValue));
    }

    [Test]
    public void Tick_WhileHolding_DoesNotReverse()
    {
        var progress = new CleaningHoldProgress();
        progress.Press();
        progress.Hold(1f, HoldTime);

        progress.Tick(0.5f);

        Assert.That(progress.Value, Is.EqualTo(0.5f).Within(Tolerance));
    }

    [Test]
    public void Release_Halfway_ReturnsInHalfAHold()
    {
        var progress = new CleaningHoldProgress();
        progress.Press();
        progress.Hold(1f, HoldTime);
        progress.Release(HoldTime);

        progress.Tick(0.5f);
        Assert.That(progress.Value, Is.EqualTo(0.25f).Within(Tolerance));

        progress.Tick(0.5f);
        Assert.That(progress.Value, Is.EqualTo(CleaningHoldProgress.MinValue).Within(Tolerance));
    }

    [Test]
    public void Release_WithoutHold_IsIgnored()
    {
        var progress = new CleaningHoldProgress();

        progress.Release(HoldTime);

        Assert.That(progress.IsHolding, Is.False);
        Assert.That(progress.Value, Is.EqualTo(CleaningHoldProgress.MinValue));
    }

    [Test]
    public void Hold_AfterRelease_IsIgnored()
    {
        var progress = new CleaningHoldProgress();
        progress.Press();
        progress.Hold(1f, HoldTime);
        progress.Release(HoldTime);

        progress.Hold(2f, HoldTime);

        Assert.That(progress.Value, Is.EqualTo(0.5f).Within(Tolerance));
    }

    [Test]
    public void Complete_ReversesInCompleteDuration()
    {
        var progress = new CleaningHoldProgress();
        progress.Press();
        progress.Hold(HoldTime, HoldTime);
        progress.Complete(CompleteDuration);

        progress.Tick(CompleteDuration * 0.5f);
        Assert.That(progress.Value, Is.EqualTo(0.5f).Within(Tolerance));

        progress.Tick(CompleteDuration * 0.5f);
        Assert.That(progress.Value, Is.EqualTo(CleaningHoldProgress.MinValue).Within(Tolerance));
        Assert.That(progress.IsHolding, Is.False);
    }

    [Test]
    public void Release_AfterComplete_KeepsFastReverse()
    {
        var progress = new CleaningHoldProgress();
        progress.Press();
        progress.Hold(HoldTime, HoldTime);
        progress.Complete(CompleteDuration);

        // The remover reports the button release after the corruption was removed.
        progress.Release(HoldTime);
        progress.Tick(CompleteDuration);

        Assert.That(progress.Value, Is.EqualTo(CleaningHoldProgress.MinValue).Within(Tolerance));
    }

    [Test]
    public void Release_BeforeComplete_ReversesAtHoldSpeed()
    {
        var progress = new CleaningHoldProgress();
        progress.Press();
        progress.Hold(HoldTime, HoldTime);
        progress.Release(HoldTime);

        progress.Tick(CompleteDuration);

        Assert.That(progress.Value, Is.EqualTo(1f - CompleteDuration / HoldTime).Within(Tolerance));
    }

    [Test]
    public void Press_AfterComplete_UsesReleaseDurationAgain()
    {
        var progress = new CleaningHoldProgress();
        progress.Press();
        progress.Hold(HoldTime, HoldTime);
        progress.Complete(CompleteDuration);
        progress.Tick(CompleteDuration);

        progress.Press();
        progress.Hold(1f, HoldTime);
        progress.Release(HoldTime);
        progress.Tick(0.5f);

        Assert.That(progress.Value, Is.EqualTo(0.25f).Within(Tolerance));
    }

    [Test]
    public void Press_WhileReversing_RestartsFromZero()
    {
        var progress = new CleaningHoldProgress();
        progress.Press();
        progress.Hold(1.5f, HoldTime);
        progress.Release(HoldTime);
        progress.Tick(0.2f);

        progress.Press();

        Assert.That(progress.Value, Is.EqualTo(CleaningHoldProgress.MinValue));
        Assert.That(progress.IsHolding, Is.True);
    }

    [Test]
    public void Reset_GoesToZeroAtOnce()
    {
        var progress = new CleaningHoldProgress();
        progress.Press();
        progress.Hold(1.5f, HoldTime);

        progress.Reset();

        Assert.That(progress.Value, Is.EqualTo(CleaningHoldProgress.MinValue));
        Assert.That(progress.IsHolding, Is.False);
    }

    [Test]
    public void Hold_ZeroHoldTime_DoesNotProduceNaN()
    {
        var progress = new CleaningHoldProgress();
        progress.Press();

        progress.Hold(0f, 0f);

        Assert.That(float.IsNaN(progress.Value), Is.False);
    }

    [Test]
    public void Complete_ZeroDuration_DoesNotProduceNaN()
    {
        var progress = new CleaningHoldProgress();
        progress.Press();
        progress.Hold(HoldTime, HoldTime);
        progress.Complete(0f);

        progress.Tick(0.016f);

        Assert.That(float.IsNaN(progress.Value), Is.False);
        Assert.That(progress.Value, Is.EqualTo(CleaningHoldProgress.MinValue));
    }
}
