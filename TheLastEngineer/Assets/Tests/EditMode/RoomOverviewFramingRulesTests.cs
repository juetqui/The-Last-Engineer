using NUnit.Framework;
using UnityEngine;

public class RoomOverviewFramingRulesTests
{
    private const float Tolerance = 1e-3f;
    private const float TopDownPitch = 90f;
    private const float FieldOfView = 90f;
    private const float SquareAspect = 1f;
    private const float NoPadding = 1f;

    // Flat 10 x 10 room on the ground, centered at the origin.
    private static readonly Vector3 RoomCenter = Vector3.zero;
    private static readonly Vector3 FlatRoomSize = new Vector3(10f, 0f, 10f);

    [Test]
    public void Orientation_Pitch90_LooksStraightDown()
    {
        Vector3 forward = RoomOverviewFramingRules.Orientation(TopDownPitch, 0f) * Vector3.forward;

        Assert.That(Vector3.Distance(forward, Vector3.down), Is.LessThan(Tolerance));
    }

    [Test]
    public void Orientation_PitchBelowMinimum_IsClamped()
    {
        Quaternion clamped = RoomOverviewFramingRules.Orientation(0f, 0f);
        Quaternion minimum = RoomOverviewFramingRules.Orientation(RoomOverviewFramingRules.MinPitch, 0f);

        Assert.That(Quaternion.Angle(clamped, minimum), Is.LessThan(Tolerance));
    }

    [Test]
    public void DistanceForHeight_TopDown_EqualsHeight()
    {
        Assert.That(RoomOverviewFramingRules.DistanceForHeight(20f, TopDownPitch), Is.EqualTo(20f).Within(Tolerance));
    }

    [Test]
    public void DistanceForHeight_Pitch30_IsTwiceHeight()
    {
        Assert.That(RoomOverviewFramingRules.DistanceForHeight(10f, 30f), Is.EqualTo(20f).Within(Tolerance));
    }

    [Test]
    public void FitPerspectiveDistance_TopDown90Fov_EqualsHalfWidth()
    {
        // tan(45) = 1: half width 5 needs distance 5.
        float distance = RoomOverviewFramingRules.FitPerspectiveDistance(
            RoomCenter, TopDownView(), RoomCenter, Quaternion.identity, FlatRoomSize, FieldOfView, SquareAspect, NoPadding);

        Assert.That(distance, Is.EqualTo(5f).Within(Tolerance));
    }

    [Test]
    public void FitPerspectiveDistance_WithPadding_IsLarger()
    {
        float tight = RoomOverviewFramingRules.FitPerspectiveDistance(
            RoomCenter, TopDownView(), RoomCenter, Quaternion.identity, FlatRoomSize, FieldOfView, SquareAspect, NoPadding);
        float padded = RoomOverviewFramingRules.FitPerspectiveDistance(
            RoomCenter, TopDownView(), RoomCenter, Quaternion.identity, FlatRoomSize, FieldOfView, SquareAspect, 1.5f);

        Assert.That(padded, Is.GreaterThan(tight));
    }

    [Test]
    public void FitPerspectiveDistance_Fitted_EveryCornerInsideFrustum()
    {
        Quaternion view = RoomOverviewFramingRules.Orientation(70f, 30f);
        Vector3 size = new Vector3(12f, 4f, 8f);
        Quaternion roomRotation = Quaternion.Euler(0f, 20f, 0f);
        const float aspect = 16f / 9f;
        const float fov = 40f;

        float distance = RoomOverviewFramingRules.FitPerspectiveDistance(RoomCenter, view, RoomCenter, roomRotation, size, fov, aspect, NoPadding);
        Vector3 camera = RoomOverviewFramingRules.PositionFor(RoomCenter, view, distance);

        float tanV = Mathf.Tan(0.5f * fov * Mathf.Deg2Rad);
        float tanH = tanV * aspect;
        for (int i = 0; i < 8; i++)
        {
            Vector3 p = Quaternion.Inverse(view) * (RoomOverviewFramingRules.Corner(RoomCenter, roomRotation, size, i) - camera);
            Assert.That(p.z, Is.GreaterThan(0f), $"corner {i} behind the camera");
            Assert.That(Mathf.Abs(p.x), Is.LessThanOrEqualTo(p.z * tanH + Tolerance), $"corner {i} outside horizontally");
            Assert.That(Mathf.Abs(p.y), Is.LessThanOrEqualTo(p.z * tanV + Tolerance), $"corner {i} outside vertically");
        }
    }

    [Test]
    public void FitOrthographicSize_WideRoom_UsesWidthOverAspect()
    {
        Vector3 wideRoom = new Vector3(20f, 0f, 10f);
        Vector3 camera = RoomOverviewFramingRules.PositionFor(RoomCenter, TopDownView(), 10f);

        float size = RoomOverviewFramingRules.FitOrthographicSize(camera, TopDownView(), RoomCenter, Quaternion.identity, wideRoom, 2f, NoPadding);

        // Half width 10 / aspect 2 = 5, equal to half depth 5.
        Assert.That(size, Is.EqualTo(5f).Within(Tolerance));
    }

    [Test]
    public void FitOrthographicDistance_TallRoom_KeepsClearanceAboveTop()
    {
        Vector3 tallRoom = new Vector3(10f, 6f, 10f);

        float distance = RoomOverviewFramingRules.FitOrthographicDistance(RoomCenter, TopDownView(), RoomCenter, Quaternion.identity, tallRoom, 2f);

        // Top face is 3 above the focus; plus 2 clearance.
        Assert.That(distance, Is.EqualTo(5f).Within(Tolerance));
    }

    [Test]
    public void BoxContains_PointInside_IsTrue()
    {
        Assert.That(RoomOverviewFramingRules.BoxContains(RoomCenter, Quaternion.identity, new Vector3(10f, 4f, 10f), new Vector3(4f, 1f, -4f)), Is.True);
    }

    [Test]
    public void BoxContains_PointOutside_IsFalse()
    {
        Assert.That(RoomOverviewFramingRules.BoxContains(RoomCenter, Quaternion.identity, new Vector3(10f, 4f, 10f), new Vector3(6f, 1f, 0f)), Is.False);
    }

    [Test]
    public void BoxContains_RotatedBox_UsesItsAxes()
    {
        // A thin box rotated 90 degrees around Y runs along X instead of Z.
        Vector3 thin = new Vector3(2f, 2f, 20f);
        Quaternion rotated = Quaternion.Euler(0f, 90f, 0f);

        Assert.That(RoomOverviewFramingRules.BoxContains(RoomCenter, rotated, thin, new Vector3(8f, 0f, 0f)), Is.True);
        Assert.That(RoomOverviewFramingRules.BoxContains(RoomCenter, rotated, thin, new Vector3(0f, 0f, 8f)), Is.False);
    }

    [Test]
    public void BoxWorldBounds_Unrotated_MatchesBox()
    {
        Bounds bounds = RoomOverviewFramingRules.BoxWorldBounds(new Vector3(1f, 2f, 3f), Quaternion.identity, new Vector3(4f, 2f, 6f));

        Assert.That(Vector3.Distance(bounds.center, new Vector3(1f, 2f, 3f)), Is.LessThan(Tolerance));
        Assert.That(Vector3.Distance(bounds.size, new Vector3(4f, 2f, 6f)), Is.LessThan(Tolerance));
    }

    [Test]
    public void BoxWorldBounds_Rotated45_EnclosesCorners()
    {
        Bounds bounds = RoomOverviewFramingRules.BoxWorldBounds(RoomCenter, Quaternion.Euler(0f, 45f, 0f), new Vector3(2f, 2f, 2f));

        // A 2x2 square turned 45 degrees spans its diagonal, 2 * sqrt(2), on X and Z.
        Assert.That(bounds.size.x, Is.EqualTo(2f * Mathf.Sqrt(2f)).Within(Tolerance));
        Assert.That(bounds.size.z, Is.EqualTo(2f * Mathf.Sqrt(2f)).Within(Tolerance));
    }

    // L-shaped room: a 10 x 10 square plus a 10 x 4 corridor turned 45 degrees off its east side.
    private static OrientedBox[] LShapedRoom() => new[]
    {
        new OrientedBox(Vector3.zero, Quaternion.identity, new Vector3(10f, 4f, 10f)),
        new OrientedBox(new Vector3(9f, 0f, 3f), Quaternion.Euler(0f, 45f, 0f), new Vector3(10f, 4f, 4f)),
    };

    [Test]
    public void UnionContains_PointInSecondBoxOnly_IsTrue()
    {
        Vector3 inCorridor = new Vector3(9f, 0f, 3f);

        Assert.That(RoomOverviewFramingRules.BoxContains(Vector3.zero, Quaternion.identity, new Vector3(10f, 4f, 10f), inCorridor), Is.False);
        Assert.That(RoomOverviewFramingRules.UnionContains(LShapedRoom(), inCorridor), Is.True);
    }

    [Test]
    public void UnionContains_PointInNoBox_IsFalse()
    {
        Assert.That(RoomOverviewFramingRules.UnionContains(LShapedRoom(), new Vector3(0f, 0f, 20f)), Is.False);
    }

    [Test]
    public void UnionContains_NoBoxes_IsFalse()
    {
        Assert.That(RoomOverviewFramingRules.UnionContains(new OrientedBox[0], Vector3.zero), Is.False);
    }

    [Test]
    public void UnionVolume_SumsBoxes()
    {
        Assert.That(RoomOverviewFramingRules.UnionVolume(LShapedRoom()), Is.EqualTo(400f + 160f).Within(Tolerance));
    }

    [Test]
    public void UnionWorldBounds_EnclosesEveryBox()
    {
        OrientedBox[] boxes = LShapedRoom();
        Bounds union = RoomOverviewFramingRules.UnionWorldBounds(boxes);

        for (int b = 0; b < boxes.Length; b++)
        {
            for (int i = 0; i < 8; i++)
            {
                Vector3 corner = RoomOverviewFramingRules.Corner(boxes[b].Center, boxes[b].Rotation, boxes[b].Size, i);
                Assert.That(union.Contains(corner) || union.SqrDistance(corner) < Tolerance, Is.True, $"box {b} corner {i} outside the union bounds");
            }
        }
    }

    [Test]
    public void FitPerspectiveDistance_SingleBoxList_MatchesSingleBoxOverload()
    {
        Quaternion view = RoomOverviewFramingRules.Orientation(70f, 30f);
        Vector3 size = new Vector3(12f, 4f, 8f);
        Quaternion rotation = Quaternion.Euler(0f, 20f, 0f);

        float single = RoomOverviewFramingRules.FitPerspectiveDistance(RoomCenter, view, RoomCenter, rotation, size, 40f, 16f / 9f, NoPadding);
        float list = RoomOverviewFramingRules.FitPerspectiveDistance(RoomCenter, view, new[] { new OrientedBox(RoomCenter, rotation, size) }, 40f, 16f / 9f, NoPadding);

        Assert.That(list, Is.EqualTo(single).Within(Tolerance));
    }

    [Test]
    public void FitPerspectiveDistance_Union_EveryCornerOfEveryBoxInsideFrustum()
    {
        OrientedBox[] boxes = LShapedRoom();
        Quaternion view = RoomOverviewFramingRules.Orientation(75f, 0f);
        Vector3 focus = RoomOverviewFramingRules.UnionWorldBounds(boxes).center;
        const float aspect = 16f / 9f;
        const float fov = 40f;

        float distance = RoomOverviewFramingRules.FitPerspectiveDistance(focus, view, boxes, fov, aspect, NoPadding);
        Vector3 camera = RoomOverviewFramingRules.PositionFor(focus, view, distance);

        float tanV = Mathf.Tan(0.5f * fov * Mathf.Deg2Rad);
        float tanH = tanV * aspect;
        for (int b = 0; b < boxes.Length; b++)
        {
            for (int i = 0; i < 8; i++)
            {
                Vector3 p = Quaternion.Inverse(view) * (RoomOverviewFramingRules.Corner(boxes[b].Center, boxes[b].Rotation, boxes[b].Size, i) - camera);
                Assert.That(p.z, Is.GreaterThan(0f), $"box {b} corner {i} behind the camera");
                Assert.That(Mathf.Abs(p.x), Is.LessThanOrEqualTo(p.z * tanH + Tolerance), $"box {b} corner {i} outside horizontally");
                Assert.That(Mathf.Abs(p.y), Is.LessThanOrEqualTo(p.z * tanV + Tolerance), $"box {b} corner {i} outside vertically");
            }
        }
    }

    [Test]
    public void FitPerspectiveDistance_Union_IsAtLeastEachBoxAlone()
    {
        OrientedBox[] boxes = LShapedRoom();
        Quaternion view = TopDownView();

        float union = RoomOverviewFramingRules.FitPerspectiveDistance(RoomCenter, view, boxes, FieldOfView, SquareAspect, NoPadding);
        for (int b = 0; b < boxes.Length; b++)
        {
            float alone = RoomOverviewFramingRules.FitPerspectiveDistance(RoomCenter, view, new[] { boxes[b] }, FieldOfView, SquareAspect, NoPadding);
            Assert.That(union, Is.GreaterThanOrEqualTo(alone - Tolerance), $"box {b}");
        }
    }

    [Test]
    public void FitOrthographicSize_Union_CoversWiderBox()
    {
        OrientedBox[] boxes =
        {
            new OrientedBox(Vector3.zero, Quaternion.identity, new Vector3(4f, 1f, 4f)),
            new OrientedBox(new Vector3(0f, 0f, 10f), Quaternion.identity, new Vector3(4f, 1f, 4f)),
        };
        Vector3 camera = new Vector3(0f, 20f, 0f);

        // Top-down over the first box: the second one reaches z = 12, so half the view height is 12.
        float size = RoomOverviewFramingRules.FitOrthographicSize(camera, TopDownView(), boxes, SquareAspect, NoPadding);

        Assert.That(size, Is.EqualTo(12f).Within(Tolerance));
    }

    [Test]
    public void FitOrthographicDistance_Union_KeepsTallestBoxInFront()
    {
        OrientedBox[] boxes =
        {
            new OrientedBox(Vector3.zero, Quaternion.identity, new Vector3(4f, 2f, 4f)),
            new OrientedBox(new Vector3(6f, 0f, 0f), Quaternion.identity, new Vector3(4f, 10f, 4f)),
        };

        // Top-down from the origin: the tall box's top is at y = 5, plus 2 of clearance.
        float distance = RoomOverviewFramingRules.FitOrthographicDistance(RoomCenter, TopDownView(), boxes, 2f);

        Assert.That(distance, Is.EqualTo(7f).Within(Tolerance));
    }

    [Test]
    public void OrientedBox_NonPositiveSize_IsInvalid()
    {
        Assert.That(new OrientedBox(Vector3.zero, Quaternion.identity, new Vector3(1f, 0f, 1f)).IsValid, Is.False);
        Assert.That(new OrientedBox(Vector3.zero, Quaternion.identity, new Vector3(1f, 1f, 1f)).IsValid, Is.True);
    }

    private static Quaternion TopDownView() => RoomOverviewFramingRules.Orientation(TopDownPitch, 0f);
}
