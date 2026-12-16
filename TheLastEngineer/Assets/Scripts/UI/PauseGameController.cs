using System;
using PrimeTween;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseGameController : MonoBehaviour
{
    private const float HiddenScale = 0f;
    private const float ShownScale = 1f;

    [Header("Panels")]
    [Tooltip("Resume / Options / Restart / Menu / Exit.")]
    [SerializeField] private MenuPanel _pausePanel;
    [SerializeField] private OptionsPanel _optionsPanel;

    [Header("Transition")]
    [Tooltip("Panel that scales in/out. Not the root: the root is a Canvas and Unity drives its scale.")]
    [SerializeField] private RectTransform _menuPanel;
    [SerializeField] private Ease _transitionEase = Ease.OutBack;
    [SerializeField, Min(0f)] private float _transitionDuration = 0.25f;

    private Canvas _canvas = default;
    private UIScaleTween _scaleTween = default;
    private MenuNavigator _navigator = default;
    private Action _onShown = default;
    private Action _onHidden = default;

    private bool _isPaused = false;
    // Pause input and the Resume button are ignored while the menu is scaling in or out.
    private bool _isTransitioning = false;

    /// <summary>Raised with true when the game pauses and false when it resumes (or leaves to another scene).</summary>
    public event Action<bool> PauseChanged;

    private bool IsInOptions => _navigator.Current == (IMenuPanel)_optionsPanel.Panel;

    private void Awake()
    {
        if (_pausePanel == null || _optionsPanel == null)
        {
            Debug.LogError($"{nameof(PauseGameController)}: assign the pause and options panels; the pause menu is disabled.", this);
            enabled = false;
            return;
        }

        // Unscaled time: the menu animates while Time.timeScale is 0.
        _scaleTween = new UIScaleTween(HiddenScale, ShownScale, _transitionDuration, _transitionEase, useUnscaledTime: true);
        _navigator = new MenuNavigator(_pausePanel);
        _onShown = HandleShown;
        _onHidden = HandleHidden;

        if (_menuPanel == null)
            Debug.LogError($"{nameof(PauseGameController)}: no menu panel assigned, the pause menu will open and close without a transition.", this);
    }

    private void Start()
    {
        _canvas = GetComponent<Canvas>();
        _canvas.enabled = false;
        _scaleTween.SnapHidden(_menuPanel);
        _navigator.Reset(_pausePanel);

        EventSystem.current.firstSelectedGameObject = null;

        _optionsPanel.BackRequested += OnOptionsBack;

        // Player/Pause (or UI/Pause while a dialogue holds the player) opens the menu; once paused only the PauseUI map is enabled, so PauseUI/Pause closes it.
        InputManager.Instance.pauseInput.started += OnPauseInput;
        InputManager.Instance.pauseUIInput.started += OnPauseInput;
        InputManager.Instance.pauseFromUIMapInput.started += OnPauseInput;
    }

    private void OnDestroy()
    {
        _scaleTween?.Stop(_menuPanel);

        if (_optionsPanel != null) _optionsPanel.BackRequested -= OnOptionsBack;

        if (InputManager.Instance == null) return;

        InputManager.Instance.pauseInput.started -= OnPauseInput;
        InputManager.Instance.pauseUIInput.started -= OnPauseInput;
        InputManager.Instance.pauseFromUIMapInput.started -= OnPauseInput;
    }

    private void OnPauseInput(InputAction.CallbackContext context)
    {
        // Every input waits for the running transition, scale or panel fade.
        if (_isTransitioning || _navigator.IsTransitioning) return;

        if (!_isPaused && IsInspectionCancel(context)) return;

        if (!_isPaused) PauseGame();
        else if (IsInOptions) ShowPausePanel();
        else
        {
            // Only here, not in ResumeGame: the Resume button already plays its own click on the same AudioSource.
            if (UIButtonsManager.Instance != null) UIButtonsManager.Instance.PlaySoundCloseMenu();
            ResumeGame();
        }
    }

    // Esc is both cancel and pause in the UI map, in no guaranteed order: the press that closes an inspection must not pause too.
    private static bool IsInspectionCancel(InputAction.CallbackContext context)
    {
        GamepadCursor cursor = GamepadCursor.Instance;
        return context.control.device is Keyboard && cursor != null && (cursor.IsInspecting || cursor.EndedInspectionThisFrame);
    }

    private static void SetInspectionCursorSuspended(bool suspended)
    {
        if (GamepadCursor.Instance != null) GamepadCursor.Instance.SetSuspended(suspended);
    }

    private void PauseGame()
    {
        if (_isPaused || _isTransitioning) return;

        _isPaused = true;
        _isTransitioning = true;
        ApplyPausedState();

        if (_menuPanel == null) HandleShown();
        else _scaleTween.Show(_menuPanel, _onShown);
    }

    /// <summary>Closes the menu with the transition; the game resumes once it has shrunk. Also the Resume button's target.</summary>
    public void ResumeGame()
    {
        if (!_isPaused || _isTransitioning || _navigator.IsTransitioning) return;

        _isTransitioning = true;
        if (IsInOptions) _optionsPanel.Commit();

        // Input off right away so nothing can be pressed while the menu shrinks.
        _navigator.Lock();

        if (_menuPanel == null) HandleHidden();
        else _scaleTween.Hide(_menuPanel, _onHidden);
    }

    /// <summary>The Options button's target: fades the pause panel out and the options panel in.</summary>
    public void ShowOptions()
    {
        if (!_isPaused || _isTransitioning) return;

        _navigator.GoTo(_optionsPanel.Panel);
    }

    private void OnOptionsBack()
    {
        if (UIButtonsManager.Instance != null) UIButtonsManager.Instance.PlaySoundClick();

        ShowPausePanel();
    }

    private void ShowPausePanel()
    {
        if (!_isPaused || _isTransitioning) return;

        if (_navigator.GoTo(_pausePanel)) _optionsPanel.Commit();
    }

    private void HandleShown()
    {
        _isTransitioning = false;
        _navigator.Unlock();
    }

    private void HandleHidden()
    {
        _isTransitioning = false;
        _isPaused = false;
        ApplyResumedState();
    }

    public void RestartLevel()
    {
        string currentScene = SceneManager.GetActiveScene().name;
        GoToScene(currentScene);
    }

    /// <summary>Leaves without the transition: the scene is about to change.</summary>
    public void GoToScene(string scene)
    {
        _scaleTween.Stop(_menuPanel);
        if (IsInOptions) _optionsPanel.Commit();

        _isTransitioning = false;
        _isPaused = false;
        ApplyResumedState();
        LevelLoader.Instance.SetScene(scene);
    }

    public void GoToDesktop()
    {
        if (IsInOptions) _optionsPanel.Commit();

        Application.Quit();
    }

    private void ApplyPausedState()
    {
        Time.timeScale = 0.0f;
        _canvas.enabled = true;
        PauseChanged?.Invoke(true);
        SetInspectionCursorSuspended(true);

        // Opens on the pause panel, locked until the menu has finished scaling in.
        _navigator.Reset(_pausePanel);
        InputManager.Instance.UpdateActionMap(ActionMaps.PauseUI);
        UIButtonsManager.Instance.PlaySoundOpenMenu();
    }

    private void ApplyResumedState()
    {
        Time.timeScale = 1.0f;
        _canvas.enabled = false;
        PauseChanged?.Invoke(false);
        SetInspectionCursorSuspended(false);

        _navigator.Reset(_pausePanel);
        EventSystem.current.firstSelectedGameObject = null;
        EventSystem.current.SetSelectedGameObject(null);
        InputManager.Instance.UpdateToLastActionMap();
    }
}
