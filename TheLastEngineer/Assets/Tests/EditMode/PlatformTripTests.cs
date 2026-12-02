using System;
using NUnit.Framework;
using UnityEngine;

public class PlatformTripTests
{
    private const float Tolerance = 1e-5f;

    private static PlatformTrip Trip(params Vector3[] points)
    {
        var trip = new PlatformTrip();
        trip.Begin(points[0]);
        for (int i = 1; i < points.Length; i++)
            trip.AddPoint(points[i]);
        return trip;
    }

    [Test]
    public void PositionAt_Endpoints_AreTheStartAndTheEndExactly()
    {
        var trip = Trip(Vector3.zero, new Vector3(4f, 0f, 0f), new Vector3(4f, 3f, 0f));

        Assert.AreEqual(Vector3.zero, trip.PositionAt(0f));
        Assert.AreEqual(new Vector3(4f, 3f, 0f), trip.PositionAt(1f));
    }

    [Test]
    public void PositionAt_OutOfRange_IsClamped()
    {
        var trip = Trip(Vector3.zero, new Vector3(10f, 0f, 0f));

        Assert.AreEqual(Vector3.zero, trip.PositionAt(-1f));
        Assert.AreEqual(new Vector3(10f, 0f, 0f), trip.PositionAt(2f));
    }

    [Test]
    public void PositionAt_Waypoints_SplitsProgressByDistance()
    {
        // Segments of 4 and 6: 40% of the trip is exactly the waypoint, 70% is halfway along the second.
        var trip = Trip(Vector3.zero, new Vector3(4f, 0f, 0f), new Vector3(4f, 6f, 0f));

        Assert.AreEqual(10f, trip.Length, Tolerance);
        Assert.That(Vector3.Distance(new Vector3(4f, 0f, 0f), trip.PositionAt(0.4f)), Is.LessThan(Tolerance));
        Assert.That(Vector3.Distance(new Vector3(4f, 3f, 0f), trip.PositionAt(0.7f)), Is.LessThan(Tolerance));
        Assert.That(Vector3.Distance(new Vector3(2f, 0f, 0f), trip.PositionAt(0.2f)), Is.LessThan(Tolerance));
    }

    [Test]
    public void PositionAt_RepeatedPoint_IsSkippedWithoutDividingByZero()
    {
        var trip = Trip(Vector3.zero, Vector3.zero, new Vector3(2f, 0f, 0f));

        Assert.AreEqual(2f, trip.Length, Tolerance);
        Assert.That(Vector3.Distance(new Vector3(1f, 0f, 0f), trip.PositionAt(0.5f)), Is.LessThan(Tolerance));
    }

    [Test]
    public void PositionAt_PathThatTurnsBack_GoesOutAndBackInOneTrip()
    {
        var trip = Trip(Vector3.zero, new Vector3(5f, 0f, 0f), Vector3.zero);

        Assert.AreEqual(10f, trip.Length, Tolerance);
        Assert.That(Vector3.Distance(new Vector3(5f, 0f, 0f), trip.PositionAt(0.5f)), Is.LessThan(Tolerance));
        Assert.That(Vector3.Distance(new Vector3(2.5f, 0f, 0f), trip.PositionAt(0.75f)), Is.LessThan(Tolerance));
    }

    [Test]
    public void IsEmpty_StartOnTheTarget_IsTrueAndPositionIsTheEnd()
    {
        var trip = Trip(new Vector3(1f, 2f, 3f), new Vector3(1f, 2f, 3f));

        Assert.IsTrue(trip.IsEmpty);
        Assert.AreEqual(new Vector3(1f, 2f, 3f), trip.PositionAt(0f));
    }

    [Test]
    public void Begin_AfterAPreviousTrip_ClearsIt()
    {
        var trip = Trip(Vector3.zero, new Vector3(10f, 0f, 0f));

        trip.Begin(Vector3.one);
        trip.AddPoint(new Vector3(1f, 3f, 1f));

        Assert.AreEqual(2, trip.PointCount);
        Assert.AreEqual(2f, trip.Length, Tolerance);
    }

    [Test]
    public void PositionAtAndAddPoint_BeforeBegin_Throw()
    {
        var trip = new PlatformTrip();

        Assert.Throws<InvalidOperationException>(() => trip.PositionAt(0.5f));
        Assert.Throws<InvalidOperationException>(() => trip.AddPoint(Vector3.one));
    }
}
