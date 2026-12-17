using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Hides and shows every Renderer and Light under a root without deactivating it, so its scripts
/// and Animator keep running. Show only turns back on what Hide turned off: anything already off
/// stays off. Hide and Show are idempotent. Children added after construction are not tracked.
/// </summary>
public sealed class RenderVisibilityToggle
{
    private readonly Renderer[] _renderers;
    private readonly Light[] _lights;
    private readonly List<Renderer> _hiddenRenderers = new List<Renderer>();
    private readonly List<Light> _hiddenLights = new List<Light>();

    public bool IsHidden { get; private set; }

    public RenderVisibilityToggle(GameObject root)
    {
        _renderers = root != null ? root.GetComponentsInChildren<Renderer>(true) : new Renderer[0];
        _lights = root != null ? root.GetComponentsInChildren<Light>(true) : new Light[0];
    }

    public void Hide()
    {
        if (IsHidden) return;
        IsHidden = true;

        foreach (Renderer renderer in _renderers)
        {
            if (renderer == null || !renderer.enabled) continue;
            renderer.enabled = false;
            _hiddenRenderers.Add(renderer);
        }

        foreach (Light light in _lights)
        {
            if (light == null || !light.enabled) continue;
            light.enabled = false;
            _hiddenLights.Add(light);
        }
    }

    public void Show()
    {
        if (!IsHidden) return;
        IsHidden = false;

        // Destroyed meanwhile: skip it.
        foreach (Renderer renderer in _hiddenRenderers)
            if (renderer != null) renderer.enabled = true;

        foreach (Light light in _hiddenLights)
            if (light != null) light.enabled = true;

        _hiddenRenderers.Clear();
        _hiddenLights.Clear();
    }
}
