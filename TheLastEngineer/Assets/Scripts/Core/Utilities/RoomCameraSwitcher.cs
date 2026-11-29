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

        // The scene start keeps the initial camera's authored orbit.
        ActivateInternal(_initialCamera, _initialPriority, Vector3.zero, aim: false);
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

    /// <summary>
    /// Makes <paramref name="roomCamera"/> the live camera, its orbit first aimed along
    /// <paramref name="viewDirection"/>, so the Brain's blend turns from the old orientation to it.
    /// Re-activating the live camera only updates its priority (free orbit is not overridden).
    /// </summary>
    public void Activate(CinemachineCamera roomCamera, int priority, Vector3 viewDirection)
    {
        ActivateInternal(roomCamera, priority, viewDirection, aim: true);
    }

    /// <summary>Like <see cref="Activate"/>, but the Brain cuts to the camera instead of blending.</summary>
    public void ActivateWithCut(CinemachineCamera roomCamera, int priority, Vector3 viewDirection)
    {
        if (roomCamera != null && roomCamera != _activeCamera) _cutTarget = roomCamera;
        ActivateInternal(roomCamera, priority, viewDirection, aim: true);
    }

    private void ActivateInternal(CinemachineCamera roomCamera, int priority, Vector3 viewDirection, bool aim)
    {
        if (roomCamera == null)
        {
            Debug.LogError($"[{nameof(RoomCameraSwitcher)}] '{name}': tried to activate a missing camera.", this);
            return;
        }

        if (roomCamera == _activeCamera)
        {
            roomCamera.Priority = priority;
            return;
        }

        FollowController previous = ActiveFollow;
        FollowController next = roomCamera.GetComponent<FollowController>();
        if (next == null)
            Debug.LogWarning($"[{nameof(RoomCameraSwitcher)}] '{roomCamera.name}' has no {nameof(FollowController)}; player movement and respawn need one.", roomCamera);
        // Before raising the priority: the Brain starts the blend on its next update.
        else if (aim)
            next.AimAlong(viewDirection);

        if (_activeCamera != null) _activeCamera.Priority = InactivePriority;
        roomCamera.Priority = priority;

        _activeCamera = roomCamera;
        ActiveFollow = next;
        ActiveCameraChanged?.Invoke(previous, ActiveFollow);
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
