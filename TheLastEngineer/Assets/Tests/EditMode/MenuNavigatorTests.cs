using System;
using NUnit.Framework;

public class MenuNavigatorTests
{
    /// <summary>A panel whose transitions end only when the test says so.</summary>
    private sealed class FakePanel : IMenuPanel
    {
        public bool IsBlocked = true;
        public bool IsShown;
        public int UnblockCount;
        public Action PendingShow;
        public Action PendingHide;

        public void Block() => IsBlocked = true;

        public void Unblock()
        {
            IsBlocked = false;
            UnblockCount++;
        }

        public void Show(Action onShown)
        {
            IsShown = true;
            PendingShow = onShown;
        }

        public void Hide(Action onHidden)
        {
            IsShown = false;
            PendingHide = onHidden;
        }

        public void SnapShown()
        {
            IsShown = true;
            PendingShow = null;
        }

        public void SnapHidden()
        {
            IsShown = false;
            PendingHide = null;
        }

        public void FinishShow() => Take(ref PendingShow)();
        public void FinishHide() => Take(ref PendingHide)();

        private static Action Take(ref Action pending)
        {
            var action = pending ?? throw new InvalidOperationException("No transition pending.");
            pending = null;
            return action;
        }
    }

    private FakePanel _pause;
    private FakePanel _options;
    private MenuNavigator _navigator;

    [SetUp]
    public void SetUp()
    {
        _pause = new FakePanel();
        _options = new FakePanel();
        _navigator = new MenuNavigator(_pause);
        _navigator.Reset(_pause);
        _navigator.Unlock();
    }

    [Test]
    public void Constructor_NullPanel_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new MenuNavigator(null));
    }

    [Test]
    public void New_IsLocked_AcceptsNoInput()
    {
        var navigator = new MenuNavigator(new FakePanel());

        Assert.That(navigator.IsLocked, Is.True);
        Assert.That(navigator.AcceptsInput, Is.False);
    }

    [Test]
    public void Unlock_AfterReset_UnblocksCurrentPanel()
    {
        Assert.That(_pause.IsBlocked, Is.False);
        Assert.That(_navigator.AcceptsInput, Is.True);
    }

    [Test]
    public void GoTo_BlocksCurrentPanelBeforeItHides()
    {
        _navigator.GoTo(_options);

        Assert.That(_pause.IsBlocked, Is.True);
        Assert.That(_navigator.IsTransitioning, Is.True);
        Assert.That(_navigator.AcceptsInput, Is.False);
    }

    [Test]
    public void GoTo_WhileTransitioning_IsRefused()
    {
        var other = new FakePanel();
        _navigator.GoTo(_options);

        Assert.That(_navigator.GoTo(other), Is.False);
        Assert.That(other.IsShown, Is.False);
    }

    [Test]
    public void GoTo_WhileLocked_IsRefused()
    {
        _navigator.Lock();

        Assert.That(_navigator.GoTo(_options), Is.False);
        Assert.That(_pause.PendingHide, Is.Null);
    }

    [Test]
    public void GoTo_SamePanel_IsRefused()
    {
        Assert.That(_navigator.GoTo(_pause), Is.False);
        Assert.That(_navigator.IsTransitioning, Is.False);
    }

    [Test]
    public void GoTo_NextShowsOnlyAfterPreviousHid()
    {
        _navigator.GoTo(_options);

        Assert.That(_options.IsShown, Is.False);

        _pause.FinishHide();

        Assert.That(_options.IsShown, Is.True);
        Assert.That(_navigator.Current, Is.SameAs(_options));
    }

    [Test]
    public void GoTo_NextStaysBlockedUntilItFinishedShowing()
    {
        _navigator.GoTo(_options);
        _pause.FinishHide();

        Assert.That(_options.IsBlocked, Is.True);
        Assert.That(_navigator.IsTransitioning, Is.True);

        _options.FinishShow();

        Assert.That(_options.IsBlocked, Is.False);
        Assert.That(_navigator.AcceptsInput, Is.True);
    }

    [Test]
    public void GoTo_WithPassage_ShowsNextOnlyAfterArrival()
    {
        Action arrive = null;
        _navigator.GoTo(_options, onArrived => arrive = onArrived);
        _pause.FinishHide();

        Assert.That(_options.IsShown, Is.False);

        arrive();

        Assert.That(_options.IsShown, Is.True);
    }

    [Test]
    public void Reset_DuringSwitch_IgnoresLateCallbacks()
    {
        _navigator.GoTo(_options);
        var lateHide = _pause.PendingHide;

        _navigator.Reset(_pause);
        lateHide();

        Assert.That(_options.IsShown, Is.False);
        Assert.That(_navigator.Current, Is.SameAs(_pause));
        Assert.That(_navigator.IsTransitioning, Is.False);
    }

    [Test]
    public void Reset_WhileIncomingShows_HidesIncomingAndLocks()
    {
        _navigator.GoTo(_options);
        _pause.FinishHide();

        _navigator.Reset(_pause);

        Assert.That(_options.IsShown, Is.False);
        Assert.That(_options.IsBlocked, Is.True);
        Assert.That(_pause.IsShown, Is.True);
        Assert.That(_pause.IsBlocked, Is.True);
        Assert.That(_navigator.IsLocked, Is.True);
    }

    [Test]
    public void Unlock_WhileTransitioning_DoesNotUnblock()
    {
        _navigator.GoTo(_options);
        _navigator.Lock();
        int unblocks = _pause.UnblockCount;

        _navigator.Unlock();

        Assert.That(_pause.UnblockCount, Is.EqualTo(unblocks));
        Assert.That(_navigator.IsLocked, Is.True);
    }

    [Test]
    public void Lock_BlocksCurrentPanel()
    {
        _navigator.Lock();

        Assert.That(_pause.IsBlocked, Is.True);
        Assert.That(_navigator.AcceptsInput, Is.False);
    }
}
