using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Simulates the selected scene objects in Edit Mode and leaves them where they settle.
/// Rigidbodies are only added while it runs; every other body in the scene is frozen meanwhile.
/// </summary>
public sealed class PhysicsPlacementSession : IDisposable
{
    public enum SkipReason
    {
        NoCollider,
        NonConvexMeshCollider
    }

    public readonly struct SkippedPiece
    {
        public readonly GameObject GameObject;
        public readonly SkipReason Reason;

        public SkippedPiece(GameObject gameObject, SkipReason reason)
        {
            GameObject = gameObject;
            Reason = reason;
        }
    }

    public sealed class ScanResult
    {
        public readonly List<GameObject> Pieces = new List<GameObject>();
        public readonly List<SkippedPiece> Skipped = new List<SkippedPiece>();
    }

    private struct Pose
    {
        public Transform Transform;
        public Vector3 LocalPosition;
        public Quaternion LocalRotation;
    }

    private struct BodyState
    {
        public Rigidbody Body;
        public bool IsKinematic;
        public bool UseGravity;
        public RigidbodyConstraints Constraints;
        public CollisionDetectionMode CollisionDetection;
    }

    private const string UndoName = "Physics Placement";
    private const int MaxStepsPerAdvance = 5;
    // Overlapping pieces (a fractured wall, for instance) separate gently instead of bursting apart.
    private const float MaxDepenetrationSpeed = 1f;
    private const float ExplosionUpwardsModifier = 0.5f;

    private readonly List<Rigidbody> _bodies = new List<Rigidbody>();
    private readonly List<Rigidbody> _addedBodies = new List<Rigidbody>();
    private readonly List<BodyState> _changedBodies = new List<BodyState>();
    private List<Pose> _initialPoses = new List<Pose>();
    private SimulationMode _previousSimulationMode;
    private float _maxDuration;
    private float _elapsed;
    private float _pendingTime;

    /// <summary>Raised whenever a simulation ends, whatever ended it.</summary>
    public event Action Stopped;

    public bool IsRunning { get; private set; }
    public bool CanRestore => _initialPoses.Count > 0;

    /// <summary>Splits the selection into independent pieces and reports the ones that can't be simulated.</summary>
    public static ScanResult Scan(IEnumerable<GameObject> selection)
    {
        var result = new ScanResult();
        var pieces = new HashSet<Transform>();
        var orderedPieces = new List<Transform>();
        var meshes = new List<Transform>();
        var visited = new HashSet<Transform>();

        foreach (GameObject root in selection)
        {
            if (!IsSceneObject(root)) continue;

            foreach (Transform transform in root.GetComponentsInChildren<Transform>())
            {
                if (!visited.Add(transform)) continue;

                if (HasSolidCollider(transform))
                {
                    Transform piece = GetPieceRoot(transform);
                    if (pieces.Add(piece)) orderedPieces.Add(piece);
                }

                if (transform.TryGetComponent(out MeshRenderer _)) meshes.Add(transform);
            }
        }

        foreach (Transform piece in orderedPieces)
        {
            if (HasNonConvexCollider(piece))
                result.Skipped.Add(new SkippedPiece(piece.gameObject, SkipReason.NonConvexMeshCollider));
            else
                result.Pieces.Add(piece.gameObject);
        }

        var reported = new HashSet<Transform>();
        foreach (Transform mesh in meshes)
        {
            Transform piece = GetPieceRoot(mesh);
            if (pieces.Contains(piece) || IsVisualOfAncestorPiece(piece, pieces)) continue;
            if (reported.Add(piece)) result.Skipped.Add(new SkippedPiece(piece.gameObject, SkipReason.NoCollider));
        }

        return result;
    }

    /// <summary>Starts simulating the valid pieces of the selection. Returns false if there are none.</summary>
    public bool Start(IEnumerable<GameObject> selection, float maxDuration)
    {
        if (IsRunning || EditorApplication.isPlayingOrWillChangePlaymode) return false;

        List<GameObject> pieces = Scan(selection).Pieces;
        if (pieces.Count == 0) return false;

        _maxDuration = maxDuration;
        _elapsed = 0f;
        _pendingTime = 0f;
        _initialPoses = pieces.Select(piece => CapturePose(piece.transform)).ToList();
        _previousSimulationMode = Physics.simulationMode;
        IsRunning = true;
        SubscribeToInterruptions();

        foreach (GameObject piece in pieces) _bodies.Add(PrepareBody(piece));
        FreezeOtherBodies();
        Physics.simulationMode = SimulationMode.Script;
        return true;
    }

    /// <summary>Advances the simulation; stops by itself once everything sleeps or time runs out.</summary>
    public void Advance(float deltaTime)
    {
        if (!IsRunning) return;

        float step = Time.fixedDeltaTime;
        _pendingTime = Mathf.Min(_pendingTime + deltaTime, step * MaxStepsPerAdvance);

        while (_pendingTime >= step)
        {
            Physics.Simulate(step);
            _pendingTime -= step;
            _elapsed += step;

            if (_elapsed < _maxDuration && !AllBodiesAsleep()) continue;

            Stop();
            return;
        }
    }

    /// <summary>Pushes every simulated piece within the radius, regardless of its mass.</summary>
    public void Explode(Vector3 center, float radius, float speed)
    {
        if (!IsRunning) return;

        _elapsed = 0f;
        foreach (Rigidbody body in _bodies)
        {
            if (body != null)
                body.AddExplosionForce(speed, center, radius, ExplosionUpwardsModifier, ForceMode.VelocityChange);
        }
    }

    /// <summary>Ends the simulation keeping the pieces where they are, as a single Undo step.</summary>
    public void Stop()
    {
        if (!IsRunning) return;

        List<Pose> finalPoses = CaptureCurrentPoses();
        EndSimulation();

        // Undo has to see the initial state first: physics moved the transforms behind its back.
        ApplyPoses(_initialPoses);
        ApplyPosesWithUndo(finalPoses);
        Stopped?.Invoke();
    }

    /// <summary>Returns the pieces to where they were before the last simulation.</summary>
    public void Restore()
    {
        if (IsRunning)
        {
            EndSimulation();
            ApplyPoses(_initialPoses);
            Stopped?.Invoke();
            return;
        }

        ApplyPosesWithUndo(_initialPoses);
    }

    public void Dispose() => Stop();

    private static bool IsSceneObject(GameObject gameObject)
    {
        // Prefab Mode uses its own physics scene, with nothing to fall on.
        return gameObject != null && gameObject.scene.IsValid()
            && !EditorSceneManager.IsPreviewScene(gameObject.scene);
    }

    private static bool IsSolid(Collider collider) => collider.enabled && !collider.isTrigger;

    private static bool HasSolidCollider(Transform transform) => transform.GetComponents<Collider>().Any(IsSolid);

    private static bool HasNonConvexCollider(Transform piece)
    {
        return piece.GetComponentsInChildren<MeshCollider>().Any(collider => IsSolid(collider) && !collider.convex);
    }

    // All LODs of an object move together, and a collider on a helper child belongs to the mesh above it.
    private static Transform GetPieceRoot(Transform transform)
    {
        LODGroup lodGroup = transform.GetComponentInParent<LODGroup>();
        if (lodGroup != null) return lodGroup.transform;

        MeshRenderer renderer = transform.GetComponentInParent<MeshRenderer>();
        return renderer != null ? renderer.transform : transform;
    }

    // A mesh without collider under an invisible collider object is just that object's visual.
    private static bool IsVisualOfAncestorPiece(Transform mesh, HashSet<Transform> pieces)
    {
        for (Transform parent = mesh.parent; parent != null; parent = parent.parent)
        {
            if (pieces.Contains(parent)) return !parent.TryGetComponent(out MeshRenderer _);
        }

        return false;
    }

    private Rigidbody PrepareBody(GameObject piece)
    {
        if (piece.TryGetComponent(out Rigidbody body))
        {
            RememberState(body);
        }
        else
        {
            body = piece.AddComponent<Rigidbody>();
            body.maxDepenetrationVelocity = MaxDepenetrationSpeed;
            _addedBodies.Add(body);
        }

        body.isKinematic = false;
        body.useGravity = true;
        body.constraints = RigidbodyConstraints.None;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        body.WakeUp();
        return body;
    }

    private void FreezeOtherBodies()
    {
        var simulated = new HashSet<Rigidbody>(_bodies);
        foreach (Rigidbody body in UnityEngine.Object.FindObjectsByType<Rigidbody>(FindObjectsSortMode.None))
        {
            if (body.isKinematic || simulated.Contains(body)) continue;

            RememberState(body);
            body.isKinematic = true;
        }
    }

    private void RememberState(Rigidbody body)
    {
        _changedBodies.Add(new BodyState
        {
            Body = body,
            IsKinematic = body.isKinematic,
            UseGravity = body.useGravity,
            Constraints = body.constraints,
            CollisionDetection = body.collisionDetectionMode
        });
    }

    private bool AllBodiesAsleep() => _bodies.All(body => body == null || body.IsSleeping());

    private void EndSimulation()
    {
        IsRunning = false;
        UnsubscribeFromInterruptions();
        Physics.simulationMode = _previousSimulationMode;

        foreach (Rigidbody body in _addedBodies)
        {
            if (body != null) UnityEngine.Object.DestroyImmediate(body);
        }

        foreach (BodyState state in _changedBodies)
        {
            if (state.Body == null) continue;

            state.Body.collisionDetectionMode = state.CollisionDetection;
            state.Body.constraints = state.Constraints;
            state.Body.useGravity = state.UseGravity;
            state.Body.isKinematic = state.IsKinematic;
        }

        _bodies.Clear();
        _addedBodies.Clear();
        _changedBodies.Clear();
    }

    private static Pose CapturePose(Transform transform)
    {
        return new Pose
        {
            Transform = transform,
            LocalPosition = transform.localPosition,
            LocalRotation = transform.localRotation
        };
    }

    private List<Pose> CaptureCurrentPoses()
    {
        return _initialPoses.Where(pose => pose.Transform != null)
            .Select(pose => CapturePose(pose.Transform))
            .ToList();
    }

    private static void ApplyPoses(List<Pose> poses)
    {
        foreach (Pose pose in poses)
        {
            if (pose.Transform != null)
                pose.Transform.SetLocalPositionAndRotation(pose.LocalPosition, pose.LocalRotation);
        }
    }

    private static void ApplyPosesWithUndo(List<Pose> poses)
    {
        UnityEngine.Object[] transforms = poses.Where(pose => pose.Transform != null)
            .Select(pose => (UnityEngine.Object)pose.Transform)
            .ToArray();
        if (transforms.Length == 0) return;

        Undo.IncrementCurrentGroup();
        Undo.RecordObjects(transforms, UndoName);
        ApplyPoses(poses);
        Undo.FlushUndoRecordObjects();
        Undo.IncrementCurrentGroup();
    }

    // Temporary Rigidbodies must never reach a saved scene, Play Mode or a domain reload.
    private void SubscribeToInterruptions()
    {
        AssemblyReloadEvents.beforeAssemblyReload += Stop;
        EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
        EditorSceneManager.sceneSaving += OnSceneSaving;
        EditorSceneManager.sceneClosing += OnSceneClosing;
    }

    private void UnsubscribeFromInterruptions()
    {
        AssemblyReloadEvents.beforeAssemblyReload -= Stop;
        EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;
        EditorSceneManager.sceneSaving -= OnSceneSaving;
        EditorSceneManager.sceneClosing -= OnSceneClosing;
    }

    private void OnPlayModeStateChanged(PlayModeStateChange change)
    {
        if (change == PlayModeStateChange.ExitingEditMode) Stop();
    }

    private void OnSceneSaving(Scene scene, string path) => Stop();

    private void OnSceneClosing(Scene scene, bool removingScene) => Stop();
}
