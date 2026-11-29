using UnityEngine;

/// <summary>
/// Draws a collider's shape with Gizmos (fill + wire). Only call it from OnDrawGizmos* callbacks.
/// Capsules are approximated with two spheres joined by four lines.
/// </summary>
public static class ColliderGizmos
{
    private const int CapsuleAxisX = 0;
    private const int CapsuleAxisZ = 2;
    private const int CapsuleSideLines = 4;
    private const float NearlyParallelDot = 0.99f;

    public static void Draw(Collider collider, Color wireColor, float fillAlpha)
    {
        if (collider == null) return;

        Matrix4x4 previousMatrix = Gizmos.matrix;
        Color previousColor = Gizmos.color;
        Color fillColor = new Color(wireColor.r, wireColor.g, wireColor.b, fillAlpha);

        switch (collider)
        {
            case BoxCollider box:
                Gizmos.matrix = box.transform.localToWorldMatrix;
                Gizmos.color = fillColor;
                Gizmos.DrawCube(box.center, box.size);
                Gizmos.color = wireColor;
                Gizmos.DrawWireCube(box.center, box.size);
                break;

            case SphereCollider sphere:
                DrawSphere(sphere, wireColor, fillColor);
                break;

            case CapsuleCollider capsule:
                DrawCapsule(capsule, wireColor);
                break;

            case MeshCollider mesh when mesh.sharedMesh != null:
                Gizmos.matrix = mesh.transform.localToWorldMatrix;
                Gizmos.color = fillColor;
                Gizmos.DrawMesh(mesh.sharedMesh);
                Gizmos.color = wireColor;
                Gizmos.DrawWireMesh(mesh.sharedMesh);
                break;

            default:
                Bounds bounds = collider.bounds;
                Gizmos.color = wireColor;
                Gizmos.DrawWireCube(bounds.center, bounds.size);
                break;
        }

        Gizmos.matrix = previousMatrix;
        Gizmos.color = previousColor;
    }

    private static void DrawSphere(SphereCollider sphere, Color wireColor, Color fillColor)
    {
        Transform t = sphere.transform;
        Vector3 scale = Abs(t.lossyScale);
        float radius = sphere.radius * Mathf.Max(scale.x, Mathf.Max(scale.y, scale.z));
        Vector3 center = t.TransformPoint(sphere.center);

        Gizmos.color = fillColor;
        Gizmos.DrawSphere(center, radius);
        Gizmos.color = wireColor;
        Gizmos.DrawWireSphere(center, radius);
    }

    private static void DrawCapsule(CapsuleCollider capsule, Color wireColor)
    {
        Transform t = capsule.transform;
        Vector3 scale = Abs(t.lossyScale);

        Vector3 axis;
        float heightScale;
        float radiusScale;
        switch (capsule.direction)
        {
            case CapsuleAxisX:
                axis = t.right; heightScale = scale.x; radiusScale = Mathf.Max(scale.y, scale.z);
                break;
            case CapsuleAxisZ:
                axis = t.forward; heightScale = scale.z; radiusScale = Mathf.Max(scale.x, scale.y);
                break;
            default:
                axis = t.up; heightScale = scale.y; radiusScale = Mathf.Max(scale.x, scale.z);
                break;
        }

        float radius = capsule.radius * radiusScale;
        float halfSegment = Mathf.Max(0f, capsule.height * heightScale * 0.5f - radius);
        Vector3 center = t.TransformPoint(capsule.center);
        Vector3 top = center + axis * halfSegment;
        Vector3 bottom = center - axis * halfSegment;

        Gizmos.color = wireColor;
        Gizmos.DrawWireSphere(top, radius);
        Gizmos.DrawWireSphere(bottom, radius);

        Vector3 reference = Mathf.Abs(Vector3.Dot(axis, Vector3.up)) > NearlyParallelDot ? Vector3.right : Vector3.up;
        Vector3 side = Vector3.Cross(axis, reference).normalized;
        for (int i = 0; i < CapsuleSideLines; i++)
        {
            Vector3 offset = Quaternion.AngleAxis(i * 360f / CapsuleSideLines, axis) * side * radius;
            Gizmos.DrawLine(top + offset, bottom + offset);
        }
    }

    private static Vector3 Abs(Vector3 v) => new Vector3(Mathf.Abs(v.x), Mathf.Abs(v.y), Mathf.Abs(v.z));
}
