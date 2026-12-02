/// <summary>
/// Travels one trip to the next station with the fixed eased curve. Losing power doesn't interrupt it: the
/// platform finishes the trip and <see cref="PlatformController.CompleteTrip"/> decides whether it waits there
/// or comes to rest.
/// </summary>
public class MovingState : IPlatformState
{
    private readonly PlatformController _pc;

    public MovingState(PlatformController pc) { _pc = pc; }

    public void Enter()
    {
        _pc.BeginTrip();
        _pc.NotifyMoving(true);
    }

    public void Tick(float d)
    {
        // Move first: the frame that reaches the end lands exactly on it and the passenger gets that last delta.
        if (!_pc.TravelStep()) return;

        _pc.StopPassenger();
        _pc.CompleteTrip();
    }

    public void Exit() { }
}
