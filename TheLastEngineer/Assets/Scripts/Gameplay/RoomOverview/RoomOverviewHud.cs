using PrimeTween;
using UnityEngine;

/// <summary>
/// Fades a small HUD group in while the Room Overview Mode is entering or active ("press X to go
/// back") and out when it exits. Put an InputPromptIcon set to RoomOverview inside the group so
/// the button glyph follows the active device.
/// </summary>
[RequireComponent(typeof(CanvasGroup))]
public class RoomOverviewHud : MonoBehaviour
{
    private const float DefaultFadeDuration = 0.25f;

    [SerializeField] private RoomOverviewController _controller;
    [SerializeField, Min(0f)] private float _fadeDuration = DefaultFadeDuration;
    [SerializeField] private Ease _fadeEase = Ease.OutQuad;

    private CanvasGroup _group;

    private void Awake()
    {
        _group = GetComponent<CanvasGroup>();
        _group.alpha = 0f;
        _group.interactable = false;
        _group.blocksRaycasts = false;
    }

    private void OnEnable()
    {
        if (_controller == null)
        {
            Debug.LogWarning($"[{nameof(RoomOverviewHud)}] '{name}': assign the {nameof(RoomOverviewController)}.", this);
            return;
        }

        _controller.StateChanged += OnStateChanged;
        _group.alpha = IsShown(_controller.State) ? 1f : 0f;
    }

    private void OnDisable()
    {
        if (_controller != null) _controller.StateChanged -= OnStateChanged;
        Tween.StopAll(onTarget: _group);
    }

    private void OnStateChanged(RoomOverviewState state)
    {
        Tween.StopAll(onTarget: _group);

        float target = IsShown(state) ? 1f : 0f;
        if (_fadeDuration <= 0f) _group.alpha = target;
        else Tween.Alpha(_group, target, _fadeDuration, _fadeEase);
    }

    private static bool IsShown(RoomOverviewState state) =>
        state == RoomOverviewState.EnteringOverview || state == RoomOverviewState.Overview;
}
