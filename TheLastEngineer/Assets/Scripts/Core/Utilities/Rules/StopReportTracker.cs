using System.Collections.Generic;

/// <summary>
/// Tracks which participants must report before a stop request is complete. Participants register
/// while they are active; <see cref="Begin"/> expects a report from each registered one. A participant
/// that unregisters while its report is pending counts as reported, so a disabled one never stalls.
/// </summary>
public class StopReportTracker
{
    private readonly HashSet<object> _registered = new HashSet<object>();
    private readonly HashSet<object> _pending = new HashSet<object>();

    /// <summary>True when every participant expected by the last <see cref="Begin"/> has reported.</summary>
    public bool IsComplete => _pending.Count == 0;

    /// <summary>Participants still expected to report.</summary>
    public int PendingCount => _pending.Count;

    public void Register(object participant)
    {
        if (participant != null) _registered.Add(participant);
    }

    public void Unregister(object participant)
    {
        if (participant == null) return;
        _registered.Remove(participant);
        _pending.Remove(participant);
    }

    /// <summary>Starts a request: every currently registered participant is expected to report once.</summary>
    public void Begin()
    {
        _pending.Clear();
        _pending.UnionWith(_registered);
    }

    /// <summary>Marks the participant as reported. Reports outside a request, or repeated, are ignored.</summary>
    public void Report(object participant)
    {
        if (participant != null) _pending.Remove(participant);
    }
}
