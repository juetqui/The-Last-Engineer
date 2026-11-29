using Unity.Cinemachine;
using UnityEngine;

/// <summary>
/// Replacement for CinemachineConfiner3D that confines the camera to the union of the volumes in a
/// <see cref="ConfinerVolumeSet"/>. Steady confinement is rigid (the camera never pokes through a
/// wall), while jumps in the correction (swapping the volume set, or the nearest piece changing)
/// are smoothed over <c>_transitionDamping</c> seconds. A camera cut or respawn (previous state
/// invalid) or a target warp skips the smoothing.
/// </summary>
[ExecuteAlways]
[DisallowMultipleComponent]
[AddComponentMenu("Cinemachine/Procedural/Extensions/Union Confiner 3D")]
public class UnionConfiner3D : CinemachineExtension
{
    private const float DebugMarkerRadius = 0.15f;

    [SerializeField] private ConfinerVolumeSet _volumeSet;
    [Tooltip("Seconds for a jump in the confinement (room swap) to settle; 99% done after this time.")]
    [SerializeField, Min(0f)] private float _transitionDamping = 0.6f;
    [Tooltip("Frame-to-frame change of the correction, in meters, above which it is treated as a jump and smoothed.")]
    [SerializeField, Min(0f)] private float _jumpThreshold = 0.25f;

    private Vector3 _debugRawPosition;
    private Vector3 _debugConfinedPosition;

    private class VcamExtraState : VcamExtraStateBase
    {
        public Vector3 Target;
        public Vector3 Residual;
        public bool HasTarget;
    }

    public ConfinerVolumeSet VolumeSet => _volumeSet;

    /// <summary>Changes the confined space; the camera glides into the new one.</summary>
    public void SetVolumeSet(ConfinerVolumeSet volumeSet) => _volumeSet = volumeSet;

    public override float GetMaxDampTime() => _transitionDamping;

    public override void OnTargetObjectWarped(CinemachineVirtualCameraBase vcam, Transform target, Vector3 positionDelta)
    {
        base.OnTargetObjectWarped(vcam, target, positionDelta);
        GetExtraState<VcamExtraState>(vcam).HasTarget = false;
    }

    protected override void PostPipelineStageCallback(
        CinemachineVirtualCameraBase vcam, CinemachineCore.Stage stage, ref CameraState state, float deltaTime)
    {
        if (stage != CinemachineCore.Stage.Body) return;

        VcamExtraState extra = GetExtraState<VcamExtraState>(vcam);
        if (_volumeSet == null)
        {
            extra.HasTarget = false;
            return;
        }

        Vector3 position = state.GetCorrectedPosition();
        Vector3 target = _volumeSet.ComputeCorrection(position);

        if (deltaTime < 0f || !extra.HasTarget)
        {
            extra.Residual = Vector3.zero;
        }
        else
        {
            extra.Residual = CameraConfinerRules.AbsorbJump(extra.Residual, extra.Target, target, _jumpThreshold);
            extra.Residual = CameraConfinerRules.DecayResidual(extra.Residual, _transitionDamping, deltaTime);
        }

        extra.Target = target;
        extra.HasTarget = true;

        Vector3 correction = target + extra.Residual;
        state.PositionCorrection += correction;

        _debugRawPosition = position;
        _debugConfinedPosition = position + correction;
    }

    private void OnDrawGizmosSelected()
    {
        if (!Application.isPlaying) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(_debugRawPosition, _debugConfinedPosition);
        Gizmos.DrawWireSphere(_debugConfinedPosition, DebugMarkerRadius);
    }
}
