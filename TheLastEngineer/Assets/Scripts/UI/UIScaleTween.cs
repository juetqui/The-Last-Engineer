using System;
using PrimeTween;
using UnityEngine;

/// <summary>
/// Transicion de escala para mostrar y ocultar elementos de HUD sin que aparezcan ni desaparezcan
/// de golpe. Es una clase plana para que la compartan UpdatePosToTarget (un solo visual) y
/// UIActionController (el panel de glitch y sus dos hijos) con la misma curva.
/// </summary>
public class UIScaleTween
{
    private readonly float _minScale;
    private readonly float _maxScale;
    private readonly float _duration;
    private readonly Ease _ease;
    private readonly bool _useUnscaledTime;

    public float MinScale => _minScale;

    /// <param name="useUnscaledTime">true para UI que anima con el juego pausado (Time.timeScale = 0).</param>
    public UIScaleTween(float minScale, float maxScale, float duration, Ease ease, bool useUnscaledTime = false)
    {
        _minScale = minScale;
        _maxScale = maxScale;
        _duration = duration;
        _ease = ease;
        _useUnscaledTime = useUnscaledTime;
    }

    /// <summary>onShown corre recien cuando termino de agrandarse, con la misma regla que Hide.</summary>
    public void Show(RectTransform rect, Action onShown = null)
    {
        if (rect == null) return;

        Stop(rect);

        // PrimeTween no corta los tweens cuando el target se desactiva, asi que forzamos el
        // punto de partida para que un show pegado a un hide no arranque de una escala media.
        rect.localScale = Vector3.one * _minScale;

        var tween = Tween.Scale(rect, _maxScale, _duration, _ease, useUnscaledTime: _useUnscaledTime);

        if (onShown != null) tween.OnComplete(onShown, warnIfTargetDestroyed: false);
    }

    /// <summary>
    /// onHidden corre recien cuando termino de achicarse. Si un Show interrumpe la transicion no
    /// corre: StopAll no completa los tweens.
    /// </summary>
    public void Hide(RectTransform rect, Action onHidden = null)
    {
        if (rect == null) return;

        Stop(rect);

        var tween = Tween.Scale(rect, _minScale, _duration, _ease, useUnscaledTime: _useUnscaledTime);

        if (onHidden != null) tween.OnComplete(onHidden, warnIfTargetDestroyed: false);
    }

    /// <summary>Deja el rect oculto sin transicion, para el estado inicial.</summary>
    public void SnapHidden(RectTransform rect)
    {
        if (rect == null) return;

        Stop(rect);
        rect.localScale = Vector3.one * _minScale;
    }

    public void Stop(RectTransform rect)
    {
        // Ojo: StopAll con un target null frena TODOS los tweens del juego, de ahi el guard.
        if (rect != null) Tween.StopAll(onTarget: rect);
    }
}
