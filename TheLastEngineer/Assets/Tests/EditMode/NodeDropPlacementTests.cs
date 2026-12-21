using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// Physics queries in EditMode: NodeDropPlacement only reads the scene, it never simulates.
public class NodeDropPlacementTests
{
    private const int AllLayers = ~0;
    private const float Step = 0.1f;
    private const float Skin = 0.02f;
    private const float FloorClearance = 0.2f;
    private const float Tolerance = 0.001f;

    // Node capsule as in the node prefabs: radius 0.5, height 2, vertical.
    private const float NodeRadius = 0.5f;
    private const float NodeHeight = 2f;
    private const float DropHeight = 1.25f;

    private readonly List<GameObject> _created = new List<GameObject>();
    private readonly Collider[] _buffer = new Collider[16];
    private CapsuleCollider _node;
    private Transform _player;

    [SetUp]
    public void SetUp()
    {
        GameObject floor = Create("Floor", PrimitiveType.Cube, new Vector3(0f, -0.5f, 0f));
        floor.transform.localScale = new Vector3(50f, 1f, 50f);

        GameObject node = new GameObject("Node");
        _created.Add(node);
        _node = node.AddComponent<CapsuleCollider>();
        _node.radius = NodeRadius;
        _node.height = NodeHeight;
        _node.direction = 1;
        _node.enabled = false; // In the player's hand the node's collider is off.

        _player = Create("Player", PrimitiveType.Capsule, new Vector3(0f, 1f, 0f)).transform;
        Physics.SyncTransforms();
    }

    [TearDown]
    public void TearDown()
    {
        foreach (GameObject gameObject in _created)
            if (gameObject != null) Object.DestroyImmediate(gameObject);
        _created.Clear();
    }

    [Test]
    public void Resolve_FreeSpot_KeepsDropPosition()
    {
        Vector3 drop = new Vector3(0f, DropHeight, 2f);

        Vector3 result = Resolve(drop);

        Assert.AreEqual(drop, result);
    }

    [Test]
    public void Resolve_InsideWall_MovesTowardPlayerUntilFree()
    {
        GameObject wall = Create("Wall", PrimitiveType.Cube, new Vector3(0f, 1f, 3f));
        wall.transform.localScale = new Vector3(4f, 2f, 2f); // Spans z 2..4.
        Physics.SyncTransforms();
        Vector3 drop = new Vector3(0f, DropHeight, 2.5f);

        Vector3 result = Resolve(drop);

        Assert.Less(result.z, drop.z);
        Assert.Greater(result.z, 0f);
        Assert.AreEqual(drop.y, result.y, Tolerance);
        Assert.IsTrue(NodeDropPlacement.IsFree(_node, result, AllLayers, _player, Skin, FloorClearance, _buffer));
    }

    [Test]
    public void Resolve_NoFreeSpot_FallsBackToPlayerFeet()
    {
        GameObject block = Create("Block", PrimitiveType.Cube, new Vector3(0f, 1f, 1.5f));
        block.transform.localScale = new Vector3(4f, 2f, 5f); // Covers the drop point and the player.
        Physics.SyncTransforms();
        Vector3 drop = new Vector3(0f, DropHeight, 2.5f);

        Vector3 result = Resolve(drop);

        Assert.AreEqual(new Vector3(_player.position.x, drop.y, _player.position.z), result);
    }

    [Test]
    public void Resolve_TriggerAtDropPoint_DoesNotBlock()
    {
        GameObject trigger = Create("Trigger", PrimitiveType.Cube, new Vector3(0f, 1f, 2f));
        trigger.GetComponent<Collider>().isTrigger = true;
        Physics.SyncTransforms();
        Vector3 drop = new Vector3(0f, DropHeight, 2f);

        Assert.AreEqual(drop, Resolve(drop));
    }

    [Test]
    public void Resolve_ExcludedLayerAtDropPoint_DoesNotBlock()
    {
        const int otherNodeLayer = 7;
        GameObject otherNode = Create("OtherNode", PrimitiveType.Cube, new Vector3(0f, 1f, 2f));
        otherNode.layer = otherNodeLayer;
        Physics.SyncTransforms();
        Vector3 drop = new Vector3(0f, DropHeight, 2f);

        Vector3 result = NodeDropPlacement.Resolve(_node, drop, _player.position, AllLayers & ~(1 << otherNodeLayer),
            _player, Step, Skin, FloorClearance, _buffer);

        Assert.AreEqual(drop, result);
    }

    [Test]
    public void Resolve_OverlappingOnlyThePlayer_DoesNotBlock()
    {
        Vector3 drop = new Vector3(0f, DropHeight, 0.5f);

        Assert.AreEqual(drop, Resolve(drop));
    }

    private Vector3 Resolve(Vector3 drop) =>
        NodeDropPlacement.Resolve(_node, drop, _player.position, AllLayers, _player, Step, Skin, FloorClearance, _buffer);

    private GameObject Create(string name, PrimitiveType type, Vector3 position)
    {
        GameObject gameObject = GameObject.CreatePrimitive(type);
        gameObject.name = name;
        gameObject.transform.position = position;
        _created.Add(gameObject);
        return gameObject;
    }
}
