using System;

/// <summary>
/// Switches between the panels of a menu (State pattern: each <see cref="IMenuPanel"/> is a state).
/// Only one switch runs at a time and nothing takes input while it runs: the old panel is blocked
/// before it hides and the new one is unblocked only once it has finished showing.
/// </summary>
public sealed class MenuNavigator
{
    /// <summary>What happens between the old panel hiding and the new one showing (e.g. a camera move). Call onArrived when it ends.</summary>
    public delegate void Passage(Action onArrived);

    private IMenuPanel _incoming;
    // A Reset invalidates the callbacks of a switch that was still running.
    private int _switchId;

    public MenuNavigator(IMenuPanel initial)
    {
        Current = initial ?? throw new ArgumentNullException(nameof(initial));
        IsLocked = true;
    }

    public IMenuPanel Current { get; private set; }
    public bool IsTransitioning { get; private set; }

    /// <summary>Locked: shown but not taking input (the menu itself is opening, closing or leaving).</summary>
    public bool IsLocked { get; private set; }

    public bool AcceptsInput => !IsTransitioning && !IsLocked;

    /// <summary>Starts a switch to next. Returns false, and does nothing, while input isn't accepted.</summary>
    public bool GoTo(IMenuPanel next, Passage passage = null)
    {
        if (next == null || next == Current || !AcceptsInput) return false;

        int id = ++_switchId;
        IsTransitioning = true;
        _incoming = next;

        IMenuPanel previous = Current;
        previous.Block();
        previous.Hide(() =>
        {
            if (id != _switchId) return;

            Pass(passage, () =>
            {
                if (id != _switchId) return;

                Current = next;
                next.Show(() =>
                {
                    if (id != _switchId) return;

                    IsTransitioning = false;
                    _incoming = null;
                    next.Unblock();
                });
            });
        });

        return true;
    }

    /// <summary>Cancels any switch and leaves panel shown, locked; the panels involved in the switch are hidden.</summary>
    public void Reset(IMenuPanel panel)
    {
        if (panel == null) throw new ArgumentNullException(nameof(panel));

        _switchId++;
        IsTransitioning = false;
        IsLocked = true;

        SnapHiddenUnless(Current, panel);
        SnapHiddenUnless(_incoming, panel);
        _incoming = null;

        Current = panel;
        panel.Block();
        panel.SnapShown();
    }

    /// <summary>Blocks the current panel until <see cref="Unlock"/>.</summary>
    public void Lock()
    {
        IsLocked = true;
        Current.Block();
    }

    public void Unlock()
    {
        if (!IsLocked || IsTransitioning) return;

        IsLocked = false;
        Current.Unblock();
    }

    private static void Pass(Passage passage, Action onArrived)
    {
        if (passage == null) onArrived();
        else passage(onArrived);
    }

    private static void SnapHiddenUnless(IMenuPanel candidate, IMenuPanel keep)
    {
        if (candidate == null || candidate == keep) return;

        candidate.Block();
        candidate.SnapHidden();
    }
}
