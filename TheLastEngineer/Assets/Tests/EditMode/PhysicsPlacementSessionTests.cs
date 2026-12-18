using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

// Physics in EditMode on purpose: the tool under test only runs in Edit Mode.
public class PhysicsPlacementSessionTests
{
    private const float StartHeight = 2f;
    private const float RestingHeight = 0.5f;
    private const float Tolerance = 0.05f;
    private const float MaxDuration = 10f;
    private const int MaxSteps = 2000;

    private readonly List<GameObject> _created = new List<GameObject>();
    private PhysicsPlacementSession _session;
    private SimulationMode _simulationMode;

    [SetUp]
    public void SetUp()
    {
        _simulationMode = Physics.simulationMode;
        _session = new PhysicsPlacementSession();
        GameObject floor = Create(PrimitiveType.Cube, new Vector3(0f, -0.5f, 0f));
        floor.transform.localScale = new Vector3(50f, 1f, 50f);
    }

    [TearDown]
    public void TearDown()
    {
        _session.Dispose();
        foreach (GameObject gameObject in _created)
            if (gameObject != null) Object.DestroyImmediate(gameObject);
        _created.Clear();
        Physics.simulationMode = _simulationMode;
    }

    [Test]
    public void Advance_PieceAboveFloor_SettlesOnFloorAndStops()
    {
        GameObject piece = CreatePiece();

        Assert.IsTrue(_session.Start(new[] { piece }, MaxDuration));
        RunUntilStopped();

        Assert.IsFalse(_session.IsRunning);
        Assert.AreEqual(RestingHeight, piece.transform.position.y, Tolerance);
    }

    [Test]
    public void Stop_AfterSimulating_RemovesBodyAndRestoresSimulationMode()
    {
        GameObject piece = CreatePiece();
        _session.Start(new[] { piece }, MaxDuration);
        Step();

        _session.Stop();

        Assert.IsFalse(piece.TryGetComponent(out Rigidbody _));
        Assert.AreEqual(_simulationMode, Physics.simulationMode);
    }

    [Test]
    public void Stop_PieceWithOwnBody_KeepsBodyWithItsSettings()
    {
        GameObject piece = CreatePiece();
        Rigidbody body = piece.AddComponent<Rigidbody>();
        body.isKinematic = true;
        body.useGravity = false;
        body.constraints = RigidbodyConstraints.FreezeRotationX;

        _session.Start(new[] { piece }, MaxDuration);
        Step();
        _session.Stop();

        Assert.Less(piece.transform.position.y, StartHeight);
        Assert.IsTrue(body.isKinematic);
        Assert.IsFalse(body.useGravity);
        Assert.AreEqual(RigidbodyConstraints.FreezeRotationX, body.constraints);
    }

    [Test]
    public void Advance_UnselectedBody_DoesNotMoveAndIsUnfrozenAfterwards()
    {
        GameObject piece = CreatePiece();
        GameObject other = Create(PrimitiveType.Cube, new Vector3(5f, StartHeight, 0f));
        Rigidbody otherBody = other.AddComponent<Rigidbody>();

        _session.Start(new[] { piece }, MaxDuration);
        RunUntilStopped();

        Assert.AreEqual(StartHeight, other.transform.position.y);
        Assert.IsFalse(otherBody.isKinematic);
    }

    [Test]
    public void Start_ParentWithSeveralPieces_EachOneFallsAlone()
    {
        GameObject parent = CreateEmpty();
        GameObject low = CreatePiece(parent.transform);
        GameObject high = CreatePiece(parent.transform);
        high.transform.position = new Vector3(5f, StartHeight * 2f, 0f);

        _session.Start(new[] { parent }, MaxDuration);
        RunUntilStopped();

        Assert.AreEqual(Vector3.zero, parent.transform.position);
        Assert.AreEqual(RestingHeight, low.transform.position.y, Tolerance);
        Assert.AreEqual(RestingHeight, high.transform.position.y, Tolerance);
    }

    [Test]
    public void Restore_AfterSettling_ReturnsToInitialPose()
    {
        GameObject piece = CreatePiece();
        _session.Start(new[] { piece }, MaxDuration);
        RunUntilStopped();

        _session.Restore();

        Assert.AreEqual(StartHeight, piece.transform.position.y);
    }

    [Test]
    public void Restore_WhileRunning_StopsAndReturnsToInitialPose()
    {
        GameObject piece = CreatePiece();
        _session.Start(new[] { piece }, MaxDuration);
        Step();

        _session.Restore();

        Assert.IsFalse(_session.IsRunning);
        Assert.IsFalse(piece.TryGetComponent(out Rigidbody _));
        Assert.AreEqual(StartHeight, piece.transform.position.y);
    }

    [Test]
    public void PerformUndo_AfterSettling_ReturnsToInitialPose()
    {
        GameObject piece = CreatePiece();
        _session.Start(new[] { piece }, MaxDuration);
        RunUntilStopped();

        Undo.PerformUndo();

        Assert.AreEqual(StartHeight, piece.transform.position.y, Tolerance);
    }

    [Test]
    public void Explode_PieceInsideRadius_PushesItAway()
    {
        GameObject piece = CreatePiece();
        _session.Start(new[] { piece }, MaxDuration);

        _session.Explode(piece.transform.position + Vector3.left, 5f, 10f);
        RunUntilStopped();

        Assert.Greater(piece.transform.position.x, 1f);
    }

    [Test]
    public void Scan_MeshWithoutCollider_IsSkipped()
    {
        GameObject piece = CreatePiece();
        Object.DestroyImmediate(piece.GetComponent<Collider>());

        AssertSkipped(piece, PhysicsPlacementSession.SkipReason.NoCollider);
        Assert.IsFalse(_session.Start(new[] { piece }, MaxDuration));
    }

    [Test]
    public void Scan_NonConvexMeshCollider_IsSkipped()
    {
        GameObject piece = CreatePiece();
        Object.DestroyImmediate(piece.GetComponent<Collider>());
        piece.AddComponent<MeshCollider>();

        AssertSkipped(piece, PhysicsPlacementSession.SkipReason.NonConvexMeshCollider);
    }

    [Test]
    public void Scan_ConvexMeshCollider_IsAPiece()
    {
        GameObject piece = CreatePiece();
        Object.DestroyImmediate(piece.GetComponent<Collider>());
        piece.AddComponent<MeshCollider>().convex = true;

        AssertSinglePiece(piece, piece);
    }

    [Test]
    public void Scan_ColliderOnInvisibleChild_MovesTheMeshAboveIt()
    {
        GameObject piece = CreatePiece();
        Object.DestroyImmediate(piece.GetComponent<Collider>());
        GameObject helper = CreateEmpty();
        helper.transform.SetParent(piece.transform, false);
        helper.AddComponent<BoxCollider>();

        AssertSinglePiece(piece, piece);
    }

    [Test]
    public void Scan_ColliderOnInvisibleParent_CarriesItsMesh()
    {
        GameObject parent = CreateEmpty();
        parent.AddComponent<BoxCollider>();
        GameObject visual = CreatePiece(parent.transform);
        Object.DestroyImmediate(visual.GetComponent<Collider>());

        AssertSinglePiece(parent, parent);
    }

    private static void AssertSkipped(GameObject piece, PhysicsPlacementSession.SkipReason reason)
    {
        PhysicsPlacementSession.ScanResult scan = PhysicsPlacementSession.Scan(new[] { piece });
        Assert.IsEmpty(scan.Pieces);
        Assert.AreEqual(piece, scan.Skipped.Single().GameObject);
        Assert.AreEqual(reason, scan.Skipped.Single().Reason);
    }

    private static void AssertSinglePiece(GameObject selected, GameObject expected)
    {
        PhysicsPlacementSession.ScanResult scan = PhysicsPlacementSession.Scan(new[] { selected });
        Assert.AreEqual(expected, scan.Pieces.Single());
        Assert.IsEmpty(scan.Skipped);
    }

    private void Step() => _session.Advance(Time.fixedDeltaTime * 2f);

    private void RunUntilStopped()
    {
        for (int i = 0; i < MaxSteps && _session.IsRunning; i++) Step();
    }

    private GameObject CreatePiece(Transform parent = null)
    {
        GameObject piece = Create(PrimitiveType.Cube, new Vector3(0f, StartHeight, 0f));
        piece.transform.SetParent(parent);
        return piece;
    }

    private GameObject Create(PrimitiveType type, Vector3 position)
    {
        GameObject gameObject = GameObject.CreatePrimitive(type);
        gameObject.transform.position = position;
        _created.Add(gameObject);
        return gameObject;
    }

    private GameObject CreateEmpty()
    {
        var gameObject = new GameObject("Empty");
        _created.Add(gameObject);
        return gameObject;
    }
}
