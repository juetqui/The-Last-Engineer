using UnityEngine;

public class RouteManager
{
    private readonly Vector3[] _points;
    private readonly PlatformController _pc;
    private int _index;
    private int _dir = 1;

    public RouteManager(Vector3[] points, PlatformController platformController)
    {
        _points = points;
        _pc = platformController;
    }

    public bool IsValid => _points != null && _points.Length > 0;
    public Vector3 CurrentPoint => IsValid ? _points[_index] : Vector3.zero;
    public int TravelDir => _dir;

    public int CurrentIndex => _index;

    public void Advance()
    {
        if (!IsValid) return;

        RouteStep.Advance(_points.Length, _pc.isReversed, ref _index, ref _dir);
    }

    /// <summary>Index of the station the platform is heading to, or <see cref="RouteStep.NoStation"/>.</summary>
    public int NextStation(bool[] isStation)
    {
        if (!IsValid) return RouteStep.NoStation;

        return RouteStep.NextStation(isStation, _index, _dir, _pc.isReversed);
    }

    /// <summary>Advances from the current point to the next station, or <see cref="RouteStep.NoStation"/>.</summary>
    public int StepsToNextStation(bool[] isStation)
    {
        if (!IsValid) return RouteStep.NoStation;

        return RouteStep.StepsToNextStation(isStation, _index, _dir, _pc.isReversed);
    }

    /// <summary>
    /// Adds to <paramref name="trip"/> the current point and the <paramref name="steps"/> points after it, in
    /// travel order, without moving along the route.
    /// </summary>
    public void AppendPath(PlatformTrip trip, int steps)
    {
        if (!IsValid) return;

        int index = _index;
        int dir = _dir;
        trip.AddPoint(_points[index]);

        for (int i = 0; i < steps; i++)
        {
            RouteStep.Advance(_points.Length, _pc.isReversed, ref index, ref dir);
            trip.AddPoint(_points[index]);
        }
    }
}
