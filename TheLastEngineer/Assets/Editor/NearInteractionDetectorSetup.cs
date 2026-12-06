using UnityEditor;
using UnityEngine;

/// <summary>
/// One-shot setup: adds the player's small interaction sphere (InteractionRange.Near) to the player
/// prefab by duplicating the existing detector child, so layer, kinematic Rigidbody and trigger
/// settings stay identical. Idempotent: does nothing if the near detector is already assigned.
/// </summary>
public static class NearInteractionDetectorSetup
{
    private const string PlayerPrefabPath = "Assets/Prefabs/Level/NEW Player.prefab";
    private const string NearChildName = "InteractionDetector Near";
    private const float DefaultNearRadius = 1.5f;

    [MenuItem("Tools/Player/Add Near Interaction Detector")]
    private static void AddNearDetector()
    {
        bool confirmed = EditorUtility.DisplayDialog("Add Near Interaction Detector",
            $"Duplicates the interaction detector in '{PlayerPrefabPath}' as a Near sphere and assigns it to the PlayerController. Continue?",
            "Add", "Cancel");
        if (!confirmed) return;

        GameObject root = PrefabUtility.LoadPrefabContents(PlayerPrefabPath);

        try
        {
            if (!TrySetup(root, out string message))
            {
                Debug.LogWarning($"NearInteractionDetectorSetup: {message}");
                return;
            }

            PrefabUtility.SaveAsPrefabAsset(root, PlayerPrefabPath);
            Debug.Log($"NearInteractionDetectorSetup: {message}");
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    private static bool TrySetup(GameObject root, out string message)
    {
        var player = root.GetComponentInChildren<PlayerController>(true);
        if (player == null)
        {
            message = $"no PlayerController in {PlayerPrefabPath}.";
            return false;
        }

        var playerSO = new SerializedObject(player);
        var farProp = playerSO.FindProperty("_interactionDetector");
        var nearProp = playerSO.FindProperty("_nearInteractionDetector");

        if (nearProp.objectReferenceValue != null)
        {
            message = "the near detector is already assigned; nothing to do.";
            return false;
        }

        var far = farProp.objectReferenceValue as PlayerInteractionDetector;
        if (far == null)
        {
            message = "_interactionDetector is not assigned, so there is no detector to duplicate.";
            return false;
        }

        // The existing detector is the wide sphere.
        SetRange(far, InteractionRange.Far);

        Transform farTransform = far.transform;
        GameObject nearGo = Object.Instantiate(far.gameObject, farTransform.parent);
        nearGo.name = NearChildName;
        nearGo.transform.SetLocalPositionAndRotation(farTransform.localPosition, farTransform.localRotation);
        nearGo.transform.localScale = farTransform.localScale;
        nearGo.transform.SetSiblingIndex(farTransform.GetSiblingIndex() + 1);

        var near = nearGo.GetComponent<PlayerInteractionDetector>();
        SetRange(near, InteractionRange.Near);

        // Overwritten at runtime by PlayerData.closeInteractionRadius; set here so the gizmo matches.
        var sphere = nearGo.GetComponent<SphereCollider>();
        if (sphere != null) sphere.radius = DefaultNearRadius;

        nearProp.objectReferenceValue = near;
        playerSO.ApplyModifiedPropertiesWithoutUndo();

        message = $"added '{NearChildName}' (Range = Near) and assigned it to PlayerController._nearInteractionDetector.";
        return true;
    }

    private static void SetRange(PlayerInteractionDetector detector, InteractionRange range)
    {
        var so = new SerializedObject(detector);
        so.FindProperty("_range").enumValueIndex = (int)range;
        so.ApplyModifiedPropertiesWithoutUndo();
    }
}
