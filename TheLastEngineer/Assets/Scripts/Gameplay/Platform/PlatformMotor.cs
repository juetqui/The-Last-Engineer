using UnityEngine;

public class PlatformMotor
{
    private readonly Rigidbody _body;
    private readonly Transform _transform;

    public PlatformMotor(Rigidbody body, Transform transform)
    {
        _body = body;
        _transform = transform;
    }

    /// <summary>Places the platform at <paramref name="position"/> and carries the passenger by the same displacement.</summary>
    public void MoveTo(Vector3 position, IMovablePassenger passenger)
    {
        Vector3 delta = position - _transform.position;
        if (delta == Vector3.zero) return;

        // Runs in Update before the player (ExecutionOrder.Platform) on purpose: Rigidbody.position moves
        // the kinematic body in the physics scene right away, so this frame's CharacterController.Move
        // collides with the floor where it is drawn. FixedUpdate + interpolation would leave the physics
        // pose up to a step ahead of the visual one and make the player jitter on vertical platforms.
        _body.position = position;
        _transform.position = position;
        passenger?.OnPlatformMoving(delta);
    }

    public void Stop(IMovablePassenger passenger)
    {
        passenger?.OnPlatformMoving(Vector3.zero);
    }
}
