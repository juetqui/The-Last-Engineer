using System.Collections.Generic;
using PrimeTween;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// A slider inside an options row (label, slider, value). Unity tints only the target graphic (the handle);
/// this one gives the same state tint to the fill and the row's texts, and grows the handle while selected.
/// </summary>
public class OptionsSlider : Slider
{
    private const float SelectedHandleScale = 1.2f;
    private const float HandleScaleSeconds = 0.12f;
    private const Ease HandleScaleEase = Ease.OutSine;

    private List<Graphic> _tinted;

    /// <summary>The object that places this slider among the panel's controls.</summary>
    public Transform Row => transform.parent != null ? transform.parent : transform;

    public override void OnSelect(BaseEventData eventData)
    {
        base.OnSelect(eventData);
        ScaleHandle(SelectedHandleScale);
    }

    public override void OnDeselect(BaseEventData eventData)
    {
        base.OnDeselect(eventData);
        ScaleHandle(1f);
    }

    protected override void OnDisable()
    {
        base.OnDisable();

        // Selectables also run in edit mode, where this would modify the prefab or scene.
        if (!Application.isPlaying || handleRect == null) return;

        Tween.StopAll(onTarget: handleRect);
        handleRect.localScale = Vector3.one;
    }

    protected override void DoStateTransition(SelectionState state, bool instant)
    {
        base.DoStateTransition(state, instant);

        if (!gameObject.activeInHierarchy || transition != Transition.ColorTint) return;

        Color tint = TintOf(state) * colors.colorMultiplier;
        float duration = instant ? 0f : colors.fadeDuration;

        _tinted ??= FindTinted();
        foreach (var graphic in _tinted)
        {
            if (graphic != null) graphic.CrossFadeColor(tint, duration, ignoreTimeScale: true, useAlpha: true);
        }
    }

    private Color TintOf(SelectionState state) => state switch
    {
        SelectionState.Highlighted => colors.highlightedColor,
        SelectionState.Pressed => colors.pressedColor,
        SelectionState.Selected => colors.selectedColor,
        SelectionState.Disabled => colors.disabledColor,
        _ => colors.normalColor
    };

    private List<Graphic> FindTinted()
    {
        var tinted = new List<Graphic>(Row.GetComponentsInChildren<TMP_Text>(true));
        if (fillRect != null && fillRect.TryGetComponent(out Graphic fill)) tinted.Add(fill);

        return tinted;
    }

    private void ScaleHandle(float scale)
    {
        if (handleRect == null || !isActiveAndEnabled) return;

        // Unscaled: the pause menu works while Time.timeScale is 0.
        Tween.StopAll(onTarget: handleRect);
        Tween.Scale(handleRect, scale, HandleScaleSeconds, HandleScaleEase, useUnscaledTime: true);
    }
}
