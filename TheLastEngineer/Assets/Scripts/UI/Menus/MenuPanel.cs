using System;
using PrimeTween;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// A menu page driven by a <see cref="MenuNavigator"/>. It blocks input through its CanvasGroup and never
/// touches the interactable value of its controls, so a control that is disabled by design stays disabled.
/// </summary>
[RequireComponent(typeof(CanvasGroup))]
public class MenuPanel : MonoBehaviour, IMenuPanel
{
    private const float ShownAlpha = 1f;

    [Tooltip("Selected when the panel opens; after a round trip the last selected control is restored.")]
    [SerializeField] private Selectable _firstSelected;

    [Header("Fade")]
    [Tooltip("Alpha while hidden. 1 keeps it visible and only blocks it (world-space main menu pages).")]
    [SerializeField, Range(0f, 1f)] private float _hiddenAlpha = 0f;
    [SerializeField, Min(0f)] private float _fadeDuration = 0.2f;
    [SerializeField] private Ease _fadeEase = Ease.OutSine;
    [Tooltip("On for menus that work while Time.timeScale is 0 (pause).")]
    [SerializeField] private bool _useUnscaledTime = true;

    private CanvasGroup _group;
    private GameObject _lastSelected;

    // Lazy: the navigator can reach a panel before the panel's own Awake.
    private CanvasGroup Group => _group != null ? _group : _group = GetComponent<CanvasGroup>();

    private void Awake()
    {
        // Every panel starts closed; the navigator opens the right one.
        SnapHidden();
    }

    private void OnDestroy()
    {
        StopFade();
    }

    public void Block()
    {
        Group.interactable = false;
        Group.blocksRaycasts = false;
        ReleaseSelection();
    }

    public void Unblock()
    {
        Group.interactable = true;
        Group.blocksRaycasts = true;
        Select(PickSelection());
    }

    public void Show(Action onShown) => Fade(ShownAlpha, onShown);

    public void Hide(Action onHidden) => Fade(_hiddenAlpha, onHidden);

    public void SnapShown() => Snap(ShownAlpha);

    public void SnapHidden() => Snap(_hiddenAlpha);

    private void Snap(float alpha)
    {
        StopFade();
        Group.alpha = alpha;
        Group.interactable = false;
        Group.blocksRaycasts = false;
        // A panel that is reset opens on its first control again.
        _lastSelected = null;
    }

    private void Fade(float alpha, Action onDone)
    {
        StopFade();

        if (_fadeDuration <= 0f || Mathf.Approximately(Group.alpha, alpha))
        {
            Group.alpha = alpha;
            onDone?.Invoke();
            return;
        }

        var tween = Tween.Alpha(Group, alpha, _fadeDuration, _fadeEase, useUnscaledTime: _useUnscaledTime);
        if (onDone != null) tween.OnComplete(onDone, warnIfTargetDestroyed: false);
    }

    private void StopFade()
    {
        // StopAll with a null target stops every tween in the game.
        if (Group != null) Tween.StopAll(onTarget: Group);
    }

    private void ReleaseSelection()
    {
        var eventSystem = EventSystem.current;
        if (eventSystem == null) return;

        var selected = eventSystem.currentSelectedGameObject;
        if (selected == null || !selected.transform.IsChildOf(transform)) return;

        _lastSelected = selected;
        eventSystem.SetSelectedGameObject(null);
    }

    private GameObject PickSelection()
    {
        if (_lastSelected != null && _lastSelected.activeInHierarchy &&
            _lastSelected.TryGetComponent(out Selectable last) && last.IsInteractable())
            return _lastSelected;

        return _firstSelected != null ? _firstSelected.gameObject : null;
    }

    private static void Select(GameObject target)
    {
        var eventSystem = EventSystem.current;
        if (eventSystem == null || target == null) return;

        eventSystem.firstSelectedGameObject = target;
        eventSystem.SetSelectedGameObject(target);
    }
}
