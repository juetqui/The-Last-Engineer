using System;
using System.Collections;
using PrimeTween;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Short event played after the reactor's inspectionable is cleaned: once the inspection closes and the
/// camera finishes blending back from it, the player's input is locked and, behind panel fades (no
/// camera blend is ever visible), the event camera takes over, the proximity feedback is told to stop
/// (<see cref="FeedbackStopRequested"/>) while the pillar's liquid turns Clean, the zone reports its fade-out finished
/// (<see cref="ReportFeedbackStopped"/>) and the game camera comes back.
/// Each <see cref="ProximityFeedbackZone"/> that goes with this reactor references it in the Inspector.
/// </summary>
public class ReactorCleaningController : MonoBehaviour
{
    private const float Transparent = 0f;
    private const float Opaque = 1f;

    [Header("Trigger")]
    [SerializeField] private Inspectionable _inspectionable;

    [Header("Pillar")]
    [Tooltip("Optional. Its liquid turns Clean while the proximity feedback stops; the sequence waits for both.")]
    [SerializeField] private ReactorPillarController _pillar;

    [Header("Fade panel")]
    [SerializeField] private Image _panel;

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
    [Tooltip("Safety limit: longest wait for the zone to report its fade-out finished.")]
    [SerializeField, Min(0f)] private float _feedbackStopTimeout = 3f;
    [Tooltip("Seconds the pillar's liquid takes to turn Clean, while the proximity feedback stops.")]
    [SerializeField, Min(0f)] private float _pillarColorDuration = 1f;
    [SerializeField] private Ease _easeType = Ease.InOutSine;

    private ScannerController _scanner;
    private Coroutine _sequence;
    private Tween _fadeTween;
    private Tween _pillarTween;
    private int _gameCameraPriority;
    private int _eventCameraPriority;
    private bool _prioritiesChanged;
    private bool _inputLocked;
    private bool _played;
    private bool _feedbackStopped;

    /// <summary>
    /// Raised once, while the event camera is live: the proximity feedback must stop and then call
    /// <see cref="ReportFeedbackStopped"/> when its fade-out finishes.
    /// </summary>
    public event Action FeedbackStopRequested;

    /// <summary>The reactor's inspectionable; the proximity feedback silences its rumble while it is inspected.</summary>
    public Inspectionable Inspectionable => _inspectionable;

    /// <summary>Called by the stopped feedback when its fade-out finished (or right away if it was already off).</summary>
    public void ReportFeedbackStopped()
    {
        _feedbackStopped = true;
    }

    private void Awake()
    {
        if (_inspectionable == null || _panel == null || _gameCamera == null || _eventCamera == null)
        {
            Debug.LogError($"[{nameof(ReactorCleaningController)}] '{name}': assign the inspectionable, the panel and both cameras.", this);
            enabled = false;
            return;
        }

        SetPanelAlpha(Transparent);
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
        }

        _fadeTween.Stop();
        if (_panel != null) SetPanelAlpha(Transparent);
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

    // Waits for both the pillar's color change and the zone's fade-out; the timeout covers only the zone.
    private IEnumerator RequestFeedbackStop()
    {
        if (_pillar != null) _pillarTween = _pillar.TransitionToClean(_pillarColorDuration, _easeType);

        if (FeedbackStopRequested != null)
        {
            // Reset before raising: an inactive zone reports back inside the same call.
            _feedbackStopped = false;
            FeedbackStopRequested.Invoke();

            float elapsed = 0f;
            while (!_feedbackStopped && elapsed < _feedbackStopTimeout)
            {
                elapsed += Time.deltaTime;
                yield return null;
            }

            if (!_feedbackStopped)
                Debug.LogWarning($"[{nameof(ReactorCleaningController)}] '{name}': the proximity feedback did not report its fade-out within {_feedbackStopTimeout} s; continuing.", this);
        }

        while (_pillarTween.isAlive) yield return null;
    }

    private IEnumerator Fade(float alpha, float duration)
    {
        _fadeTween.Stop();
        if (duration <= 0f)
        {
            SetPanelAlpha(alpha);
            yield break;
        }

        _fadeTween = Tween.Alpha(_panel, alpha, duration, _easeType);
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

    private void SetPanelAlpha(float alpha)
    {
        Color color = _panel.color;
        color.a = alpha;
        _panel.color = color;
    }

    private void OnValidate()
    {
        if (_prioritizeCam <= _postponeCam)
            Debug.LogWarning($"[{nameof(ReactorCleaningController)}] '{name}': the event camera's priority should be higher than the game camera's postponed priority.", this);
    }
}
