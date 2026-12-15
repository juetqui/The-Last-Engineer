using System;
using System.Collections;
using PrimeTween;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Short event played after the reactor's inspectionable is cleaned: once the inspection closes and the
/// camera finishes blending back from it, the player's input is locked and, behind panel fades (no
/// camera blend is ever visible), the event camera takes over, <see cref="FeedbackStopRequested"/> is raised
/// (the proximity feedback fades out, the pillars' liquid turns Clean), every registered participant reports
/// back (<see cref="ReportFeedbackStopped"/>) and the game camera comes back.
/// The fades use the live <see cref="LevelLoader"/>'s panel: the one in this scene is destroyed as a
/// duplicate when the level is loaded from another scene.
/// Each <see cref="ProximityFeedbackZone"/> and <see cref="ReactorPillarController"/> that goes with this
/// reactor references it in the Inspector and registers itself while enabled.
/// </summary>
public class ReactorCleaningController : MonoBehaviour
{
    private const float Transparent = 0f;
    private const float Opaque = 1f;

    [Header("Trigger")]
    [SerializeField] private Inspectionable _inspectionable;

    [Header("Cameras")]
    [SerializeField] private CinemachineCamera _gameCamera;
    [SerializeField] private CinemachineCamera _eventCamera;
    [Tooltip("Priority given to the game camera while the event camera is live.")]
    [SerializeField] private int _postponeCam;
    [Tooltip("Priority given to the event camera. Must be higher than every other live camera's.")]
    [SerializeField] private int _prioritizeCam = 30;

    [Header("Timing")]
    [Tooltip("Fixed wait after each camera change before fading out. Keep it at least as long as the Brain's blend, or the blend shows.")]
    [SerializeField, Min(0f)] private float _blendWaitDuration = 1.2f;
    [SerializeField, Min(0f)] private float _fadeInDuration = 0.5f;
    [SerializeField, Min(0f)] private float _fadeOutDuration = 0.5f;
    [Tooltip("Seconds on the event camera, after its fade-out, before the proximity feedback is stopped.")]
    [SerializeField, Min(0f)] private float _holdDuration = 1f;
    [Tooltip("Seconds after the proximity feedback finished fading out, before fading back to the game camera.")]
    [SerializeField, Min(0f)] private float _afterStopDuration = 1f;
    [Tooltip("Safety limit: longest wait for every zone and pillar to report back.")]
    [SerializeField, Min(0f)] private float _feedbackStopTimeout = 3f;
    [Tooltip("Seconds every pillar's liquid takes to turn Clean, while the proximity feedback stops.")]
    [SerializeField, Min(0f)] private float _pillarColorDuration = 1f;
    [SerializeField] private Ease _easeType = Ease.InOutSine;

    private ScannerController _scanner;
    private Coroutine _sequence;
    private Tween _fadeTween;
    private int _gameCameraPriority;
    private int _eventCameraPriority;
    private bool _prioritiesChanged;
    private bool _inputLocked;
    private bool _played;
    private readonly StopReportTracker _stopReports = new StopReportTracker();

    /// <summary>
    /// Raised once, while the event camera is live: the proximity feedback fades out and the pillars turn
    /// Clean; each registered participant calls <see cref="ReportFeedbackStopped"/> when it is done.
    /// </summary>
    public event Action FeedbackStopRequested;

    /// <summary>The reactor's inspectionable; the proximity feedback silences its rumble while it is inspected.</summary>
    public Inspectionable Inspectionable => _inspectionable;

    /// <summary>Seconds every pillar takes to turn Clean when <see cref="FeedbackStopRequested"/> is raised.</summary>
    public float PillarColorDuration => _pillarColorDuration;

    /// <summary>Ease of the pillars' color change.</summary>
    public Ease PillarEase => _easeType;

    /// <summary>
    /// Called by a zone or pillar while it is enabled: after raising <see cref="FeedbackStopRequested"/>
    /// the sequence waits for its report.
    /// </summary>
    public void RegisterStopParticipant(UnityEngine.Object participant)
    {
        _stopReports.Register(participant);
    }

    /// <summary>Called on disable; a pending report from this participant no longer holds the sequence.</summary>
    public void UnregisterStopParticipant(UnityEngine.Object participant)
    {
        _stopReports.Unregister(participant);
    }

    /// <summary>Called by a participant when its stop finished (or right away if it had nothing to do).</summary>
    public void ReportFeedbackStopped(UnityEngine.Object participant)
    {
        _stopReports.Report(participant);
    }

    private void Awake()
    {
        if (_inspectionable == null || _gameCamera == null || _eventCamera == null)
        {
            Debug.LogError($"[{nameof(ReactorCleaningController)}] '{name}': assign the inspectionable and both cameras.", this);
            enabled = false;
        }
    }

    private void OnEnable()
    {
        if (_inspectionable != null) _inspectionable.OnCleaned += HandleCleaned;
    }

    private void OnDisable()
    {
        if (_inspectionable != null) _inspectionable.OnCleaned -= HandleCleaned;
        UnsubscribeFromScanner();

        if (_sequence != null)
        {
            StopCoroutine(_sequence);
            _sequence = null;

            // Only if the sequence was using it: the panel is shared with the level loader.
            _fadeTween.Stop();
            if (TryGetFadePanel(out Image panel)) SetAlpha(panel, Transparent);
        }

        RestoreCameraPriorities();
        UnlockInput();
    }

    private void HandleCleaned()
    {
        if (_played) return;
        _played = true;

        // OnCleaned fires with the inspection still open; closing it hands input back to the player,
        // so the sequence waits for it. Subscribed after InspectionPlayerManager, so this runs after it.
        _scanner = ScannerController.Instance;
        if (_scanner == null)
        {
            StartSequence();
            return;
        }

        _scanner.OnScanFinished += HandleScanFinished;
    }

    private void HandleScanFinished()
    {
        UnsubscribeFromScanner();
        StartSequence();
    }

    private void UnsubscribeFromScanner()
    {
        if (_scanner == null) return;
        _scanner.OnScanFinished -= HandleScanFinished;
        _scanner = null;
    }

    private void StartSequence()
    {
        if (!isActiveAndEnabled) return;

        if (LevelLoader.Instance == null)
            Debug.LogWarning($"[{nameof(ReactorCleaningController)}] '{name}': no {nameof(LevelLoader)} in the scene; the sequence plays without fades.", this);

        _sequence = StartCoroutine(PlaySequence());
    }

    private IEnumerator PlaySequence()
    {
        // The inspection's close starts the blend back to the game camera (UpdateCameras).
        yield return WaitForBlend();
        LockInput();

        yield return Fade(Opaque, _fadeInDuration);
        PrioritizeEventCamera();
        yield return WaitForBlend();
        yield return Fade(Transparent, _fadeOutDuration);

        yield return new WaitForSeconds(_holdDuration);
        yield return RequestFeedbackStop();
        yield return new WaitForSeconds(_afterStopDuration);

        yield return Fade(Opaque, _fadeInDuration);
        RestoreCameraPriorities();
        yield return WaitForBlend();
        yield return Fade(Transparent, _fadeOutDuration);

        UnlockInput();
        _sequence = null;
    }

    // Waits for every registered zone and pillar; the timeout keeps a silent one from holding the player.
    private IEnumerator RequestFeedbackStop()
    {
        // Begin before raising: a participant with nothing to do reports back inside the same call.
        _stopReports.Begin();
        FeedbackStopRequested?.Invoke();

        float elapsed = 0f;
        while (!_stopReports.IsComplete && elapsed < _feedbackStopTimeout)
        {
            elapsed += Time.deltaTime;
            yield return null;
        }

        if (!_stopReports.IsComplete)
            Debug.LogWarning($"[{nameof(ReactorCleaningController)}] '{name}': {_stopReports.PendingCount} zone(s)/pillar(s) did not report back within {_feedbackStopTimeout} s; continuing.", this);
    }

    private IEnumerator Fade(float alpha, float duration)
    {
        _fadeTween.Stop();
        if (!TryGetFadePanel(out Image panel)) yield break;

        if (duration <= 0f)
        {
            SetAlpha(panel, alpha);
            yield break;
        }

        _fadeTween = Tween.Alpha(panel, alpha, duration, _easeType);
        yield return _fadeTween.ToYieldInstruction();
    }

    // Fixed time instead of polling the Brain: polling let the fade-out start while the blend still showed.
    private IEnumerator WaitForBlend()
    {
        yield return new WaitForSeconds(_blendWaitDuration);
    }

    private void PrioritizeEventCamera()
    {
        _gameCameraPriority = _gameCamera.Priority;
        _eventCameraPriority = _eventCamera.Priority;
        _prioritiesChanged = true;

        _eventCamera.Priority = _prioritizeCam;
        _gameCamera.Priority = _postponeCam;
    }

    private void RestoreCameraPriorities()
    {
        if (!_prioritiesChanged) return;
        _prioritiesChanged = false;

        if (_eventCamera != null) _eventCamera.Priority = _eventCameraPriority;
        if (_gameCamera != null) _gameCamera.Priority = _gameCameraPriority;
    }

    private void LockInput()
    {
        _inputLocked = true;
        if (InputManager.Instance != null) InputManager.Instance.UpdateActionMap(ActionMaps.UI);
        if (PlayerController.Instance != null) PlayerController.Instance.SetCanMove(false);
    }

    private void UnlockInput()
    {
        if (!_inputLocked) return;
        _inputLocked = false;

        if (InputManager.Instance != null) InputManager.Instance.UpdateActionMap(ActionMaps.Player);
        if (PlayerController.Instance != null) PlayerController.Instance.SetCanMove(true);
    }

    // False while a scene is loading: the loader is fading the same panel.
    private static bool TryGetFadePanel(out Image panel)
    {
        LevelLoader loader = LevelLoader.Instance;
        panel = loader != null && !loader.IsLoading ? loader.FadePanel : null;
        return panel != null;
    }

    private static void SetAlpha(Image panel, float alpha)
    {
        Color color = panel.color;
        color.a = alpha;
        panel.color = color;
    }

    private void OnValidate()
    {
        if (_prioritizeCam <= _postponeCam)
            Debug.LogWarning($"[{nameof(ReactorCleaningController)}] '{name}': the event camera's priority should be higher than the game camera's postponed priority.", this);
    }
}
