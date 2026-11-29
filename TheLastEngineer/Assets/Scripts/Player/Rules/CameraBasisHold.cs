using UnityEngine;

/// <summary>
/// Camera-relative movement across a camera switch. When the live camera changes while the player
/// is holding a direction, movement keeps using the previous camera's basis, so crossing into a
/// room with another camera angle doesn't turn the player around mid-step. The new camera's basis
/// is adopted once the input is released or its direction changes more than an angle.
/// </summary>
public class CameraBasisHold
{
    private bool _holding;
    private Vector3 _heldForward;
    private Vector3 _heldRight;
    private Vector3 _heldInput;

    public bool IsHolding => _holding;

    /// <summary>
    /// Call when the live camera changes. Starts holding <paramref name="previousForward"/> /
    /// <paramref name="previousRight"/> if the input is above <paramref name="releaseThreshold"/>.
    /// A second switch while holding keeps the basis the player is already moving by.
    /// </summary>
    public void OnCameraChanged(Vector3 previousForward, Vector3 previousRight, Vector3 input, float releaseThreshold)
    {
        if (_holding || input.magnitude <= releaseThreshold) return;

        _holding = true;
        _heldForward = previousForward;
        _heldRight = previousRight;
        _heldInput = input;
    }

    /// <summary>Basis to move by this frame: the held one, or the live camera's.</summary>
    public void Resolve(Vector3 input, Vector3 cameraForward, Vector3 cameraRight,
        float releaseThreshold, float retargetAngle, out Vector3 forward, out Vector3 right)
    {
        if (_holding && (input.magnitude <= releaseThreshold || Vector3.Angle(input, _heldInput) > retargetAngle))
            _holding = false;

        forward = _holding ? _heldForward : cameraForward;
        right = _holding ? _heldRight : cameraRight;
    }
}
