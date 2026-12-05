using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Hides what lies outside the overviewed room, in two layers:
/// A. Shaders with the floor dither node discard pixels outside the room box, faded with the
///    transition (globals _OverviewBoxWorldToLocal and _OverviewClip, read in FloorDither.hlsl).
/// B. Any renderer whose bounds are entirely outside the box (URP Lit, particles, VFX...) goes
///    ShadowsOnly once the transition passes a threshold, and comes back below it.
/// Both keep shadows, so the room's lighting doesn't change. Nothing is modified permanently:
/// <see cref="End"/> clears the globals and restores every renderer.
/// </summary>
public sealed class RoomOverviewOutsideMask
{
    private static readonly int BoxWorldToLocalId = Shader.PropertyToID("_OverviewBoxWorldToLocal");
    private static readonly int ClipId = Shader.PropertyToID("_OverviewClip");

    private readonly ShadowsOnlyRendererOverride _hiddenObjects = new ShadowsOnlyRendererOverride();
    private readonly List<Renderer> _outside = new List<Renderer>();

    private Bounds _visibleBounds;
    private bool _active;
    private float _lastClip = -1f;

    public bool IsActive => _active;

    /// <summary>Starts masking around the given box, with nothing hidden yet.</summary>
    public void Begin(Matrix4x4 visibleWorldToUnitBox, Bounds visibleBounds)
    {
        End();

        _active = true;
        _visibleBounds = visibleBounds;
        Shader.SetGlobalMatrix(BoxWorldToLocalId, visibleWorldToUnitBox);
        SetClip(0f);
    }

    /// <summary>
    /// <paramref name="amount"/>: 0 = outside fully visible, 1 = fully hidden (shaders dither in
    /// between). Whole objects are hidden at or above <paramref name="hideObjectsAt"/>.
    /// </summary>
    public void SetAmount(float amount, float hideObjectsAt)
    {
        if (!_active) return;

        SetClip(Mathf.Clamp01(amount));

        bool hideObjects = amount >= hideObjectsAt;
        if (hideObjects == _hiddenObjects.IsApplied) return;

        if (hideObjects) HideObjectsOutside();
        else _hiddenObjects.Restore();
    }

    /// <summary>Everything visible again. Safe to call any time.</summary>
    public void End()
    {
        _hiddenObjects.Restore();
        if (_active || _lastClip != 0f) SetClip(0f);
        _active = false;
    }

    // Once per transition, not per frame: one scene query to find what to hide.
    private void HideObjectsOutside()
    {
        _outside.Clear();

        Renderer[] renderers = Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None);
        for (int i = 0; i < renderers.Length; i++)
        {
            Renderer renderer = renderers[i];
            if (renderer != null && !renderer.bounds.Intersects(_visibleBounds))
                _outside.Add(renderer);
        }

        _hiddenObjects.Apply(_outside);
        _outside.Clear();
    }

    private void SetClip(float clip)
    {
        // The global outlives Play Mode in the Editor; only write on change.
        if (Mathf.Approximately(clip, _lastClip)) return;

        _lastClip = clip;
        Shader.SetGlobalFloat(ClipId, clip);
    }
}
