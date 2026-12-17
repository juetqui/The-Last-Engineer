using NUnit.Framework;

public class RoomOverviewStateMachineTests
{
    private const float Duration = 1f;
    private const float HalfDuration = 0.5f;
    private const float Tolerance = 1e-4f;

    [Test]
    public void New_StartsNormal_NotActive()
    {
        var machine = new RoomOverviewStateMachine();

        Assert.That(machine.State, Is.EqualTo(RoomOverviewState.Normal));
        Assert.That(machine.IsActive, Is.False);
    }

    [Test]
    public void TryBeginEnter_FromNormal_EntersAndIsActive()
    {
        var machine = new RoomOverviewStateMachine();

        Assert.That(machine.TryBeginEnter(Duration), Is.True);
        Assert.That(machine.State, Is.EqualTo(RoomOverviewState.EnteringOverview));
        Assert.That(machine.IsActive, Is.True);
    }

    [Test]
    public void TryBeginEnter_WhileEntering_IsRefused()
    {
        var machine = new RoomOverviewStateMachine();
        machine.TryBeginEnter(Duration);

        Assert.That(machine.TryBeginEnter(Duration), Is.False);
        Assert.That(machine.State, Is.EqualTo(RoomOverviewState.EnteringOverview));
    }

    [Test]
    public void Tick_BeforeDuration_StaysEntering()
    {
        var machine = new RoomOverviewStateMachine();
        machine.TryBeginEnter(Duration);

        Assert.That(machine.Tick(HalfDuration), Is.False);
        Assert.That(machine.State, Is.EqualTo(RoomOverviewState.EnteringOverview));
    }

    [Test]
    public void Tick_ReachingDuration_CompletesToOverview()
    {
        var machine = new RoomOverviewStateMachine();
        machine.TryBeginEnter(Duration);
        machine.Tick(HalfDuration);

        Assert.That(machine.Tick(HalfDuration), Is.True);
        Assert.That(machine.State, Is.EqualTo(RoomOverviewState.Overview));
    }

    [Test]
    public void Tick_ZeroDeltaTime_DoesNotAdvance()
    {
        var machine = new RoomOverviewStateMachine();
        machine.TryBeginEnter(Duration);

        Assert.That(machine.Tick(0f), Is.False);
        Assert.That(machine.State, Is.EqualTo(RoomOverviewState.EnteringOverview));
    }

    [Test]
    public void TryBeginEnter_ZeroDuration_CompletesOnFirstTick()
    {
        var machine = new RoomOverviewStateMachine();
        machine.TryBeginEnter(0f);

        Assert.That(machine.Tick(0f), Is.True);
        Assert.That(machine.State, Is.EqualTo(RoomOverviewState.Overview));
    }

    [Test]
    public void TryBeginExit_FromOverview_Exits()
    {
        var machine = InOverview();

        Assert.That(machine.TryBeginExit(Duration, allowFromEntering: false), Is.True);
        Assert.That(machine.State, Is.EqualTo(RoomOverviewState.ExitingOverview));
    }

    [Test]
    public void TryBeginExit_FromNormal_IsRefused()
    {
        var machine = new RoomOverviewStateMachine();

        Assert.That(machine.TryBeginExit(Duration, allowFromEntering: true), Is.False);
        Assert.That(machine.State, Is.EqualTo(RoomOverviewState.Normal));
    }

    [Test]
    public void TryBeginExit_WhileEnteringWithoutAllow_IsRefused()
    {
        var machine = new RoomOverviewStateMachine();
        machine.TryBeginEnter(Duration);

        Assert.That(machine.TryBeginExit(Duration, allowFromEntering: false), Is.False);
        Assert.That(machine.State, Is.EqualTo(RoomOverviewState.EnteringOverview));
    }

    [Test]
    public void TryBeginExit_WhileEnteringWithAllow_Exits()
    {
        var machine = new RoomOverviewStateMachine();
        machine.TryBeginEnter(Duration);

        Assert.That(machine.TryBeginExit(Duration, allowFromEntering: true), Is.True);
        Assert.That(machine.State, Is.EqualTo(RoomOverviewState.ExitingOverview));
    }

    [Test]
    public void TryBeginExit_WhileExiting_IsRefused()
    {
        var machine = InOverview();
        machine.TryBeginExit(Duration, allowFromEntering: false);

        Assert.That(machine.TryBeginExit(Duration, allowFromEntering: true), Is.False);
    }

    [Test]
    public void Tick_ExitReachingDuration_CompletesToNormal()
    {
        var machine = InOverview();
        machine.TryBeginExit(Duration, allowFromEntering: false);

        Assert.That(machine.Tick(Duration), Is.True);
        Assert.That(machine.State, Is.EqualTo(RoomOverviewState.Normal));
        Assert.That(machine.IsActive, Is.False);
    }

    [Test]
    public void Tick_InOverview_ReturnsFalse()
    {
        var machine = InOverview();

        Assert.That(machine.Tick(Duration), Is.False);
        Assert.That(machine.State, Is.EqualTo(RoomOverviewState.Overview));
    }

    [Test]
    public void Reset_WhileEntering_ReturnsToNormal()
    {
        var machine = new RoomOverviewStateMachine();
        machine.TryBeginEnter(Duration);

        machine.Reset();

        Assert.That(machine.State, Is.EqualTo(RoomOverviewState.Normal));
        Assert.That(machine.TryBeginEnter(Duration), Is.True);
    }

    [Test]
    public void OverviewAmount_Normal_IsZero()
    {
        Assert.That(new RoomOverviewStateMachine().OverviewAmount, Is.EqualTo(0f));
    }

    [Test]
    public void OverviewAmount_HalfwayEntering_IsHalf()
    {
        var machine = new RoomOverviewStateMachine();
        machine.TryBeginEnter(Duration);
        machine.Tick(HalfDuration);

        Assert.That(machine.OverviewAmount, Is.EqualTo(0.5f).Within(Tolerance));
    }

    [Test]
    public void OverviewAmount_InOverview_IsOne()
    {
        Assert.That(InOverview().OverviewAmount, Is.EqualTo(1f));
    }

    [Test]
    public void OverviewAmount_HalfwayExiting_IsHalf()
    {
        var machine = InOverview();
        machine.TryBeginExit(Duration, allowFromEntering: false);
        machine.Tick(HalfDuration);

        Assert.That(machine.OverviewAmount, Is.EqualTo(0.5f).Within(Tolerance));
    }

    [Test]
    public void OverviewAmount_EntryReversedMidway_DoesNotJump()
    {
        var machine = new RoomOverviewStateMachine();
        machine.TryBeginEnter(Duration);
        machine.Tick(Duration * 0.4f);

        machine.TryBeginExit(Duration, allowFromEntering: true);

        Assert.That(machine.OverviewAmount, Is.EqualTo(0.4f).Within(Tolerance));
    }

    [Test]
    public void TryBeginPrepare_FromNormal_PreparesAndIsActive()
    {
        var machine = new RoomOverviewStateMachine();

        Assert.That(machine.TryBeginPrepare(Duration, Duration), Is.True);
        Assert.That(machine.State, Is.EqualTo(RoomOverviewState.PreparingOverview));
        Assert.That(machine.IsActive, Is.True);
        Assert.That(machine.OverviewAmount, Is.EqualTo(0f));
    }

    [Test]
    public void TryBeginPrepare_WhilePreparing_IsRefused()
    {
        var machine = new RoomOverviewStateMachine();
        machine.TryBeginPrepare(Duration, Duration);

        Assert.That(machine.TryBeginPrepare(Duration, Duration), Is.False);
        Assert.That(machine.TryBeginEnter(Duration), Is.False);
        Assert.That(machine.State, Is.EqualTo(RoomOverviewState.PreparingOverview));
    }

    [Test]
    public void Tick_ReachingPrepareDuration_StartsEnteringWithEnterDuration()
    {
        const float enterDuration = 2f;
        var machine = new RoomOverviewStateMachine();
        machine.TryBeginPrepare(Duration, enterDuration);

        Assert.That(machine.Tick(HalfDuration), Is.False);
        Assert.That(machine.Tick(HalfDuration), Is.True);
        Assert.That(machine.State, Is.EqualTo(RoomOverviewState.EnteringOverview));
        Assert.That(machine.TransitionDuration, Is.EqualTo(enterDuration).Within(Tolerance));
        Assert.That(machine.OverviewAmount, Is.EqualTo(0f).Within(Tolerance));
    }

    [Test]
    public void TryBeginPrepare_ZeroDuration_StartsEnteringOnFirstTick()
    {
        var machine = new RoomOverviewStateMachine();
        machine.TryBeginPrepare(0f, Duration);

        Assert.That(machine.Tick(0f), Is.True);
        Assert.That(machine.State, Is.EqualTo(RoomOverviewState.EnteringOverview));
    }

    [Test]
    public void TryCancelPrepare_WhilePreparing_ReturnsToNormal()
    {
        var machine = new RoomOverviewStateMachine();
        machine.TryBeginPrepare(Duration, Duration);

        Assert.That(machine.TryCancelPrepare(), Is.True);
        Assert.That(machine.State, Is.EqualTo(RoomOverviewState.Normal));
        Assert.That(machine.IsActive, Is.False);
    }

    [Test]
    public void TryCancelPrepare_WhileEntering_IsRefused()
    {
        var machine = new RoomOverviewStateMachine();
        machine.TryBeginEnter(Duration);

        Assert.That(machine.TryCancelPrepare(), Is.False);
        Assert.That(machine.State, Is.EqualTo(RoomOverviewState.EnteringOverview));
    }

    [Test]
    public void TryBeginExit_WhilePreparing_IsRefused()
    {
        var machine = new RoomOverviewStateMachine();
        machine.TryBeginPrepare(Duration, Duration);

        Assert.That(machine.TryBeginExit(Duration, allowFromEntering: true), Is.False);
        Assert.That(machine.State, Is.EqualTo(RoomOverviewState.PreparingOverview));
    }

    private static RoomOverviewStateMachine InOverview()
    {
        var machine = new RoomOverviewStateMachine();
        machine.TryBeginEnter(Duration);
        machine.Tick(Duration);
        return machine;
    }
}
