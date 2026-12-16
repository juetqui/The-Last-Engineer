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
        _scanTween = Tween.Scale(transform, Vector3.one * _startScale, Vector3.one * _targetScale, _easeTime, _easeType)
            .OnComplete(this, scanner => scanner.FinishScanning());
    }

    private void FinishScanning()
    {
        transform.localScale = Vector3.one * _startScale;
        OnScanFinished?.Invoke();
    }
}
