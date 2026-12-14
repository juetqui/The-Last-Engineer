using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using PrimeTween;

/// <summary>
/// Main menu: moves the camera between the menu pages' poses and, through a <see cref="MenuNavigator"/>,
/// lets only the page the camera looks at take input (the others stay visible but blocked). Play moves
/// the camera to the level pose and asks <see cref="LevelLoader"/> for the level; fades and loading
/// screens are the loader's job.
/// </summary>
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

    [SerializeField] private Transform _startPos = default;

    [Header("Panels")]
    [SerializeField] private MenuPanel _startPanel;
    [Tooltip("Each page with its camera pose. Only the page the camera arrives at takes input.")]
    [SerializeField] private PanelStop[] _stops = Array.Empty<PanelStop>();

    private string _targetLevel = "";
    private MenuNavigator _navigator;
    private bool _isLeaving;

    void Start()
    {
        if (_startPanel == null)
        {
            Debug.LogError($"{nameof(MainMenu)}: no start panel assigned; every page will take input at once.", this);
            MoveCamera(_startPos, null);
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
        if (_isLeaving) return;

        PanelStop stop = FindStop(panel);
        if (stop == null)
        {
            Debug.LogError($"{nameof(MainMenu)}: '{(panel != null ? panel.name : "null")}' is not in the panel stops.", this);
            return;
        }

        // Without a navigator (misconfigured menu) the camera still moves, with no page blocking.
        if (_navigator == null)
        {
            MoveCamera(stop.CameraPose, null);
            return;
        }

        // An options page saves its settings when the player leaves it.
        OptionsPanel leavingOptions = OptionsOf(_navigator.Current);
        if (_navigator.GoTo(panel, onArrived => MoveCamera(stop.CameraPose, onArrived)) && leavingOptions != null)
            leavingOptions.Commit();
    }

    /// <summary>Button target: moves the camera to the level pose and loads the target level on arrival.</summary>
    public void MoveToPosAndFade(Transform newPos)
    {
        // Leaving to a level: a second click (or any other page) must not start another move.
        if (_isLeaving || newPos == null) return;

        if (_navigator != null)
        {
            if (!_navigator.AcceptsInput) return;
            _navigator.Lock();
        }

        _isLeaving = true;
        MoveCamera(newPos, LoadTargetLevel);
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

    private static OptionsPanel OptionsOf(IMenuPanel page) =>
        page is MenuPanel panel && panel != null && panel.TryGetComponent(out OptionsPanel options) ? options : null;

    private void LoadTargetLevel()
    {
        if (string.IsNullOrEmpty(_targetLevel))
        {
            Debug.LogError($"{nameof(MainMenu)}: no target level set; call SetTargetLevel before MoveToPosAndFade.", this);
            _isLeaving = false;
            _navigator?.Unlock();
            return;
        }

        if (LevelLoader.Instance == null)
        {
            Debug.LogError($"{nameof(MainMenu)}: no {nameof(LevelLoader)} in the scene; loading '{_targetLevel}' without a loading screen.", this);
            SceneManager.LoadScene(_targetLevel);
            return;
        }

        LevelLoader.Instance.SetScene(_targetLevel);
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
}
