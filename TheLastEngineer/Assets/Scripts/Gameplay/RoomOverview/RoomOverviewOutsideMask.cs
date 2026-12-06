using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Hides what lies outside the overviewed room, in two layers:
/// A. Shaders with the floor dither node discard pixels outside the room box, faded with the
///    transition (globals _OverviewBoxWorldToLocal and _OverviewClip, read in FloorDither.hlsl).
/// B. Any renderer whose bounds are entirely outside the box (URP Lit, particles, VFX...) goes
///    ShadowsOnly once the overview is fully in, and comes back as soon as the exit starts; the
///    fullscreen blackout pass fades them meanwhile, so neither switch is visible.
/// Both keep shadows, so the room's lighting doesn't change. Nothing is modified permanently:
/// <see cref="End"/> clears the globals and restores every renderer.
/// </summary>
public sealed class RoomOverviewOutsideMask
{
    private static readonly int BoxWorldToLocalId = Shader.PropertyToID("_OverviewBoxWorldToLocal");
    private static readonly int ClipId = Shader.PropertyToID("_OverviewClip");
    private static readonly int OutsideColorId = Shader.PropertyToID("_OverviewOutsideColor");

    private readonly ShadowsOnlyRendererOverride _hiddenObjects = new ShadowsOnlyRendererOverride();
    private readonly List<Renderer> _outside = new List<Renderer>();

    private Bounds _visibleBounds;
    private bool _active;
    private float _lastClip = -1f;

    public bool IsActive => _active;

    /// <summary>
    /// Starts masking around the given box, with nothing hidden yet. <paramref name="outsideColor"/>
    /// is what the fullscreen blackout pass (if the renderer has it) fades the outside to.
    /// </summary>
    public void Begin(Matrix4x4 visibleWorldToUnitBox, Bounds visibleBounds, Color outsideColor)
    {
        End();

        _active = true;
        _visibleBounds = visibleBounds;
        Shader.SetGlobalMatrix(BoxWorldToLocalId, visibleWorldToUnitBox);
        Shader.SetGlobalColor(OutsideColorId, outsideColor);
        SetClip(0f);
    }

    /// <summary>
    /// <paramref name="amount"/>: 0 = outside fully visible, 1 = fully hidden; the dither node and
    /// the blackout pass fade progressively with it. <paramref name="hideObjects"/>: hide the whole
    /// objects outside now. Pass it only once the fade is complete: by then the blackout pass has
    /// already turned them to the outside color, so hiding them doesn't show.
    /// </summary>
    public void SetAmount(float amount, bool hideObjects)
    {
        if (!_active) return;

        SetClip(Mathf.Clamp01(amount));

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
