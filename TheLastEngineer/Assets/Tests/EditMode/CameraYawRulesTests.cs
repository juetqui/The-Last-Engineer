using NUnit.Framework;
using UnityEngine;

public class CameraYawRulesTests
{
    private const float Tolerance = 1e-3f;
    private const float Fallback = 42f;

    [Test]
    public void YawBehind_FacingForward_IsZero()
    {
        Assert.That(CameraYawRules.YawBehind(Vector3.forward, Fallback), Is.EqualTo(0f).Within(Tolerance));
    }

    [Test]
    public void YawBehind_FacingRight_Is90()
    {
        Assert.That(CameraYawRules.YawBehind(Vector3.right, Fallback), Is.EqualTo(90f).Within(Tolerance));
    }

    [Test]
    public void YawBehind_FacingLeft_IsMinus90()
    {
        Assert.That(CameraYawRules.YawBehind(Vector3.left, Fallback), Is.EqualTo(-90f).Within(Tolerance));
    }

    [Test]
    public void YawBehind_FacingBack_Is180()
    {
        Assert.That(Mathf.Abs(CameraYawRules.YawBehind(Vector3.back, Fallback)), Is.EqualTo(180f).Within(Tolerance));
    }

    [Test]
    public void YawBehind_IgnoresVerticalComponent()
    {
        Vector3 facing = new Vector3(1f, 5f, 1f);
        Assert.That(CameraYawRules.YawBehind(facing, Fallback), Is.EqualTo(45f).Within(Tolerance));
    }

    [Test]
    public void YawBehind_NoHorizontalDirection_ReturnsFallback()
    {
        Assert.That(CameraYawRules.YawBehind(Vector3.zero, Fallback), Is.EqualTo(Fallback));
        Assert.That(CameraYawRules.YawBehind(Vector3.up, Fallback), Is.EqualTo(Fallback));
    }

    [TestCase(30f)]
    [TestCase(-135f)]
    [TestCase(170f)]
    public void YawBehind_MatchesCameraBasisConvention(float yaw)
    {
        // The movement basis builds forward as Euler(0, yaw, 0) * forward; recentering must invert it.
        Vector3 facing = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
        Assert.That(Mathf.DeltaAngle(yaw, CameraYawRules.YawBehind(facing, Fallback)), Is.EqualTo(0f).Within(Tolerance));
    }
}
