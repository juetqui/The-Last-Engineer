using System.Collections.Generic;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// Drops the selected debris with physics in Edit Mode. UI only: the logic is in <see cref="PhysicsPlacementSession"/>.
/// </summary>
public class PhysicsPlacementWindow : EditorWindow
{
    private const float MinRadius = 0.1f;
    private const float MinDuration = 1f;
    private const float SkippedListMaxHeight = 160f;
    private static readonly Vector2 WindowMinSize = new Vector2(320f, 360f);
    private static readonly Color ExplosionColor = new Color(1f, 0.5f, 0.1f);

    [SerializeField] private float _maxDuration = 15f;
    [SerializeField] private bool _showExplosion;
    [SerializeField] private Vector3 _explosionCenter;
    [SerializeField] private float _explosionRadius = 5f;
    [SerializeField] private float _explosionSpeed = 6f;

    private PhysicsPlacementSession _session;
    private double _lastUpdateTime;
    private Label _summary;
    private ScrollView _skippedList;
    private Button _simulateButton, _stopButton, _restoreButton, _explodeButton;

    [MenuItem("Tools/Physics Placement")]
    public static void ShowWindow()
    {
        GetWindow<PhysicsPlacementWindow>("Physics Placement").minSize = WindowMinSize;
    }

    private void OnEnable()
    {
        _session = new PhysicsPlacementSession();
        _session.Stopped += OnSessionStopped;
        Selection.selectionChanged += RefreshSelection;
        EditorApplication.update += OnEditorUpdate;
        SceneView.duringSceneGui += OnSceneGUI;
    }

    private void OnDisable()
    {
        Selection.selectionChanged -= RefreshSelection;
        EditorApplication.update -= OnEditorUpdate;
        SceneView.duringSceneGui -= OnSceneGUI;
        _session.Stopped -= OnSessionStopped;
        _session.Dispose();
    }

    private void OnFocus() => RefreshSelection();

    private void CreateGUI()
    {
        _summary = new Label { style = { whiteSpace = WhiteSpace.Normal } };
        _skippedList = new ScrollView { style = { maxHeight = SkippedListMaxHeight } };
        rootVisualElement.Add(_summary);
        rootVisualElement.Add(_skippedList);

        var duration = new FloatField("Tiempo máximo (s)") { value = _maxDuration };
        duration.RegisterValueChangedCallback(e => _maxDuration = Mathf.Max(MinDuration, e.newValue));
        rootVisualElement.Add(duration);

        _simulateButton = AddButton(rootVisualElement, "Simular", () => StartSimulation());
        _stopButton = AddButton(rootVisualElement, "Detener", () => _session.Stop());
        _restoreButton = AddButton(rootVisualElement, "Restaurar", Restore);

        CreateExplosionGUI();
        RefreshSelection();
    }

    private void CreateExplosionGUI()
    {
        var foldout = new Foldout { text = "Explosión", value = _showExplosion };
        foldout.RegisterValueChangedCallback(e =>
        {
            if (e.target != foldout) return;
            _showExplosion = e.newValue;
            if (_showExplosion) CenterExplosionOnSelection();
            SceneView.RepaintAll();
        });

        var radius = new FloatField("Radio") { value = _explosionRadius };
        radius.RegisterValueChangedCallback(e =>
        {
            _explosionRadius = Mathf.Max(MinRadius, e.newValue);
            SceneView.RepaintAll();
        });

        var speed = new FloatField("Fuerza (m/s)") { value = _explosionSpeed };
        speed.RegisterValueChangedCallback(e => _explosionSpeed = Mathf.Max(0f, e.newValue));

        foldout.Add(radius);
        foldout.Add(speed);
        AddButton(foldout, "Centrar en la selección", CenterExplosionOnSelection);
        _explodeButton = AddButton(foldout, "Explotar", Explode);
        rootVisualElement.Add(foldout);
    }

    private static Button AddButton(VisualElement parent, string text, System.Action onClick)
    {
        var button = new Button(onClick) { text = text };
        parent.Add(button);
        return button;
    }

    private bool StartSimulation()
    {
        _lastUpdateTime = EditorApplication.timeSinceStartup;
        bool started = _session.Start(Selection.gameObjects, _maxDuration);
        RefreshButtons();
        return started;
    }

    private void Explode()
    {
        if (!_session.IsRunning && !StartSimulation()) return;
        _session.Explode(_explosionCenter, _explosionRadius, _explosionSpeed);
    }

    private void Restore()
    {
        _session.Restore();
        SceneView.RepaintAll();
    }

    private void OnSessionStopped()
    {
        RefreshSelection();
        SceneView.RepaintAll();
    }

    private void OnEditorUpdate()
    {
        if (!_session.IsRunning) return;

        double now = EditorApplication.timeSinceStartup;
        _session.Advance((float)(now - _lastUpdateTime));
        _lastUpdateTime = now;
        SceneView.RepaintAll();
    }

    private void OnSceneGUI(SceneView sceneView)
    {
        if (!_showExplosion) return;

        _explosionCenter = Handles.PositionHandle(_explosionCenter, Quaternion.identity);
        using (new Handles.DrawingScope(ExplosionColor))
        {
            Handles.DrawWireDisc(_explosionCenter, Vector3.up, _explosionRadius);
            Handles.DrawWireDisc(_explosionCenter, Vector3.right, _explosionRadius);
            Handles.DrawWireDisc(_explosionCenter, Vector3.forward, _explosionRadius);
        }
    }

    private void CenterExplosionOnSelection()
    {
        List<GameObject> pieces = PhysicsPlacementSession.Scan(Selection.gameObjects).Pieces;
        if (pieces.Count == 0) return;

        var bounds = new Bounds(pieces[0].transform.position, Vector3.zero);
        foreach (GameObject piece in pieces) bounds.Encapsulate(piece.transform.position);
        _explosionCenter = bounds.center;
        SceneView.RepaintAll();
    }

    private void RefreshSelection()
    {
        if (_summary == null) return; // The selection can change before CreateGUI runs.

        PhysicsPlacementSession.ScanResult scan = PhysicsPlacementSession.Scan(Selection.gameObjects);
        _summary.text = scan.Pieces.Count + scan.Skipped.Count == 0
            ? "Seleccioná escombros de la escena, o su objeto padre."
            : $"Piezas a simular: {scan.Pieces.Count} · Omitidas: {scan.Skipped.Count}";

        _skippedList.Clear();
        foreach (PhysicsPlacementSession.SkippedPiece skipped in scan.Skipped)
        {
            GameObject target = skipped.GameObject;
            AddButton(_skippedList, $"{target.name}: {Describe(skipped.Reason)}", () => EditorGUIUtility.PingObject(target));
        }

        RefreshButtons(scan.Pieces.Count > 0);
    }

    private void RefreshButtons(bool hasPieces = true)
    {
        bool running = _session.IsRunning;
        _simulateButton.SetEnabled(!running && hasPieces);
        _stopButton.SetEnabled(running);
        _restoreButton.SetEnabled(_session.CanRestore);
        _explodeButton.SetEnabled(running || hasPieces);
    }

    private static string Describe(PhysicsPlacementSession.SkipReason reason)
    {
        return reason == PhysicsPlacementSession.SkipReason.NoCollider
            ? "sin collider"
            : "MeshCollider no convexo";
    }
}
