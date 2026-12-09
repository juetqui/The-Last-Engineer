using NUnit.Framework;

public class StopReportTrackerTests
{
    private StopReportTracker _tracker;
    private object _first;
    private object _second;

    [SetUp]
    public void SetUp()
    {
        _tracker = new StopReportTracker();
        _first = new object();
        _second = new object();
    }

    [Test]
    public void Begin_WithNoParticipants_IsComplete()
    {
        _tracker.Begin();

        Assert.That(_tracker.IsComplete, Is.True);
    }

    [Test]
    public void Begin_WaitsForEveryRegisteredParticipant()
    {
        _tracker.Register(_first);
        _tracker.Register(_second);
        _tracker.Begin();

        _tracker.Report(_first);
        Assert.That(_tracker.IsComplete, Is.False);
        Assert.That(_tracker.PendingCount, Is.EqualTo(1));

        _tracker.Report(_second);
        Assert.That(_tracker.IsComplete, Is.True);
    }

    [Test]
    public void Report_Repeated_CountsOnce()
    {
        _tracker.Register(_first);
        _tracker.Register(_second);
        _tracker.Begin();

        _tracker.Report(_first);
        _tracker.Report(_first);

        Assert.That(_tracker.IsComplete, Is.False);
    }

    [Test]
    public void Unregister_WhilePending_CountsAsReported()
    {
        _tracker.Register(_first);
        _tracker.Register(_second);
        _tracker.Begin();

        _tracker.Report(_first);
        _tracker.Unregister(_second);

        Assert.That(_tracker.IsComplete, Is.True);
    }

    [Test]
    public void Register_AfterBegin_IsNotWaitedFor()
    {
        _tracker.Register(_first);
        _tracker.Begin();
        _tracker.Register(_second);

        _tracker.Report(_first);

        Assert.That(_tracker.IsComplete, Is.True);
    }

    [Test]
    public void Report_BeforeBegin_IsIgnored()
    {
        _tracker.Register(_first);
        _tracker.Report(_first);
        _tracker.Begin();

        Assert.That(_tracker.IsComplete, Is.False);
    }
}
