using NUnit.Framework;
using UnityEngine;

public class CameraConfinerRulesTests
{
    private const float Tolerance = 1e-4f;

    private static void AssertVector(Vector3 expected, Vector3 actual) =>
        Assert.That(Vector3.Distance(expected, actual), Is.LessThan(Tolerance), $"expected {expected}, got {actual}");

    [Test]
    public void SelectCorrection_InsideAnyVolume_IsZero()
    {
        Vector3 position = new Vector3(1f, 2f, 3f);
        Vector3[] closest = { new Vector3(5f, 2f, 3f), position };

        AssertVector(Vector3.zero, CameraConfinerRules.SelectCorrection(position, closest, 2));
    }

    [Test]
    public void SelectCorrection_OutsideAll_PointsToNearestVolume()
    {
        Vector3 position = Vector3.zero;
        Vector3[] closest = { new Vector3(4f, 0f, 0f), new Vector3(0f, 0f, -1f), new Vector3(0f, 3f, 0f) };

        AssertVector(new Vector3(0f, 0f, -1f), CameraConfinerRules.SelectCorrection(position, closest, 3));
    }

    [Test]
    public void SelectCorrection_IgnoresEntriesBeyondCount()
    {
        Vector3 position = Vector3.zero;
        Vector3[] closest = { new Vector3(4f, 0f, 0f), Vector3.zero };

        AssertVector(new Vector3(4f, 0f, 0f), CameraConfinerRules.SelectCorrection(position, closest, 1));
    }

    [Test]
    public void SelectCorrection_NoVolumes_IsZero()
    {
        AssertVector(Vector3.zero, CameraConfinerRules.SelectCorrection(Vector3.one, new Vector3[0], 0));
    }

    [Test]
    public void SelectCorrection_NullBuffer_IsZero()
    {
        AssertVector(Vector3.zero, CameraConfinerRules.SelectCorrection(Vector3.one, null, 3));
    }

    [Test]
    public void AbsorbJump_SmallChange_KeepsResidual()
    {
        Vector3 residual = new Vector3(0.1f, 0f, 0f);

        Vector3 result = CameraConfinerRules.AbsorbJump(residual, Vector3.zero, new Vector3(0.05f, 0f, 0f), 0.25f);

        AssertVector(residual, result);
    }

    [Test]
    public void AbsorbJump_LargeChange_KeepsAppliedCorrectionContinuous()
    {
        Vector3 residual = new Vector3(0.1f, 0f, 0f);
        Vector3 previousTarget = new Vector3(0f, 0f, 2f);
        Vector3 newTarget = new Vector3(-3f, 0f, 0f);

        Vector3 result = CameraConfinerRules.AbsorbJump(residual, previousTarget, newTarget, 0.25f);

        AssertVector(previousTarget + residual, newTarget + result);
    }

    [Test]
    public void DecayResidual_AfterDampTime_LeavesOnePercent()
    {
        Vector3 residual = new Vector3(10f, 0f, 0f);

        Vector3 result = CameraConfinerRules.DecayResidual(residual, 0.5f, 0.5f);

        AssertVector(new Vector3(0.1f, 0f, 0f), result);
    }

    [Test]
    public void DecayResidual_ShrinksWithoutOvershoot()
    {
        Vector3 residual = new Vector3(0f, 4f, 0f);
        for (int frame = 0; frame < 120; frame++)
        {
            Vector3 next = CameraConfinerRules.DecayResidual(residual, 0.6f, 1f / 60f);
            Assert.That(next.y, Is.GreaterThanOrEqualTo(0f));
            Assert.That(next.y, Is.LessThan(residual.y));
            residual = next;
        }
    }

    [Test]
    public void DecayResidual_InvalidPreviousState_Clears()
    {
        AssertVector(Vector3.zero, CameraConfinerRules.DecayResidual(Vector3.one, 0.6f, -1f));
    }

    [Test]
    public void DecayResidual_NoDamping_Clears()
    {
        AssertVector(Vector3.zero, CameraConfinerRules.DecayResidual(Vector3.one, 0f, 1f / 60f));
    }

    [Test]
    public void DecayResidual_ZeroDeltaTime_KeepsResidual()
    {
        Vector3 residual = new Vector3(1f, 2f, 3f);

        AssertVector(residual, CameraConfinerRules.DecayResidual(residual, 0.6f, 0f));
    }
}
