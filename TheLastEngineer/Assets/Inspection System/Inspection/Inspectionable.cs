using System;
using UnityEngine;

public class Inspectionable : MonoBehaviour, IInteractable, IActivationSource
{
    #region -----INTERFACE VARIABLES-----
    public InteractablePriority Priority => InteractablePriority.Low;
    public Transform Transform => transform;
    public bool RequiresHoldInteraction => false;
    #endregion

    [SerializeField] private InspectionType _type = InspectionType.None;
    [SerializeField] private Collider _collider = default;
    [SerializeField] private ParticlesFeedbackManager _positiveFM = default;
    [SerializeField] private ParticlesFeedbackManager _negativeFM = default;

    [Header("Audio")]
    [Tooltip("Played once when the object is cleaned. Empty = no sound.")]
    [SerializeField] private AudioClip _cleanedClip;
    [SerializeField, Range(0f, 1f)] private float _cleanedVolume = 1f;

    // Una vez limpio queda limpio: como fuente de activacion nunca vuelve a false.
    private bool _isCleaned = false;

    public CorruptionGenerator CorruptionGenerator { get; private set; }

    public event Action OnFinished;
    public event Action OnCleaned;
    public event Action<bool> OnActivationChanged;
    // Raised by InspectionPlayerManager once per open/close (cancelled or completed). Interact can't
    // signal it: it runs twice per open; OnFinished only fires on completion.
    public event Action OnInspectionStarted;
    public event Action OnInspectionEnded;

    public InspectionType Type { get { return _type; } }
    public bool IsActive => _isCleaned;

    private void Start()
    {
        CorruptionGenerator = GetComponent<CorruptionGenerator>();
    }

    public bool CanInteract(PlayerNodeHandler playerNodeHandler)
    {
        return playerNodeHandler != null;
    }

    public void Interact(PlayerNodeHandler playerNodeHandler, out bool succededInteraction)
    {
        succededInteraction = true;
    }

    public void NotifyInspectionStarted() => OnInspectionStarted?.Invoke();

    public void NotifyInspectionEnded() => OnInspectionEnded?.Invoke();

    public void StopInteraction()
    {
        OnFinished?.Invoke();
    }

    public void CorruptionCleaned(CorruptionGenerator generator)
    {
        generator.OnObjectCleaned -= CorruptionCleaned;
        _negativeFM.StopParticles();
        _positiveFM.StartParticles();
        OnFinished?.Invoke();
        PlayCleanedSound();
        OnCleaned?.Invoke();

        _isCleaned = true;
        OnActivationChanged?.Invoke(true);

        _collider.enabled = false;
    }

    private void PlayCleanedSound()
    {
        if (_cleanedClip == null) return;

        if (SFXManager.Instance == null)
        {
            Debug.LogWarning($"{nameof(Inspectionable)} on '{name}': no {nameof(SFXManager)} in the scene, cleaned sound skipped.", this);
            return;
        }

        // 2D: the inspection is still open, so this is direct feedback to the player.
        SFXManager.Instance.PlaySFX(_cleanedClip, transform, _cleanedVolume, is3D: false);
    }
}

public enum InspectionType
{
    None,
    Panel,
    Battery
}
