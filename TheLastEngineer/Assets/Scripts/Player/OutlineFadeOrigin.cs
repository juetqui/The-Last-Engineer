using UnityEngine;

/// <summary>
/// Publishes the player's position as the origin of the QuickOutline distance fade
/// (<c>OutlineDistanceFade.hlsl</c>): outlines farther than <see cref="fadeStartDistance"/> on the XZ plane
/// fade out and are gone at <see cref="fadeEndDistance"/>. Globals only, so it costs nothing per outline.
/// The floor rule (hide outlines on other floors) comes from <see cref="FloorDitherManager"/>.
/// </summary>
public class OutlineFadeOrigin : MonoBehaviour
{
    private const float DefaultFadeStartDistance = 25f;
    private const float DefaultFadeEndDistance = 40f;
    // smoothstep in the shader is undefined when both edges match.
    private const float MinFadeWidth = 0.01f;
    private const float Active = 1f;

    private static readonly int OriginId = Shader.PropertyToID("_OutlineFadeOrigin");
    private static readonly int RangeId = Shader.PropertyToID("_OutlineFadeRange");

    [Tooltip("Horizontal distance (m) from the player where outlines start fading.")]
    [SerializeField, Min(0f)] private float fadeStartDistance = DefaultFadeStartDistance;
    [Tooltip("Horizontal distance (m) from the player where outlines are fully hidden.")]
    [SerializeField, Min(0f)] private float fadeEndDistance = DefaultFadeEndDistance;

    private void OnEnable() => PublishRange();

    // LateUpdate: after the player moved this frame, before rendering.
    private void LateUpdate()
    {
        var position = transform.position;
        Shader.SetGlobalVector(OriginId, new Vector4(position.x, position.y, position.z, Active));
    }

    private void OnDisable()
    {
        // w = 0 turns the fade off, so outlines look as before without a player.
        Shader.SetGlobalVector(OriginId, Vector4.zero);
    }

    private void OnValidate()
    {
        if (fadeEndDistance < fadeStartDistance + MinFadeWidth)
            fadeEndDistance = fadeStartDistance + MinFadeWidth;

        if (isActiveAndEnabled) PublishRange();
    }

    private void PublishRange() =>
        Shader.SetGlobalVector(RangeId, new Vector4(fadeStartDistance, fadeEndDistance, 0f, 0f));
}
