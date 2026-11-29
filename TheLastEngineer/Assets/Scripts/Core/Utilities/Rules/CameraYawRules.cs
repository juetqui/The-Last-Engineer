using UnityEngine;

/// <summary>
/// Pure math for recentering an orbital camera's horizontal axis behind a target. Yaw follows the
/// orbital follow's convention (world space): yaw 0 puts the camera at -Z looking towards +Z, and
/// <c>Quaternion.Euler(0, yaw, 0) * Vector3.forward</c> is the camera's horizontal forward.
/// </summary>
public static class CameraYawRules
{
    /// <summary>Squared horizontal length under which a facing has no usable direction.</summary>
    public const float MinHorizontalSqr = 1e-6f;

    /// <summary>
    /// Yaw in (-180, 180] that places the camera behind <paramref name="facing"/>, ignoring its
    /// vertical component. Returns <paramref name="fallbackYaw"/> when the facing has no horizontal
    /// direction (zero or straight up/down).
    /// </summary>
    public static float YawBehind(Vector3 facing, float fallbackYaw)
    {
        float horizontalSqr = facing.x * facing.x + facing.z * facing.z;
        if (horizontalSqr < MinHorizontalSqr) return fallbackYaw;
        return Mathf.Atan2(facing.x, facing.z) * Mathf.Rad2Deg;
    }
}
