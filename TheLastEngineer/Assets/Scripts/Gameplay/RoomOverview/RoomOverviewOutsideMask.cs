using System.Collections.Generic;
using UnityEngine;
using UnityEngine.VFX;

/// <summary>
/// Hides what lies outside the overviewed room (the union of its boxes), in two layers:
/// A. Shaders with the floor dither node discard pixels outside every room box, faded with the
///    transition (globals _OverviewBoxesWorldToLocal and _OverviewClip, read in FloorDither.hlsl).
/// B. Any renderer whose bounds touch none of the boxes (URP Lit, particles, VFX...) goes
///    ShadowsOnly once the overview is fully in, and comes back as soon as the exit starts; the
///    fullscreen blackout pass fades them meanwhile, so neither switch is visible. World-space
///    canvases follow the same rule but are disabled: they are not Renderers, and they write no
///    depth, so the blackout pass judges their pixels by what is behind them.
///    Particle and VFX effects write no depth either, and their bounds cover the whole fall or
///    drift: one emitted on the floor above reaches into the room's box. They are judged by where
///    their emitter is, and not drawn at all while hidden.
/// Both keep shadows, so the room's lighting doesn't change. Nothing is modified permanently:
/// <see cref="End"/> clears the globals and restores every renderer and canvas.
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
    private readonly List<Renderer> _hiddenEffects = new List<Renderer>();
    private readonly List<Canvas> _hiddenCanvases = new List<Canvas>();
    private readonly Vector3[] _canvasCorners = new Vector3[4];
    private readonly List<Bounds> _visibleBounds = new List<Bounds>(RoomOverviewFramingRules.MaxRoomBoxes);
    // Always this length: Unity fixes a global array's size the first time it is set.
    private readonly Matrix4x4[] _boxMatrices = new Matrix4x4[RoomOverviewFramingRules.MaxRoomBoxes];

    private bool _active;
    private bool _objectsHidden;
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

        if (hideObjects == _objectsHidden) return;

        if (hideObjects) HideObjectsOutside();
        else RestoreObjects();
    }

    /// <summary>Everything visible again. Safe to call any time.</summary>
    public void End()
    {
        RestoreObjects();
        if (_active || _lastClip != 0f) SetClip(0f);
        _active = false;
    }

    // Once per transition, not per frame: one scene query per type to find what to hide.
    private void HideObjectsOutside()
    {
        _objectsHidden = true;
        _outside.Clear();

        Renderer[] renderers = Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None);
        for (int i = 0; i < renderers.Length; i++)
        {
            Renderer renderer = renderers[i];
            if (renderer == null) continue;

            if (IsEffect(renderer))
            {
                if (!IsInVisibleArea(renderer.transform.position)) HideEffect(renderer);
            }
            else if (!TouchesVisibleArea(renderer.bounds))
            {
                _outside.Add(renderer);
            }
        }

        _hiddenObjects.Apply(_outside);
        _outside.Clear();

        HideCanvasesOutside();
    }

    private static bool IsEffect(Renderer renderer) => renderer is ParticleSystemRenderer or VFXRenderer;

    // Only those drawn now, so restoring never shows one that something else had hidden.
    private void HideEffect(Renderer renderer)
    {
        if (renderer.forceRenderingOff) return;

        renderer.forceRenderingOff = true;
        _hiddenEffects.Add(renderer);
    }

    // Only world-space canvases that are enabled now, so restoring never turns on one that was off.
    // Collected first and disabled after: a nested canvas takes its render mode from its root.
    private void HideCanvasesOutside()
    {
        Canvas[] canvases = Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None);
        for (int i = 0; i < canvases.Length; i++)
        {
            Canvas canvas = canvases[i];
            if (canvas.enabled && canvas.renderMode == RenderMode.WorldSpace && !TouchesVisibleArea(WorldBounds(canvas)))
                _hiddenCanvases.Add(canvas);
        }

        for (int i = 0; i < _hiddenCanvases.Count; i++)
            _hiddenCanvases[i].enabled = false;
    }

    private void RestoreObjects()
    {
        _objectsHidden = false;
        _hiddenObjects.Restore();

        for (int i = 0; i < _hiddenEffects.Count; i++)
        {
            if (_hiddenEffects[i] != null) _hiddenEffects[i].forceRenderingOff = false;
        }
        _hiddenEffects.Clear();

        for (int i = 0; i < _hiddenCanvases.Count; i++)
        {
            if (_hiddenCanvases[i] != null) _hiddenCanvases[i].enabled = true;
        }
        _hiddenCanvases.Clear();
    }

    private Bounds WorldBounds(Canvas canvas)
    {
        ((RectTransform)canvas.transform).GetWorldCorners(_canvasCorners);

        Bounds bounds = new Bounds(_canvasCorners[0], Vector3.zero);
        for (int i = 1; i < _canvasCorners.Length; i++)
            bounds.Encapsulate(_canvasCorners[i]);
        return bounds;
    }

    private bool TouchesVisibleArea(Bounds bounds)
    {
        for (int i = 0; i < _visibleBounds.Count; i++)
        {
            if (bounds.Intersects(_visibleBounds[i])) return true;
        }
        return false;
    }

    private bool IsInVisibleArea(Vector3 point)
    {
        for (int i = 0; i < _visibleBounds.Count; i++)
        {
            if (_visibleBounds[i].Contains(point)) return true;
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
