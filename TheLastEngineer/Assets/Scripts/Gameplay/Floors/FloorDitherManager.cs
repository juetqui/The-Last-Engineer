using System;
using System.Collections.Generic;
using PrimeTween;
using UnityEngine;
using UnityEngine.Serialization;

/// <summary>
/// Publishes what the floor-dither Sub Graph hides, as shader globals:
/// <c>_FloorCutHeights</c> (world Y where each floor ends) and <c>_FloorFade</c> (0 = visible, 1 = hidden,
/// one per floor), plus up to 4 <see cref="DitherVolume"/> boxes that sit between the camera and the player:
/// <c>_DitherVolumeWorldToLocal</c> (world to unit-box matrices) and <c>_DitherVolumeFade</c> (one per slot).
/// Any material whose shader includes the Sub Graph reacts, without touching objects.
/// Runs in edit mode only to preview the dither from the Inspector; gameplay logic stays Play-only.
/// </summary>
[ExecuteAlways]
public class FloorDitherManager : MonoBehaviour
{
    public static FloorDitherManager Instance { get; private set; }

    private const int FloorCount = 4;
    private const int CutCount = FloorCount - 1;
    private const float GizmoPlaneSize = 60f;
    private const float DefaultVolumeEaseDuration = 0.25f;
    private const float DefaultVolumeOpacity = 0.3f;
    private const float InstantStep = 1f;
    // Rendering Layer "DitherVolumeExcluded" (TagManager). Must match FLOOR_DITHER_EXCLUDED_LAYER in FloorDither.hlsl.
    private const uint ExcludedRenderingLayer = 1u << 4;

    private static readonly int CutHeightsId = Shader.PropertyToID("_FloorCutHeights");
    private static readonly int FadeId = Shader.PropertyToID("_FloorFade");
    private static readonly int VolumeWorldToLocalId = Shader.PropertyToID("_DitherVolumeWorldToLocal");
    private static readonly int VolumeFadeId = Shader.PropertyToID("_DitherVolumeFade");
    // Player's floor for shaders that hide what is on other floors (QuickOutline distance fade).
    // Published as index + 1 so an unset global (0) means "no floor manager": the rule stays off.
    private static readonly int CurrentFloorId = Shader.PropertyToID("_FloorCurrent");
    private const float NoCurrentFloor = 0f;

    [Header("Alturas de corte (Y de mundo) entre pisos, de abajo hacia arriba:\nUnderground|Base, Base|First, First|Second.")]
    [SerializeField] private float[] floorCutHeights = new float[CutCount];
    [SerializeField] private FloorHeight startFloor = FloorHeight.Base;

    [Header("Transicion")]
    [SerializeField] private Ease ease;
    [SerializeField, Min(0f)] private float easeDuration;

    [Header("Opacidad segun piso")]
    [SerializeField, Range(0f, 1f)] private float targetLowerFloorOpacity;
    [SerializeField, Range(0f, 1f)] private float targetUpperFloorOpacity;

    [Header("Volumenes de dither (DitherVolume entre la camara y el jugador)")]
    [Tooltip("Camara de gameplay (la que tiene el CinemachineBrain).")]
    [SerializeField] private Camera viewCamera;
    [SerializeField] private Transform player;
    [Tooltip("Offset en mundo desde el pivot del jugador hasta el punto que se une con la camara.")]
    [SerializeField] private Vector3 playerCenterOffset = Vector3.up;
    [SerializeField] private Ease volumeEase = Ease.Linear;
    [SerializeField, Min(0f)] private float volumeEaseDuration = DefaultVolumeEaseDuration;
    [SerializeField, Range(0f, 1f)] private float targetVolumeOpacity = DefaultVolumeOpacity;

    [Header("Exclusion")]
    [Tooltip("Los objetos en estas layers ignoran el dither por piso (los DitherVolume los siguen afectando). " +
             "Se lee una sola vez al iniciar, segun la layer del objeto que tiene el Renderer; no se ve en el preview.")]
    [FormerlySerializedAs("volumeExcludedLayers")]
    [SerializeField] private LayerMask excludedLayers;

    [Header("Preview en editor (fuera de Play Mode)")]
    [SerializeField] private bool previewInEditor;
    [SerializeField] private FloorHeight previewFloor = FloorHeight.Base;
    [Tooltip("Dithera los primeros 4 DitherVolume de la escena con la opacidad de volumen.")]
    [SerializeField] private bool previewVolumesInEditor;

    private readonly float[] _fadeBuffer = new float[FloorCount];
    private Vector4 _currentFade;
    private Vector4 _tweenFrom;
    private Vector4 _tweenTo;
    private Tween _fadeTween;

    private readonly Matrix4x4[] _volumeMatrices = new Matrix4x4[DitherVolumeSlots.SlotCount];
    private DitherVolumeSlots _volumeSlots = new();
    private bool _volumesIdle;
    private bool _missingVolumeReferencesWarned;

    private void Awake()
    {
        if (!Application.isPlaying) return;

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        if (!Application.isPlaying) return;

        Shader.SetGlobalVector(CutHeightsId, BuildCutHeights());
        SetFade(TargetFade(startFloor));
        SetCurrentFloor(startFloor);
        MarkExcludedRenderers();
    }

    private void OnEnable()
    {
        if (!Application.isPlaying) ApplyEditorPreview();
    }

    private void OnDisable()
    {
        _fadeTween.Stop();
        // Leave every floor visible so other scenes (or this one after the manager goes away) are not dithered.
        SetFade(Vector4.zero);
        Shader.SetGlobalFloat(CurrentFloorId, NoCurrentFloor);
        ClearVolumes();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void LateUpdate()
    {
        if (Application.isPlaying) UpdateVolumes();
        else if (previewVolumesInEditor) PublishVolumePreview();
    }

    public void DitherFloor(FloorHeight floor)
    {
        if (!isActiveAndEnabled) return;

        _fadeTween.Stop();
        // Instant, not tweened with the dither: outlines on other floors hide as soon as the floor changes.
        SetCurrentFloor(floor);
        var target = TargetFade(floor);

        if (easeDuration <= 0f)
        {
            SetFade(target);
            return;
        }

        _tweenFrom = _currentFade;
        _tweenTo = target;
        _fadeTween = Tween.Custom(this, 0f, 1f, easeDuration,
            (manager, t) => manager.SetFade(Vector4.LerpUnclamped(manager._tweenFrom, manager._tweenTo, t)), ease);
    }

    /// <summary>True while the volume holds a shader slot (dithering, or fading in or out).</summary>
    public bool IsVolumeDithering(int volumeId) => _volumeSlots.IsDithering(volumeId);

    private Vector4 TargetFade(FloorHeight floor)
    {
        FloorFadeRules.Compute((int)floor, targetLowerFloorOpacity, targetUpperFloorOpacity, _fadeBuffer);
        return new Vector4(_fadeBuffer[0], _fadeBuffer[1], _fadeBuffer[2], _fadeBuffer[3]);
    }

    private void SetFade(Vector4 fade)
    {
        _currentFade = fade;
        Shader.SetGlobalVector(FadeId, fade);
    }

    private static void SetCurrentFloor(FloorHeight floor) =>
        Shader.SetGlobalFloat(CurrentFloorId, (int)floor + 1f);

    private Vector4 BuildCutHeights()
    {
        // w is unused: there is no cut above the top floor.
        return new Vector4(floorCutHeights[0], floorCutHeights[1], floorCutHeights[2], float.MaxValue);
    }

    // Shaders can't read a GameObject's layer, so excluded renderers get a Rendering Layer bit that
    // FloorDither.hlsl tests. Runs once: later layer changes and spawned objects are not picked up.
    // Play mode only, so scenes are never modified.
    private void MarkExcludedRenderers()
    {
        if (excludedLayers.value == 0) return;

        var renderers = FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (var target in renderers)
        {
            if ((excludedLayers.value & (1 << target.gameObject.layer)) != 0)
                target.renderingLayerMask |= ExcludedRenderingLayer;
        }
    }

    // Play mode, every frame. A volume dithers while the segment camera -> player center crosses its box.
    // Reads the camera before or after Cinemachine moves it this frame; a one-frame lag is not noticeable.
    private void UpdateVolumes()
    {
        var volumes = DitherVolume.Active;
        if (volumes.Count == 0 && _volumesIdle) return;

        if (viewCamera == null || player == null)
        {
            if (volumes.Count > 0 && !_missingVolumeReferencesWarned)
            {
                Debug.LogWarning($"{name}: asigna la camara y el jugador para que los DitherVolume funcionen.", this);
                _missingVolumeReferencesWarned = true;
            }
            if (!_volumesIdle) ClearVolumes();
            return;
        }

        var cameraPosition = viewCamera.transform.position;
        var playerCenter = player.position + playerCenterOffset;

        _volumeSlots.BeginFrame();
        for (var i = 0; i < volumes.Count; i++)
        {
            var worldToBox = volumes[i].WorldToUnitBox;
            var start = ToNumerics(worldToBox.MultiplyPoint3x4(cameraPosition));
            var end = ToNumerics(worldToBox.MultiplyPoint3x4(playerCenter));
            if (DitherVolumeRules.SegmentIntersectsUnitBox(start, end))
                _volumeSlots.Request(volumes[i].Id);
        }

        _volumeSlots.Advance(volumeEaseDuration > 0f ? Time.deltaTime / volumeEaseDuration : InstantStep);
        PublishVolumeSlots(volumes);
    }

    private void PublishVolumeSlots(IReadOnlyList<DitherVolume> volumes)
    {
        var fade = Vector4.zero;
        var maxFade = 1f - targetVolumeOpacity;
        var usableEase = UsableEase(volumeEase);

        for (var slot = 0; slot < DitherVolumeSlots.SlotCount; slot++)
        {
            var owner = _volumeSlots.OwnerAt(slot);
            if (owner == DitherVolumeSlots.NoOwner) continue;

            // A volume disabled mid-transition fades out with its last box.
            var volume = FindVolume(volumes, owner);
            if (volume != null) _volumeMatrices[slot] = volume.WorldToUnitBox;

            fade[slot] = maxFade * Easing.Evaluate(_volumeSlots.ProgressAt(slot), usableEase);
        }

        PublishVolumes(fade);
    }

    // Edit mode only: the first 4 volumes at full volume opacity, so the boxes can be tuned without playing.
    private void PublishVolumePreview()
    {
        var fade = Vector4.zero;
        var volumes = DitherVolume.Active;
        var count = Mathf.Min(volumes.Count, DitherVolumeSlots.SlotCount);

        for (var slot = 0; slot < count; slot++)
        {
            _volumeMatrices[slot] = volumes[slot].WorldToUnitBox;
            fade[slot] = 1f - targetVolumeOpacity;
        }

        PublishVolumes(fade);
    }

    private void PublishVolumes(Vector4 fade)
    {
        var idle = fade == Vector4.zero;
        if (idle && _volumesIdle) return;

        Shader.SetGlobalMatrixArray(VolumeWorldToLocalId, _volumeMatrices);
        Shader.SetGlobalVector(VolumeFadeId, fade);
        _volumesIdle = idle;
    }

    private void ClearVolumes()
    {
        _volumeSlots = new DitherVolumeSlots();
        Shader.SetGlobalVector(VolumeFadeId, Vector4.zero);
        _volumesIdle = true;
    }

    private static DitherVolume FindVolume(IReadOnlyList<DitherVolume> volumes, int id)
    {
        for (var i = 0; i < volumes.Count; i++)
            if (volumes[i].Id == id) return volumes[i];
        return null;
    }

    // Ease.Default reads PrimeTween's global setting and Ease.Custom needs a curve: neither works with
    // Easing.Evaluate, so both fall back to linear.
    private static Ease UsableEase(Ease value) => value is Ease.Custom or Ease.Default ? Ease.Linear : value;

    private static System.Numerics.Vector3 ToNumerics(Vector3 value) => new(value.x, value.y, value.z);

    private void OnValidate()
    {
        if (floorCutHeights == null || floorCutHeights.Length != CutCount)
            Array.Resize(ref floorCutHeights, CutCount);

        for (var i = 1; i < CutCount; i++)
        {
            if (floorCutHeights[i] < floorCutHeights[i - 1])
                Debug.LogWarning($"{name}: las alturas de corte deben ir de menor a mayor (indice {i}).", this);
        }

        if (volumeEase is Ease.Custom or Ease.Default)
            Debug.LogWarning($"{name}: volumeEase no admite {volumeEase}; se usa Linear.", this);

        if (Application.isPlaying)
        {
            if (Instance == this) Shader.SetGlobalVector(CutHeightsId, BuildCutHeights());
        }
        else if (isActiveAndEnabled)
        {
            ApplyEditorPreview();
        }
    }

    // Edit mode only. With a preview off, what it covers is left visible, as in a scene without a manager.
    // Entering Play Mode disables this instance first (reset), then Start applies startFloor.
    private void ApplyEditorPreview()
    {
        if (previewInEditor)
        {
            Shader.SetGlobalVector(CutHeightsId, BuildCutHeights());
            SetFade(TargetFade(previewFloor));
            SetCurrentFloor(previewFloor);
        }
        else
        {
            SetFade(Vector4.zero);
            Shader.SetGlobalFloat(CurrentFloorId, NoCurrentFloor);
        }

        if (previewVolumesInEditor) PublishVolumePreview();
        else ClearVolumes();

#if UNITY_EDITOR
        UnityEditor.SceneView.RepaintAll();
#endif
    }

    private void OnDrawGizmosSelected()
    {
        if (floorCutHeights == null) return;

        Gizmos.color = Color.cyan;
        var center = transform.position;
        foreach (var height in floorCutHeights)
            Gizmos.DrawWireCube(new Vector3(center.x, height, center.z), new Vector3(GizmoPlaneSize, 0f, GizmoPlaneSize));
    }
}
