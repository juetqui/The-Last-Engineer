using System;
using PrimeTween;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Threading.Tasks;
using UnityEngine.SceneManagement;

public class LevelLoader : MonoBehaviour
{
    public static LevelLoader Instance;

    [SerializeField] private GameObject loadingAnimator;
    [SerializeField] private Image loadingFade;

    [SerializeField] private Animator elevatorAnim;

    [Header("Loading")]
    [Tooltip("Segundos minimos que se muestra la pantalla de carga, aunque la escena ya este lista.")]
    [SerializeField] private float minLoadingDuration = 3f;

    [Header("Fade")]
    [SerializeField] private float fadeDuration;
    [SerializeField] private float levelChangeDelay;
    [SerializeField] private float initialFadeDelay = 1.5f;

    [Header("Debug")]
    [SerializeField] private bool debug = false;
    [SerializeField] private string debugScene;

    private string _scene;
    private float _loadingStartTime;
    private bool _isLoading;
    private bool _isDestroyed;
    private AsyncOperation _asyncScene;
    private BaseInputModule _blockedUIModule;

    public Action OnLoading;

    /// <summary>Raised as soon as a load is requested, before the fade to black. Player input is held from here.</summary>
    public event Action LoadingStarted;

    /// <summary>Raised once the new scene has faded in (or the loader is destroyed mid-load). Player input comes back here.</summary>
    public event Action LoadingFinished;

    /// <summary>Full-screen fade image of the loader that survives scene changes; read it when needed, don't cache it.</summary>
    public Image FadePanel => loadingFade;

    /// <summary>True from <see cref="SetScene"/> until the new scene has faded in; the loader owns the panel meanwhile.</summary>
    public bool IsLoading => _isLoading;

    private void Awake()
    {
        // The duplicate is switched off, not destroyed: scene UnityEvents wired to it would silently
        // do nothing on a destroyed target. SetScene forwards their calls to the surviving loader.
        if (Instance != null && Instance != this)
        {
            gameObject.SetActive(false);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        loadingAnimator.SetActive(false);
    }

    private void Start()
    {
        if (Instance != this) return;

        Tween.Alpha(loadingFade, 0f, fadeDuration, startDelay: initialFadeDelay, useUnscaledTime: true);
    }

    private void OnDestroy()
    {
        _isDestroyed = true;

        // Si nos destruyen a mitad de una carga, liberamos la escena pendiente
        // para que no quede trabada esperando el allowSceneActivation.
        if (_asyncScene != null) _asyncScene.allowSceneActivation = true;
        if (_isLoading) FinishLoading();

        if (Instance == this) Instance = null;
    }

    // La escena no se activa hasta que pasen los segundos minimos de show Y el disco este listo.
    // Con allowSceneActivation = false, AsyncOperation.progress topea en 0.9f.
    private async Task WaitForLoadingScreen()
    {
        while (!_isDestroyed && (Time.unscaledTime - _loadingStartTime < minLoadingDuration || _asyncScene.progress < 0.9f))
            await Task.Yield();
    }

    private async Task ChangeLevel()
    {
        _asyncScene = SceneManager.LoadSceneAsync(_scene);
        _asyncScene.allowSceneActivation = false;

        loadingAnimator.SetActive(true);
        _loadingStartTime = Time.unscaledTime;

        elevatorAnim.SetTrigger("NewStartLoading");
        elevatorAnim.SetTrigger("IsLoading");

        await WaitForLoadingScreen();
        if (_isDestroyed) return;

        elevatorAnim.ResetTrigger("NewStartLoading");
        elevatorAnim.ResetTrigger("IsLoading");
        elevatorAnim.SetTrigger("LoadingComplete");

        await Tween.Delay(levelChangeDelay, useUnscaledTime: true);
        if (_isDestroyed) return;

        await Tween.Alpha(loadingFade, 1f, fadeDuration, useUnscaledTime: true);
        if (_isDestroyed) return;

        _asyncScene.allowSceneActivation = true;
        while (!_isDestroyed && !_asyncScene.isDone) await Task.Yield();
        if (_isDestroyed) return;

        // The new scene brings its own EventSystem.
        BlockUIInput();

        loadingAnimator.SetActive(false);

        _asyncScene = null;
    }

    /// <summary>Loads a scene with the loading screen. Safe on a scene's duplicate loader: it forwards to <see cref="Instance"/>.</summary>
    public void SetScene(string scene)
    {
        if (Instance != null && Instance != this)
        {
            Instance.SetScene(scene);
            return;
        }

        if (_isLoading) return;

        // Checked before holding the input: a load that can't start would never give it back.
        if (!Application.CanStreamedLevelBeLoaded(scene))
        {
            Debug.LogError($"{nameof(LevelLoader)}: scene '{scene}' can't be loaded; check its name and the Build Profiles scene list.", this);
            return;
        }

        SetFade(scene);
    }

    private void BeginLoading()
    {
        _isLoading = true;
        BlockUIInput();
        LoadingStarted?.Invoke();
    }

    private void FinishLoading()
    {
        _isLoading = false;
        ReleaseUIInput();
        LoadingFinished?.Invoke();
    }

    // The module and not the EventSystem: disabling the latter leaves EventSystem.current null for the menus.
    private void BlockUIInput()
    {
        EventSystem eventSystem = EventSystem.current;
        if (eventSystem == null || !eventSystem.TryGetComponent(out BaseInputModule module) || !module.enabled) return;

        _blockedUIModule = module;
        _blockedUIModule.enabled = false;
    }

    private void ReleaseUIInput()
    {
        if (_blockedUIModule != null) _blockedUIModule.enabled = true;
        _blockedUIModule = null;
    }

    private async void SetFade(string scene)
    {
        BeginLoading();

        await Tween.Alpha(loadingFade, 1f, fadeDuration, useUnscaledTime: true);
        if (_isDestroyed) return;

        OnLoading?.Invoke();
        _scene = scene;
        var changeTask = ChangeLevel();

        await Tween.Alpha(loadingFade, 0f, fadeDuration, useUnscaledTime: true);
        await changeTask;
        if (_isDestroyed) return;

        await Tween.Alpha(loadingFade, 0f, fadeDuration, useUnscaledTime: true);
        if (_isDestroyed) return;

        FinishLoading();
    }

    public void PerformDebug() => SetScene(debugScene);
}
