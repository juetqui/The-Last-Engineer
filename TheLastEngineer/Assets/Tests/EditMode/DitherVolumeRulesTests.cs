using System.Numerics;
using NUnit.Framework;

public class DitherVolumeRulesTests
{
    private const float Outside = 2f;
    private const float Inside = 0.25f;

    private static bool Intersects(Vector3 start, Vector3 end) => DitherVolumeRules.SegmentIntersectsUnitBox(start, end);

    [Test]
    public void SegmentIntersectsUnitBox_CrossesTheBox_ReturnsTrue()
    {
        Assert.IsTrue(Intersects(new Vector3(-Outside, 0f, 0f), new Vector3(Outside, 0f, 0f)));
    }

    [Test]
    public void SegmentIntersectsUnitBox_DiagonalThroughTheBox_ReturnsTrue()
    {
        Assert.IsTrue(Intersects(new Vector3(-Outside, -Outside, -Outside), new Vector3(Outside, Outside, Outside)));
    }

    [Test]
    public void SegmentIntersectsUnitBox_PassesBesideTheBox_ReturnsFalse()
    {
        Assert.IsFalse(Intersects(new Vector3(-Outside, Outside, 0f), new Vector3(Outside, Outside, 0f)));
    }

    [Test]
    public void SegmentIntersectsUnitBox_EndsBeforeReachingTheBox_ReturnsFalse()
    {
        Assert.IsFalse(Intersects(new Vector3(-Outside, 0f, 0f), new Vector3(-Outside / 2f, 0f, 0f)));
    }

    [Test]
    public void SegmentIntersectsUnitBox_EndInsideTheBox_ReturnsTrue()
    {
        Assert.IsTrue(Intersects(new Vector3(-Outside, 0f, 0f), new Vector3(Inside, 0f, 0f)));
    }

    [Test]
    public void SegmentIntersectsUnitBox_WhollyInsideTheBox_ReturnsTrue()
    {
        Assert.IsTrue(Intersects(new Vector3(-Inside, 0f, 0f), new Vector3(Inside, Inside, 0f)));
    }

    [Test]
    public void SegmentIntersectsUnitBox_TouchesAFace_ReturnsTrue()
    {
        var face = DitherVolumeRules.HalfExtent;
        Assert.IsTrue(Intersects(new Vector3(-Outside, face, 0f), new Vector3(Outside, face, 0f)));
    }

    [Test]
    public void SegmentIntersectsUnitBox_PointInsideTheBox_ReturnsTrue()
    {
        var point = new Vector3(Inside, 0f, Inside);
        Assert.IsTrue(Intersects(point, point));
    }

    [Test]
    public void SegmentIntersectsUnitBox_PointOutsideTheBox_ReturnsFalse()
    {
        var point = new Vector3(Outside, 0f, 0f);
        Assert.IsFalse(Intersects(point, point));
    }
}
