using System.Collections.Generic;
using UnityEngine.Rendering;
using UnityEngine;

/// <summary>
/// Temporarily hides renderers from the camera while they keep casting shadows (ShadowsOnly), so
/// a ceiling disappears from the overview without changing the room's lighting. Stores each
/// renderer's own mode and restores exactly that; nothing on the assets or materials is touched.
/// </summary>
public sealed class ShadowsOnlyRendererOverride
{
    private readonly List<Renderer> _renderers = new List<Renderer>();
    private readonly List<ShadowCastingMode> _originalModes = new List<ShadowCastingMode>();
    // Duplicate check in O(1): the outside mask can pass thousands of renderers at once.
    private readonly HashSet<Renderer> _applied = new HashSet<Renderer>();

    public bool IsApplied => _renderers.Count > 0;

    /// <summary>Hides <paramref name="renderers"/>; restores any previous application first.</summary>
    public void Apply(IReadOnlyList<Renderer> renderers)
    {
        Restore();
        if (renderers == null) return;

        for (int i = 0; i < renderers.Count; i++)
        {
            Renderer renderer = renderers[i];
            if (renderer == null || !_applied.Add(renderer)) continue;

            _renderers.Add(renderer);
            _originalModes.Add(renderer.shadowCastingMode);
            renderer.shadowCastingMode = ShadowCastingMode.ShadowsOnly;
        }
    }

    /// <summary>Puts every renderer back to its own mode. Renderers destroyed meanwhile are skipped.</summary>
    public void Restore()
    {
        for (int i = 0; i < _renderers.Count; i++)
        {
            Renderer renderer = _renderers[i];
            if (renderer != null) renderer.shadowCastingMode = _originalModes[i];
        }

        _renderers.Clear();
        _originalModes.Clear();
        _applied.Clear();
    }
}
