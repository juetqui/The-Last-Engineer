using NUnit.Framework;
using UnityEngine;

public class ProximityIntensityRulesTests
{
    private const float Tolerance = 1e-4f;
    private const float Reference = 10f;

    [Test]
    public void Closeness_OnObjective_IsOne()
    {
        Assert.That(ProximityIntensityRules.Closeness(0f, Reference), Is.EqualTo(1f).Within(Tolerance));
    }

    [Test]
    public void Closeness_AtReference_IsZero()
    {
        Assert.That(ProximityIntensityRules.Closeness(Reference, Reference), Is.EqualTo(0f).Within(Tolerance));
    }

    [Test]
    public void Closeness_BeyondReference_StaysZero()
    {
        Assert.That(ProximityIntensityRules.Closeness(Reference * 3f, Reference), Is.EqualTo(0f).Within(Tolerance));
    }

    [Test]
    public void Closeness_Halfway_IsHalf()
    {
        Assert.That(ProximityIntensityRules.Closeness(Reference * 0.5f, Reference), Is.EqualTo(0.5f).Within(Tolerance));
    }

    [Test]
    public void Closeness_ZeroReference_IsOneWithoutDividingByZero()
    {
        Assert.That(ProximityIntensityRules.Closeness(5f, 0f), Is.EqualTo(1f).Within(Tolerance));
    }

    [Test]
    public void Evaluate_NullCurve_IsLinear()
    {
        Assert.That(ProximityIntensityRules.Evaluate(Reference * 0.25f, Reference, null), Is.EqualTo(0.75f).Within(Tolerance));
    }

    [Test]
    public void Evaluate_EmptyCurve_IsLinear()
    {
        Assert.That(ProximityIntensityRules.Evaluate(Reference * 0.25f, Reference, new AnimationCurve()), Is.EqualTo(0.75f).Within(Tolerance));
    }

    [Test]
    public void Evaluate_AppliesCurve()
    {
        // Squared response: closeness 0.5 -> 0.25 (sampled close to the curve's shape).
        var squared = new AnimationCurve(new Keyframe(0f, 0f, 0f, 0f), new Keyframe(1f, 1f, 2f, 2f));
        float expected = squared.Evaluate(0.5f);

        Assert.That(ProximityIntensityRules.Evaluate(Reference * 0.5f, Reference, squared), Is.EqualTo(expected).Within(Tolerance));
        Assert.That(expected, Is.LessThan(0.5f));
    }

    [Test]
    public void Evaluate_CurveOutOfRange_IsClamped()
    {
        var overshoot = AnimationCurve.Constant(0f, 1f, 2f);
        Assert.That(ProximityIntensityRules.Evaluate(0f, Reference, overshoot), Is.EqualTo(1f).Within(Tolerance));
    }
}
