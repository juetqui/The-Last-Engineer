using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using PrimeTween;

public class MainMenu : MonoBehaviour
{
    /// <summary>A main menu page and where the camera stands to look at it.</summary>
    [Serializable]
    private class PanelStop
    {
        [SerializeField] private MenuPanel _panel;
        [SerializeField] private Transform _cameraPose;

        public MenuPanel Panel => _panel;
        public Transform CameraPose => _cameraPose;
    }

    [Header("Tween Transition")]
    [SerializeField] private Ease _tweentype = Ease.InOutSine;
    [SerializeField] private float _duration = 1f;

    [Header("Fade Transition")]
    [SerializeField] private Image _blackScreen;
    [SerializeField] private float fadeOutDuration = 2f;

    [SerializeField] private Transform _startPos = default;

    [Header("Panels")]
    [SerializeField] private MenuPanel _startPanel;
    [Tooltip("Each page with its camera pose. Pages are blocked while the camera moves.")]
    [SerializeField] private PanelStop[] _stops = Array.Empty<PanelStop>();

    private string _targetLevel = "";
    private MenuNavigator _navigator;

    void Start()
    {
        StartCoroutine(FadeTo(0f));

        if (_startPanel == null)
        {
            Debug.LogError($"{nameof(MainMenu)}: no start panel assigned; the menu pages won't take input.", this);
            MoveToPos(_startPos);
            return;
        }

        ShareEventCamera();

        // The first page takes input once the camera has reached it.
        _navigator = new MenuNavigator(_startPanel);
        _navigator.Reset(_startPanel);
        MoveCamera(_startPos, _navigator.Unlock);
    }

    /// <summary>Button target: blocks the current page, moves the camera and opens the given page when it arrives.</summary>
    public void GoToPanel(MenuPanel panel)
    {
        if (_navigator == null) return;

        PanelStop stop = FindStop(panel);
        if (stop == null)
        {
            Debug.LogError($"{nameof(MainMenu)}: '{(panel != null ? panel.name : "null")}' is not in the panel stops.", this);
            return;
        }

        _navigator.GoTo(panel, onArrived => MoveCamera(stop.CameraPose, onArrived));
    }

    public void MoveToPos(Transform newPos)
    {
        MoveCamera(newPos, null);
    }

    public void MoveToPosAndFade(Transform newPos)
    {
        // Leaving to a level: a second click (or any other page) must not start another move.
        if (_navigator != null)
        {
            if (!_navigator.AcceptsInput) return;
            _navigator.Lock();
        }

        Tween.StopAll(onTarget: transform);
        Tween.Rotation(transform, newPos.rotation, _duration, _tweentype);

        Tween.Position(transform, newPos.position, _duration, _tweentype)
            .OnComplete(() => StartCoroutine(FadeTo(1f, true)));
    }
    
    public void SetTargetLevel(string targetLevel)
    {
        _targetLevel = targetLevel;
    }

    public void Quit()
    {
        Application.Quit();
    }

    private void OnDestroy()
    {
        Tween.StopAll(onTarget: transform);
    }

    private void MoveCamera(Transform pose, Action onArrived)
    {
        if (pose == null)
        {
            onArrived?.Invoke();
            return;
        }

        Tween.StopAll(onTarget: transform);
        Tween.Rotation(transform, pose.rotation, _duration, _tweentype);
        var move = Tween.Position(transform, pose.position, _duration, _tweentype);

        if (onArrived != null) move.OnComplete(onArrived, warnIfTargetDestroyed: false);
    }

    // A page that comes from a prefab can't reference the scene camera, and the menu camera isn't tagged
    // MainCamera, so a world-space page without an event camera gets no raycasts. It takes the start page's.
    private void ShareEventCamera()
    {
        var startCanvas = _startPanel.GetComponentInParent<Canvas>();
        Camera eventCamera = startCanvas != null ? startCanvas.worldCamera : null;
        if (eventCamera == null)
        {
            Debug.LogWarning($"{nameof(MainMenu)}: the start page has no event camera to share; world-space pages may not take clicks.", this);
            return;
        }

        foreach (var stop in _stops)
        {
            if (stop == null || stop.Panel == null) continue;

            var canvas = stop.Panel.GetComponentInParent<Canvas>();
            if (canvas != null && canvas.renderMode == RenderMode.WorldSpace && canvas.worldCamera == null)
                canvas.worldCamera = eventCamera;
        }
    }

    private PanelStop FindStop(MenuPanel panel)
    {
        if (panel == null) return null;

        foreach (var stop in _stops)
        {
            if (stop != null && stop.Panel == panel) return stop;
        }

        return null;
    }

    private IEnumerator FadeTo(float targetValue, bool loadLevel = false)
    {
        _blackScreen.gameObject.SetActive(true);

        float startAlpha = _blackScreen.color.a;
        float timer = 0f;

        while (timer < fadeOutDuration)
        {
            timer += Time.deltaTime;
            float t = timer / fadeOutDuration;
            float newAlpha = Mathf.Lerp(startAlpha, targetValue, t);

            _blackScreen.color = new Color(0, 0, 0, newAlpha);
            yield return null;
        }

        _blackScreen.color = new Color(0, 0, 0, targetValue);

        if (loadLevel && Mathf.Approximately(targetValue, 1f))
            SceneManager.LoadScene(_targetLevel);
        else
            _blackScreen.gameObject.SetActive(false);

    }
}
