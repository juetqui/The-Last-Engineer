using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The path of one platform trip: from where the platform starts through the route's waypoints to the
/// station it stops at. Maps a 0..1 progress to a position by distance travelled, so the eased progress
/// gives the same speed curve on every trip whatever the number or length of its segments. No scene
/// state, so EditMode tests can reach it. Reused between trips to avoid allocating.
/// </summary>
public sealed class PlatformTrip
{
    /// <summary>A trip shorter than this is treated as already arrived (the platform starts on its target).</summary>
    public const float MinLength = 0.0001f;

    private readonly List<Vector3> _points = new List<Vector3>();
    private readonly List<float> _distanceAt = new List<float>();

    /// <summary>Total path length, in units.</summary>
    public float Length { get; private set; }

    public int PointCount => _points.Count;

    public bool IsEmpty => Length < MinLength;

    public Vector3 End => _points.Count > 0 ? _points[_points.Count - 1] : throw NotStarted();

    /// <summary>Clears the previous trip and starts a new one at <paramref name="start"/>.</summary>
    public void Begin(Vector3 start)
    {
        _points.Clear();
        _distanceAt.Clear();
        _points.Add(start);
        _distanceAt.Add(0f);
        Length = 0f;
    }

    /// <summary>Appends the next point the trip passes through (the last one added is where it ends).</summary>
    public void AddPoint(Vector3 point)
    {
        if (_points.Count == 0) throw NotStarted();

        Length += Vector3.Distance(_points[_points.Count - 1], point);
        _points.Add(point);
        _distanceAt.Add(Length);
    }

    /// <summary>Position after travelling <paramref name="progress"/> (0..1, clamped) of the path's length.</summary>
    public Vector3 PositionAt(float progress)
    {
        if (_points.Count == 0) throw NotStarted();

        if (progress >= 1f || IsEmpty) return End;
        if (progress <= 0f) return _points[0];

        float distance = progress * Length;

        for (int i = 1; i < _points.Count; i++)
        {
            if (distance > _distanceAt[i]) continue;

            float segment = _distanceAt[i] - _distanceAt[i - 1];
            float t = segment > 0f ? (distance - _distanceAt[i - 1]) / segment : 1f;
            return Vector3.Lerp(_points[i - 1], _points[i], t);
        }

        return End;
    }

    private static InvalidOperationException NotStarted() =>
        new InvalidOperationException($"{nameof(PlatformTrip)} has no points; call {nameof(Begin)} first.");
}
