using NUnit.Framework;
using UnityEngine;

public class CameraBasisHoldTests
{
    private const float ReleaseThreshold = 0.2f;
    private const float RetargetAngle = 45f;

    private static readonly Vector3 OldForward = Vector3.forward;
    private static readonly Vector3 OldRight = Vector3.right;
    private static readonly Vector3 NewForward = Vector3.right;
    private static readonly Vector3 NewRight = Vector3.back;
    private static readonly Vector3 Up = new Vector3(0f, 0f, 1f);

    private static void Resolve(CameraBasisHold hold, Vector3 input, out Vector3 forward, out Vector3 right) =>
        hold.Resolve(input, NewForward, NewRight, ReleaseThreshold, RetargetAngle, out forward, out right);

    [Test]
    public void Resolve_NoCameraChange_UsesLiveCamera()
    {
        var hold = new CameraBasisHold();

        Resolve(hold, Up, out var forward, out var right);

        Assert.AreEqual(NewForward, forward);
        Assert.AreEqual(NewRight, right);
    }

    [Test]
    public void Resolve_InputHeldAfterCameraChange_KeepsPreviousBasis()
    {
        var hold = new CameraBasisHold();
        hold.OnCameraChanged(OldForward, OldRight, Up, ReleaseThreshold);

        Resolve(hold, Up, out var forward, out var right);

        Assert.AreEqual(OldForward, forward);
        Assert.AreEqual(OldRight, right);
    }

    [Test]
    public void Resolve_InputReleased_AdoptsLiveCamera()
    {
        var hold = new CameraBasisHold();
        hold.OnCameraChanged(OldForward, OldRight, Up, ReleaseThreshold);

        Resolve(hold, Vector3.zero, out var forward, out _);

        Assert.AreEqual(NewForward, forward);
        Assert.IsFalse(hold.IsHolding);
    }

    [Test]
    public void Resolve_ReleasedThenPressedAgain_StaysOnLiveCamera()
    {
        var hold = new CameraBasisHold();
        hold.OnCameraChanged(OldForward, OldRight, Up, ReleaseThreshold);
        Resolve(hold, Vector3.zero, out _, out _);

        Resolve(hold, Up, out var forward, out _);

        Assert.AreEqual(NewForward, forward);
    }

    [Test]
    public void Resolve_DirectionTurnsPastAngle_AdoptsLiveCamera()
    {
        var hold = new CameraBasisHold();
        hold.OnCameraChanged(OldForward, OldRight, Up, ReleaseThreshold);

        Resolve(hold, new Vector3(1f, 0f, 0f), out var forward, out _);

        Assert.AreEqual(NewForward, forward);
    }

    [Test]
    public void Resolve_DirectionTurnsWithinAngle_KeepsPreviousBasis()
    {
        var hold = new CameraBasisHold();
        hold.OnCameraChanged(OldForward, OldRight, Up, ReleaseThreshold);

        Resolve(hold, new Vector3(0.3f, 0f, 1f), out var forward, out _);

        Assert.AreEqual(OldForward, forward);
    }

    [Test]
    public void OnCameraChanged_NoInput_DoesNotHold()
    {
        var hold = new CameraBasisHold();

        hold.OnCameraChanged(OldForward, OldRight, Vector3.zero, ReleaseThreshold);

        Assert.IsFalse(hold.IsHolding);
    }

    [Test]
    public void OnCameraChanged_WhileHolding_KeepsFirstBasis()
    {
        var hold = new CameraBasisHold();
        hold.OnCameraChanged(OldForward, OldRight, Up, ReleaseThreshold);

        hold.OnCameraChanged(Vector3.left, Vector3.forward, Up, ReleaseThreshold);
        Resolve(hold, Up, out var forward, out _);

        Assert.AreEqual(OldForward, forward);
    }
}
