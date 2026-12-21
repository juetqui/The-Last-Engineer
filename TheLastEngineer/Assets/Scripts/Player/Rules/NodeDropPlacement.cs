using UnityEngine;

/// <summary>
/// Picks where a dropped node lands so it never ends up inside another collider: if the drop
/// point is occupied, it walks back toward the player in fixed steps until the node fits, and
/// falls back to the player's feet (at the drop height) when nothing in between is free.
/// The node lands unrotated and at scale 1 (NodeController.Attach), so its capsule is read in
/// those terms.
/// </summary>
public static class NodeDropPlacement
{
    /// <summary>Smallest step allowed, so a misconfigured step can't loop for ever.</summary>
    public const float MinStep = 0.01f;

    /// <param name="shape">The node's capsule (its local center, radius, height and direction are used).</param>
    /// <param name="dropPos">Where the node would land.</param>
    /// <param name="playerPos">The player; only its horizontal position is used.</param>
    /// <param name="blockMask">Layers that count as obstacles (triggers are always ignored).</param>
    /// <param name="ignoreRoot">Colliders under this transform (the player) never block. May be null.</param>
    /// <param name="step">Distance moved toward the player per attempt.</param>
    /// <param name="skin">Shrinks the checked radius, so merely touching a surface doesn't count.</param>
    /// <param name="floorClearance">Lifts the bottom of the checked capsule, so the floor and small steps don't count.</param>
    /// <param name="buffer">Reused overlap buffer; must not be empty.</param>
    public static Vector3 Resolve(CapsuleCollider shape, Vector3 dropPos, Vector3 playerPos, int blockMask,
        Transform ignoreRoot, float step, float skin, float floorClearance, Collider[] buffer)
    {
        if (shape == null || buffer == null || buffer.Length == 0) return dropPos;

        Vector3 target = new Vector3(playerPos.x, dropPos.y, playerPos.z);
        float distance = Vector3.Distance(dropPos, target);
        float stride = Mathf.Max(step, MinStep);
        int attempts = Mathf.CeilToInt(distance / stride);

        for (int i = 0; i <= attempts; i++)
        {
            Vector3 candidate = Vector3.MoveTowards(dropPos, target, i * stride);
            if (IsFree(shape, candidate, blockMask, ignoreRoot, skin, floorClearance, buffer)) return candidate;
        }

        return target;
    }

    public static bool IsFree(CapsuleCollider shape, Vector3 position, int blockMask, Transform ignoreRoot,
        float skin, float floorClearance, Collider[] buffer)
    {
        float radius = Mathf.Max(shape.radius - Mathf.Max(skin, 0f), 0f);
        float halfSegment = Mathf.Max(shape.height * 0.5f - shape.radius, 0f);
        Vector3 axis = shape.direction == 0 ? Vector3.right : shape.direction == 2 ? Vector3.forward : Vector3.up;
        Vector3 center = position + shape.center;

        Vector3 upper = center + axis * halfSegment;
        Vector3 lower = center - axis * halfSegment;
        if (lower.y > upper.y) (upper, lower) = (lower, upper);
        lower.y = Mathf.Min(lower.y + Mathf.Max(floorClearance, 0f), upper.y);

        int count = Physics.OverlapCapsuleNonAlloc(upper, lower, radius, buffer, blockMask, QueryTriggerInteraction.Ignore);

        for (int i = 0; i < count; i++)
        {
            Collider hit = buffer[i];
            buffer[i] = null;
            if (hit == null || hit == shape) continue;
            if (ignoreRoot != null && hit.transform.IsChildOf(ignoreRoot)) continue;

            for (int j = i + 1; j < count; j++) buffer[j] = null;
            return false;
        }

        return true;
    }
}
