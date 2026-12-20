using System;
using PrimeTween;
using UnityEngine;
using UnityEngine.Serialization;

public class ScannerController : MonoBehaviour
{
    public static ScannerController Instance = null;

    [SerializeField] private float _startScale = 0.1f;
    [SerializeField] private float _targetScale = 6f;
    [FormerlySerializedAs("_targetTime")]
    [SerializeField] private float _easeTime = 1f;
    [SerializeField] private Ease _easeType = Ease.Linear;

    [Header("Audio")]
    [Tooltip("Played once when the scan starts expanding. Empty = no sound.")]
    [SerializeField] private AudioClip _scanClip;
    [SerializeField, Range(0f, 1f)] private float _scanVolume = 1f;

    private CorruptionGenerator _corruptionGenerator = default;

    private Tween _scanTween = default;

    public Action OnScanFinished = delegate { };

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(Instance.gameObject);
            Instance = null;
        }

        Instance = this;
    }

    private void Start()
    {
        InspectorController.Instance.OnTargetEnabled += ListenToTarget;
    }

    private void OnDestroy()
    {
        _scanTween.Stop();
    }

    private void ListenToTarget(UIInspectionable inspectionable)
    {
        _corruptionGenerator = inspectionable.CorruptionGenerator;
        _corruptionGenerator.OnObjectCleaned += SetScan;
    }

    private void SetScan(CorruptionGenerator corruptionGenerator)
    {
        if (corruptionGenerator != _corruptionGenerator) return;

        InspectionSystem.Instance.OnResetRot += StartScanning;
        GamepadCursor.Instance.CenterCursor();
        InspectionSystem.Instance.ResetRot();

        _corruptionGenerator.OnObjectCleaned -= SetScan;
        _corruptionGenerator = null;
    }

    private void StartScanning()
    {
        // Unsubscribed up front: a manual rotation reset during the scan must not restart it.
        InspectionSystem.Instance.OnResetRot -= StartScanning;

        _scanTween.Stop();
        PlayScanSound();
        _scanTween = Tween.Scale(transform, Vector3.one * _startScale, Vector3.one * _targetScale, _easeTime, _easeType)
            .OnComplete(this, scanner => scanner.FinishScanning());
    }

    private void PlayScanSound()
    {
        if (_scanClip == null) return;

        if (SFXManager.Instance == null)
        {
            Debug.LogWarning($"{nameof(ScannerController)} on '{name}': no {nameof(SFXManager)} in the scene, scan sound skipped.", this);
            return;
        }

        // 2D: the inspection is still open, so this is direct feedback to the player.
        SFXManager.Instance.PlaySFX(_scanClip, transform, _scanVolume, is3D: false);
    }

    private void FinishScanning()
    {
        transform.localScale = Vector3.one * _startScale;
        OnScanFinished?.Invoke();
    }
}
