using System;
using Unity.Cinemachine;
using UnityEngine;

/// <summary>
/// Owns which room camera is live. Activating a camera lowers the previous one to
/// <see cref="InactivePriority"/> and raises the new one, so the CinemachineBrain blends between
/// them with its default blend. <see cref="ActivateWithCut"/> switches without a blend (respawn,
/// where RespawnCameraPan already does the transition).
/// </summary>
[DisallowMultipleComponent]
public class RoomCameraSwitcher : MonoBehaviour
{
    public const int InactivePriority = 0;
    // Same level the gameplay camera uses for cinematics (gameplay 10 / cinematic 20).
    public const int DefaultActivePriority = 10;

    [SerializeField] private CinemachineBrain _brain;
    [Tooltip("Room camera live when the scene starts. Every other room camera must start at priority 0.")]
    [SerializeField] private CinemachineCamera _initialCamera;
    [SerializeField, Min(InactivePriority)] private int _initialPriority = DefaultActivePriority;

    private CinemachineCamera _activeCamera;
    private CinemachineCamera _cutTarget;
    private CinemachineCore.GetBlendOverrideDelegate _previousBlendOverride;

    /// <summary>Raised with (previous, current) follow controllers; previous is null the first time.</summary>
    public event Action<FollowController, FollowController> ActiveCameraChanged;

    public CinemachineCamera ActiveCamera => _activeCamera;
    public FollowController ActiveFollow { get; private set; }

    private void Awake()
    {
        if (_brain == null)
            Debug.LogWarning($"[{nameof(RoomCameraSwitcher)}] '{name}': no CinemachineBrain assigned; respawn switches will blend instead of cutting.", this);

        if (_initialCamera == null)
        {
            Debug.LogError($"[{nameof(RoomCameraSwitcher)}] '{name}': assign the initial room camera.", this);
            return;
        }

        Activate(_initialCamera, _initialPriority);
    }

    private void OnEnable()
    {
        _previousBlendOverride = CinemachineCore.GetBlendOverride;
        CinemachineCore.GetBlendOverride = OverrideBlend;
    }

    private void OnDisable()
    {
        CinemachineCore.GetBlendOverride = _previousBlendOverride;
        _previousBlendOverride = null;
    }

    /// <summary>Makes <paramref name="roomCamera"/> the live camera; the Brain blends to it.</summary>
    public void Activate(CinemachineCamera roomCamera, int priority)
    {
        if (roomCamera == null)
        {
            Debug.LogError($"[{nameof(RoomCameraSwitcher)}] '{name}': tried to activate a missing camera.", this);
            return;
        }

        roomCamera.Priority = priority;
        if (roomCamera == _activeCamera) return;

        if (_activeCamera != null) _activeCamera.Priority = InactivePriority;

        FollowController previous = ActiveFollow;
        _activeCamera = roomCamera;
        ActiveFollow = roomCamera.GetComponent<FollowController>();
        if (ActiveFollow == null)
            Debug.LogWarning($"[{nameof(RoomCameraSwitcher)}] '{roomCamera.name}' has no {nameof(FollowController)}; player movement and respawn need one.", roomCamera);

        ActiveCameraChanged?.Invoke(previous, ActiveFollow);
    }

    /// <summary>Like <see cref="Activate"/>, but the Brain cuts to the camera instead of blending.</summary>
    public void ActivateWithCut(CinemachineCamera roomCamera, int priority)
    {
        if (roomCamera != null && roomCamera != _activeCamera) _cutTarget = roomCamera;
        Activate(roomCamera, priority);
    }

    private CinemachineBlendDefinition OverrideBlend(
        ICinemachineCamera fromCamera, ICinemachineCamera toCamera, CinemachineBlendDefinition defaultBlend, UnityEngine.Object owner)
    {
        CinemachineBlendDefinition blend = _previousBlendOverride != null
            ? _previousBlendOverride(fromCamera, toCamera, defaultBlend, owner)
            : defaultBlend;

        if (_cutTarget == null || owner != _brain || !ReferenceEquals(toCamera, _cutTarget)) return blend;

        _cutTarget = null;
        return new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.Cut, 0f);
    }
}
