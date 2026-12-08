using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Hides what lies outside the overviewed room (the union of its boxes), in two layers:
/// A. Shaders with the floor dither node discard pixels outside every room box, faded with the
///    transition (globals _OverviewBoxesWorldToLocal and _OverviewClip, read in FloorDither.hlsl).
/// B. Any renderer whose bounds touch none of the boxes (URP Lit, particles, VFX...) goes
///    ShadowsOnly once the overview is fully in, and comes back as soon as the exit starts; the
///    fullscreen blackout pass fades them meanwhile, so neither switch is visible.
/// Both keep shadows, so the room's lighting doesn't change. Nothing is modified permanently:
/// <see cref="End"/> clears the globals and restores every renderer.
/// </summary>
public sealed class RoomOverviewOutsideMask
{
    private static readonly int BoxesWorldToLocalId = Shader.PropertyToID("_OverviewBoxesWorldToLocal");
    private static readonly int ClipId = Shader.PropertyToID("_OverviewClip");
    private static readonly int OutsideColorId = Shader.PropertyToID("_OverviewOutsideColor");

    // An unused slot maps every point to (2, 2, 2): outside the unit box, and above its mid-height
    // plane, so the shaders need no box count and every slot can be tested unconditionally.
    private static readonly Matrix4x4 UnusedSlot = new Matrix4x4(
        Vector4.zero, Vector4.zero, Vector4.zero, new Vector4(2f, 2f, 2f, 1f));

    private readonly ShadowsOnlyRendererOverride _hiddenObjects = new ShadowsOnlyRendererOverride();
    private readonly List<Renderer> _outside = new List<Renderer>();
    private readonly List<Bounds> _visibleBounds = new List<Bounds>(RoomOverviewFramingRules.MaxRoomBoxes);
    // Always this length: Unity fixes a global array's size the first time it is set.
    private readonly Matrix4x4[] _boxMatrices = new Matrix4x4[RoomOverviewFramingRules.MaxRoomBoxes];

    private bool _active;
    private float _lastClip = -1f;

    public bool IsActive => _active;

    /// <summary>
    /// Starts masking around the given boxes (world → unit box matrices and their world bounds, in
    /// matching order; past <see cref="RoomOverviewFramingRules.MaxRoomBoxes"/> they are ignored),
    /// with nothing hidden yet. <paramref name="outsideColor"/> is what the fullscreen blackout pass
    /// (if the renderer has it) fades the outside to.
    /// </summary>
    public void Begin(IReadOnlyList<Matrix4x4> visibleWorldToUnitBoxes, IReadOnlyList<Bounds> visibleBounds, Color outsideColor)
    {
        End();

        _active = true;
        _visibleBounds.Clear();
        for (int i = 0; i < _boxMatrices.Length; i++)
        {
            bool used = i < visibleWorldToUnitBoxes.Count && i < visibleBounds.Count;
            _boxMatrices[i] = used ? visibleWorldToUnitBoxes[i] : UnusedSlot;
            if (used) _visibleBounds.Add(visibleBounds[i]);
        }

        Shader.SetGlobalMatrixArray(BoxesWorldToLocalId, _boxMatrices);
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
            if (renderer != null && !TouchesVisibleArea(renderer.bounds))
                _outside.Add(renderer);
        }

        _hiddenObjects.Apply(_outside);
        _outside.Clear();
    }

    private bool TouchesVisibleArea(Bounds bounds)
    {
        for (int i = 0; i < _visibleBounds.Count; i++)
        {
            if (bounds.Intersects(_visibleBounds[i])) return true;
        }
        return false;
    }

    private void SetClip(float clip)
    {
        // The global outlives Play Mode in the Editor; only write on change.
        if (Mathf.Approximately(clip, _lastClip)) return;

        _lastClip = clip;
        Shader.SetGlobalFloat(ClipId, clip);
    }
}
