using System;
using System.Collections;
using UnityEngine;

public class PlayerNodeHandler : MonoBehaviour
{
    public static PlayerNodeHandler Instance = null;

    [SerializeField] private Transform _attachPos;
    [SerializeField] private Transform _dropPos;

    [Header("DROP PLACEMENT")]
    [Tooltip("Distance the dropped node moves back toward the player per attempt while its spot is occupied.")]
    [SerializeField] private float _dropStep = 0.1f;
    [Tooltip("Shrinks the checked radius so a node merely touching a wall still counts as free.")]
    [SerializeField] private float _dropSkin = 0.02f;
    [Tooltip("Lifts the bottom of the checked capsule so the floor and small steps don't block the drop.")]
    [SerializeField] private float _dropFloorClearance = 0.2f;

    private const string NodesLayerName = "Nodes";
    private const int DropOverlapBufferSize = 16;
    private readonly Collider[] _dropOverlapBuffer = new Collider[DropOverlapBufferSize];
    private int _dropBlockMask;

    private PlayerView _view;
    private NodeController _node;
    private Coroutine _corruptionRoutine;
    private Vector3 _absorbedPos;

    #region GETTERS
    public NodeController CurrentNode => _node;
    // Derivado del nodo en mano: no hay copia local que pueda quedar desincronizada.
    public GlitchState CurrentLevel => _node != null ? _node.Level : GlitchState.Clean;
    public GlitchComponent CurrentGlitch => _node != null ? _node.Glitch : null;
    public bool HasNode => _node != null;
    public bool IsCorrupted { get; private set; }
    public Transform AttachTransform { get; private set; }
    public Vector3 AttachPos { get; private set; }
    public Vector3 DropPosition => _dropPos.position;
    #endregion

    public Action<bool, GlitchState> OnNodeGrabbed;
    public Action<bool> OnAbsorbCorruption;
    // Reemplaza a OnGlitchChange: avisa que cambio el nivel del nodo en mano, sin decir por que.
    public Action OnNodeLevelChanged;

    private void Awake()
    {
        if (Instance == null) Instance = this;

        AttachTransform = _attachPos;
        AttachPos = _attachPos.localPosition;

        // Every solid layer blocks a drop except other nodes: dropping next to one is fine.
        _dropBlockMask = Physics.DefaultRaycastLayers;
        int nodesLayer = LayerMask.NameToLayer(NodesLayerName);
        if (nodesLayer >= 0) _dropBlockMask &= ~(1 << nodesLayer);
    }

    public void Pick(NodeController node)
    {
        if (_node != null || node == null) return;

        _node = node;

        _view = PlayerController.Instance.View;

        _view.GrabNode(true, node.CurrentColor);
        _view.PlayNodePS(node.Level);
        _node.OnUpdatedNodeType += OnNodeTypeUpdated;

        OnNodeGrabbed?.Invoke(true, CurrentLevel);
    }

    public void Release(bool isDropping = false)
    {
        if (_node == null) return;

        _node.OnUpdatedNodeType -= OnNodeTypeUpdated;

        if (isDropping)
            _node.Attach(ResolveDropPosition());

        ResetNode();
    }

    private Vector3 ResolveDropPosition()
    {
        Vector3 dropPos = _dropPos.position;

        if (_node.Collider is not CapsuleCollider capsule)
        {
            Debug.LogWarning($"[PlayerNodeHandler] {_node.name} has no CapsuleCollider; dropped without an overlap check.", _node);
            return dropPos;
        }

        return NodeDropPlacement.Resolve(capsule, dropPos, transform.position, _dropBlockMask, transform,
            _dropStep, _dropSkin, _dropFloorClearance, _dropOverlapBuffer);
    }

    private void ResetNode()
    {
        _node = null;
        _view.GrabNode(false, Color.black);
        OnNodeGrabbed?.Invoke(false, CurrentLevel);
    }

    private void OnNodeTypeUpdated(GlitchState type)
    {
        if (_corruptionRoutine != null && type != GlitchState.Glitched)
        {
            StopCoroutine(_corruptionRoutine);
            _corruptionRoutine = null;
            OnAbsorbCorruption?.Invoke(false);
            _view.UpdatePlayerMaterials(false);
            IsCorrupted = false;
        }

        _view.GrabNode(true, _node.CurrentColor);
        _view.PlayNodePS(type);
        OnNodeGrabbed?.Invoke(true, type);
        OnNodeLevelChanged?.Invoke();
    }

    public void BeginCorruption(Transform playerTransform, Action<Vector3> setPlayerPos)
    {
        if (_corruptionRoutine != null) return;
        _corruptionRoutine = StartCoroutine(StartCorruption(playerTransform, setPlayerPos));
    }

    private IEnumerator StartCorruption(Transform tr, Action<Vector3> setPlayerPos)
    {
        OnAbsorbCorruption?.Invoke(true);
        IsCorrupted = true;
        _absorbedPos = tr.position;
        _view.UpdatePlayerMaterials(true);

        yield return new WaitForSeconds(5f);

        OnAbsorbCorruption?.Invoke(false);
        _view.UpdatePlayerMaterials(false);
        setPlayerPos?.Invoke(_absorbedPos);
        IsCorrupted = false;
        _corruptionRoutine = null;
    }
}
