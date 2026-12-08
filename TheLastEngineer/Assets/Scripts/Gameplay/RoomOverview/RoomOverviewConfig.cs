using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Room Overview Mode settings for one room: the room's volume (also how the mode finds the room
/// the player is in), the overview camera's framing and lens, the transition and what to hide
/// while overviewing. Place one per room; the scene's <see cref="RoomOverviewController"/> picks
/// the one whose volume contains the player when the toggle is pressed.
/// </summary>
[DisallowMultipleComponent]
public class RoomOverviewConfig : MonoBehaviour
{
    public enum Projection
    {
        Perspective,
        Orthographic,
    }

    private const float DefaultPitch = 75f;
    private const float DefaultHeight = 25f;
    private const float DefaultPadding = 1.1f;
    private const float DefaultFieldOfView = 40f;
    private const float DefaultOrthographicSize = 12f;
    private const float DefaultTransitionDuration = 1f;
    private const float DefaultPreviewAspect = 16f / 9f;
    // Distance the orthographic camera keeps in front of the room's nearest point.
    private const float OrthographicClearance = 2f;
    private const float GizmoFocusRadius = 0.4f;
    private const float GizmoCameraRadius = 0.6f;
    private const float GizmoNearClip = 0.3f;

    private static readonly Color VolumeColor = new Color(0.2f, 0.8f, 1f, 0.6f);
    private static readonly Color UnavailableVolumeColor = new Color(0.6f, 0.6f, 0.6f, 0.35f);
    private static readonly Color CameraColor = new Color(1f, 0.85f, 0.2f, 1f);
    private static readonly Color FocusColor = new Color(1f, 0.3f, 0.3f, 1f);

    // Every enabled config. A plain registry, not a singleton: the controller queries it only when
    // the toggle is pressed, so no per-frame search and no manual wiring per room.
    private static readonly List<RoomOverviewConfig> Registered = new List<RoomOverviewConfig>();

    [Tooltip("Disable to keep the overview off in this room (the toggle does nothing here).")]
    [SerializeField] private bool _overviewAvailable = true;

    // The room volume is the union of the RoomOverviewBox children (up to MaxRoomBoxes). These two
    // fields are the single box rooms had before that, used only while the room has no box child.
    [Header("Room volume (single box, used only without RoomOverviewBox children)")]
    [Tooltip("Center of the room box, relative to this transform. Ignored once the room has RoomOverviewBox children: add those for shapes a single box can't cover (context menu: Convert Room Box To Child).")]
    [SerializeField] private Vector3 _roomCenter = Vector3.zero;
    [Tooltip("Size of the room box in this transform's local units (it follows its rotation and scale). Ignored once the room has RoomOverviewBox children.")]
    [SerializeField] private Vector3 _roomSize = new Vector3(20f, 6f, 20f);

    [Header("Framing")]
    [Tooltip("Optional. Point the camera looks at. Empty = room box center.")]
    [SerializeField] private Transform _focusPoint;
    [Tooltip("World-space offset added to the focus point.")]
    [SerializeField] private Vector3 _focusOffset = Vector3.zero;
    [Tooltip("Degrees below the horizon. 90 = straight top-down; a bit less (70-85) keeps walls and heights readable.")]
    [SerializeField, Range(RoomOverviewFramingRules.MinPitch, RoomOverviewFramingRules.MaxPitch)] private float _pitch = DefaultPitch;
    [Tooltip("Rotation around the vertical axis, in degrees.")]
    [SerializeField] private float _yaw = 0f;
    [Tooltip("Add this transform's Y rotation to the yaw, so the view turns with the room.")]
    [SerializeField] private bool _yawRelativeToRoom = true;
    [Tooltip("Move the camera back just enough to show the whole room box. Off = use Height.")]
    [SerializeField] private bool _autoFitDistance = true;
    [Tooltip("Camera height above the focus point, used when Auto Fit Distance is off.")]
    [SerializeField, Min(0f)] private float _height = DefaultHeight;
    [Tooltip("Extra margin around the room when auto-fitting (1 = tight).")]
    [SerializeField, Range(RoomOverviewFramingRules.MinPadding, 2f)] private float _padding = DefaultPadding;

    [Header("Camera anchor (optional)")]
    [Tooltip("Optional empty GameObject: when set, the camera takes its exact position and rotation, and Framing is ignored (the lens settings still apply).")]
    [SerializeField] private Transform _cameraAnchor;

    [Header("Lens")]
    [Tooltip("Perspective blends smoothly with the gameplay camera. Orthographic needs 'Lens Mode Override' enabled on the CinemachineBrain, and the projection switches at the middle of the blend.")]
    [SerializeField] private Projection _projection = Projection.Perspective;
    [Tooltip("Vertical field of view (perspective). A narrow one (30-45) flattens the view, closer to orthographic.")]
    [SerializeField, Range(RoomOverviewFramingRules.MinFieldOfView, 120f)] private float _fieldOfView = DefaultFieldOfView;
    [Tooltip("Fit the orthographic size to the room box. Off = use Orthographic Size.")]
    [SerializeField] private bool _autoFitOrthographicSize = true;
    [SerializeField, Min(0.1f)] private float _orthographicSize = DefaultOrthographicSize;

    [Header("Transition")]
    [SerializeField, Min(0f)] private float _enterDuration = DefaultTransitionDuration;
    [SerializeField, Min(0f)] private float _exitDuration = DefaultTransitionDuration;
    [Tooltip("Blend curve, 0-1 in both axes. Used for entering and exiting.")]
    [SerializeField] private AnimationCurve _blendCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    [Header("Occlusion")]
    [Tooltip("Renderers (ceilings, upper floors, beams) hidden while overviewing. They keep casting shadows, so the room's lighting doesn't change; nothing is modified permanently.")]
    [SerializeField] private Renderer[] _hiddenDuringOverview = new Renderer[0];

    [Header("Outside the room")]
    [Tooltip("Hide everything outside the room box while overviewing: shaders with the floor dither node fade it out pixel by pixel, other objects entirely outside the box are hidden whole. It keeps casting shadows.")]
    [SerializeField] private bool _hideOutsideRoom = true;
    [Tooltip("Extra margin around the room box that stays visible (walls on the edge, for example).")]
    [SerializeField, Min(0f)] private float _outsideMargin = 0f;

    [Header("Editor preview")]
    [Tooltip("Aspect ratio the gizmos use to preview the framing (the game uses the real screen's).")]
    [SerializeField, Min(0.1f)] private float _previewAspect = DefaultPreviewAspect;

    // Reused buffers: the boxes are collected on a toggle press or in the Editor, never per frame.
    private readonly List<OrientedBox> _boxes = new List<OrientedBox>(RoomOverviewFramingRules.MaxRoomBoxes);
    private readonly List<RoomOverviewBox> _boxComponents = new List<RoomOverviewBox>();

    public bool IsAvailable => _overviewAvailable && isActiveAndEnabled && HasValidVolume && _blendCurve != null;
    public float EnterDuration => _enterDuration;
    public float ExitDuration => _exitDuration;
    public AnimationCurve BlendCurve => _blendCurve;
    public IReadOnlyList<Renderer> HiddenDuringOverview => _hiddenDuringOverview;
    public bool HideOutsideRoom => _hideOutsideRoom;

    private bool HasValidVolume => CollectBoxes().Count > 0;

    private Vector3 FocusPosition => (_focusPoint != null ? _focusPoint.position : VolumeCenter) + _focusOffset;
    private Vector3 VolumeCenter => RoomOverviewFramingRules.UnionWorldBounds(CollectBoxes()).center;

    // With domain reload off in Enter Play Mode Options the static list would survive between runs.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ClearRegistry() => Registered.Clear();

    private void OnEnable() => Registered.Add(this);

    private void OnDisable() => Registered.Remove(this);

    /// <summary>
    /// Room whose volume contains <paramref name="point"/>; with nested or overlapping rooms, the
    /// smallest one (summed box volume). Null if none. Availability is not checked here: a room with
    /// the overview off still wins, so it can't fall through to a bigger room around it.
    /// </summary>
    public static RoomOverviewConfig FindRoomAt(Vector3 point)
    {
        RoomOverviewConfig best = null;
        float bestVolume = float.MaxValue;

        for (int i = 0; i < Registered.Count; i++)
        {
            RoomOverviewConfig room = Registered[i];
            if (room == null) continue;

            List<OrientedBox> boxes = room.CollectBoxes();
            if (boxes.Count == 0 || !RoomOverviewFramingRules.UnionContains(boxes, point)) continue;

            float volume = RoomOverviewFramingRules.UnionVolume(boxes);
            if (volume >= bestVolume) continue;

            best = room;
            bestVolume = volume;
        }
        return best;
    }

    public bool Contains(Vector3 point)
    {
        return RoomOverviewFramingRules.UnionContains(CollectBoxes(), point);
    }

    /// <summary>
    /// The visible area while overviewing, one entry per box with the outside margin added: the
    /// world → unit box ([-0.5, 0.5] per axis) matrix and the world axis-aligned bounds. Both lists
    /// are cleared first.
    /// </summary>
    public void GetVisibleArea(List<Matrix4x4> worldToUnitBoxes, List<Bounds> worldBounds)
    {
        worldToUnitBoxes.Clear();
        worldBounds.Clear();

        List<OrientedBox> boxes = CollectBoxes();
        float grow = 2f * _outsideMargin;
        for (int i = 0; i < boxes.Count; i++)
        {
            OrientedBox box = boxes[i];
            Vector3 size = box.Size + new Vector3(grow, grow, grow);
            worldToUnitBoxes.Add(Matrix4x4.TRS(box.Center, box.Rotation, size).inverse);
            worldBounds.Add(RoomOverviewFramingRules.BoxWorldBounds(box.Center, box.Rotation, size));
        }
    }

    /// <summary>Overview camera pose and lens for this room on a screen of <paramref name="aspect"/>.</summary>
    public RoomOverviewShot ComputeShot(float aspect)
    {
        bool orthographic = _projection == Projection.Orthographic;
        List<OrientedBox> boxes = CollectBoxes();

        Vector3 position;
        Quaternion rotation;
        if (_cameraAnchor != null)
        {
            position = _cameraAnchor.position;
            rotation = _cameraAnchor.rotation;
        }
        else
        {
            float yaw = _yawRelativeToRoom ? _yaw + transform.eulerAngles.y : _yaw;
            rotation = RoomOverviewFramingRules.Orientation(_pitch, yaw);

            Vector3 focus = FocusPosition;
            float distance;
            if (!_autoFitDistance)
                distance = RoomOverviewFramingRules.DistanceForHeight(_height, _pitch);
            else if (orthographic)
                distance = RoomOverviewFramingRules.FitOrthographicDistance(focus, rotation, boxes, OrthographicClearance);
            else
                distance = RoomOverviewFramingRules.FitPerspectiveDistance(focus, rotation, boxes, _fieldOfView, aspect, _padding);

            position = RoomOverviewFramingRules.PositionFor(focus, rotation, distance);
        }

        float orthographicSize = orthographic && _autoFitOrthographicSize
            ? RoomOverviewFramingRules.FitOrthographicSize(position, rotation, boxes, aspect, _padding)
            : _orthographicSize;

        return new RoomOverviewShot
        {
            Position = position,
            Rotation = rotation,
            Orthographic = orthographic,
            FieldOfView = _fieldOfView,
            OrthographicSize = orthographicSize,
        };
    }

    /// <summary>
    /// The room's valid boxes in world space: its RoomOverviewBox children (boxes of a nested room
    /// belong to that room; past <see cref="RoomOverviewFramingRules.MaxRoomBoxes"/> they are
    /// ignored), or the single legacy box while it has none. Recomputed on each call (cheap, and
    /// never per frame), so moved or added boxes are always current.
    /// </summary>
    private List<OrientedBox> CollectBoxes()
    {
        _boxes.Clear();
        int ownBoxes = CollectOwnBoxComponents();

        if (ownBoxes == 0)
        {
            var legacy = new OrientedBox(transform.TransformPoint(_roomCenter), transform.rotation, AbsScaled(_roomSize));
            if (legacy.IsValid) _boxes.Add(legacy);
            return _boxes;
        }

        for (int i = 0; i < _boxComponents.Count && _boxes.Count < RoomOverviewFramingRules.MaxRoomBoxes; i++)
        {
            OrientedBox box = _boxComponents[i].WorldBox;
            if (box.IsValid) _boxes.Add(box);
        }
        return _boxes;
    }

    // Active RoomOverviewBox components that belong to this room (not to a nested config). Returns their count.
    private int CollectOwnBoxComponents()
    {
        GetComponentsInChildren(false, _boxComponents);
        for (int i = _boxComponents.Count - 1; i >= 0; i--)
        {
            if (_boxComponents[i].GetComponentInParent<RoomOverviewConfig>() != this)
                _boxComponents.RemoveAt(i);
        }
        return _boxComponents.Count;
    }

    private Vector3 AbsScaled(Vector3 localSize)
    {
        Vector3 size = Vector3.Scale(localSize, transform.lossyScale);
        return new Vector3(Mathf.Abs(size.x), Mathf.Abs(size.y), Mathf.Abs(size.z));
    }

    private void OnValidate()
    {
        int ownBoxes = CollectOwnBoxComponents();
        if (ownBoxes > RoomOverviewFramingRules.MaxRoomBoxes)
            Debug.LogWarning($"[{nameof(RoomOverviewConfig)}] '{name}': {ownBoxes} room boxes; only the first {RoomOverviewFramingRules.MaxRoomBoxes} are used.", this);
        if (!HasValidVolume)
            Debug.LogWarning($"[{nameof(RoomOverviewConfig)}] '{name}': the room has no box with a positive size on every axis, so the overview stays off here.", this);
        // The controller moves the overview camera to each room's shot: a config on that camera (or
        // under it) would drag its own room box along and stop containing the player.
        if (GetComponentInParent<Unity.Cinemachine.CinemachineVirtualCameraBase>() != null)
            Debug.LogWarning($"[{nameof(RoomOverviewConfig)}] '{name}': put this on an empty GameObject in the room, not on a Cinemachine camera.", this);
        if (_blendCurve == null || _blendCurve.length == 0)
            _blendCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
    }

#if UNITY_EDITOR
    // Moves the single legacy box to a RoomOverviewBox child, so more boxes can be added next to it.
    [ContextMenu("Convert Room Box To Child")]
    private void ConvertRoomBoxToChild()
    {
        if (CollectOwnBoxComponents() > 0)
        {
            Debug.LogWarning($"[{nameof(RoomOverviewConfig)}] '{name}': the room already uses RoomOverviewBox children; nothing to convert.", this);
            return;
        }

        var child = new GameObject("RoomBox");
        UnityEditor.Undo.RegisterCreatedObjectUndo(child, "Convert Room Box To Child");
        child.transform.SetParent(transform, false);
        child.AddComponent<RoomOverviewBox>().SetLocalBox(_roomCenter, _roomSize);
    }
#endif

    #region GIZMOS
    // Always visible: the room boxes, so rooms can be laid out without selecting them.
    private void OnDrawGizmos()
    {
        List<OrientedBox> boxes = CollectBoxes();
        Gizmos.color = _overviewAvailable && boxes.Count > 0 ? VolumeColor : UnavailableVolumeColor;
        for (int i = 0; i < boxes.Count; i++)
        {
            Gizmos.matrix = Matrix4x4.TRS(boxes[i].Center, boxes[i].Rotation, Vector3.one);
            Gizmos.DrawWireCube(Vector3.zero, boxes[i].Size);
        }
        Gizmos.matrix = Matrix4x4.identity;
    }

    // Selected: where the camera goes, where it looks and what it covers.
    private void OnDrawGizmosSelected()
    {
        if (!HasValidVolume) return;

        Bounds volume = RoomOverviewFramingRules.UnionWorldBounds(CollectBoxes());
        RoomOverviewShot shot = ComputeShot(_previewAspect);
        Vector3 forward = shot.Rotation * Vector3.forward;
        Vector3 focus = _cameraAnchor != null ? ProjectOnView(shot.Position, forward, volume.center) : FocusPosition;
        float depth = Vector3.Distance(shot.Position, focus) + volume.size.magnitude * 0.5f;

        Gizmos.color = FocusColor;
        Gizmos.DrawWireSphere(focus, GizmoFocusRadius);

        Gizmos.color = CameraColor;
        Gizmos.DrawSphere(shot.Position, GizmoCameraRadius);
        Gizmos.DrawLine(shot.Position, focus);

        Gizmos.matrix = Matrix4x4.TRS(shot.Position, shot.Rotation, Vector3.one);
        if (shot.Orthographic)
        {
            Vector3 extent = new Vector3(shot.OrthographicSize * 2f * _previewAspect, shot.OrthographicSize * 2f, depth);
            Gizmos.DrawWireCube(new Vector3(0f, 0f, depth * 0.5f), extent);
        }
        else
        {
            Gizmos.DrawFrustum(Vector3.zero, shot.FieldOfView, depth, GizmoNearClip, _previewAspect);
        }
        Gizmos.matrix = Matrix4x4.identity;
    }

    // Point on the view axis nearest to the room center: the anchor's look-at for the gizmo.
    private static Vector3 ProjectOnView(Vector3 origin, Vector3 forward, Vector3 point)
    {
        return origin + forward * Mathf.Max(0f, Vector3.Dot(point - origin, forward));
    }
    #endregion
}
