using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

/// <summary>An AudioSource with no mixer group ignores every volume slider of the options menu.</summary>
public class AudioRoutingTests
{
    private const string AssetsFolder = "Assets";
    private const string PrefabExtension = ".prefab";

    // Loading old prefabs and scenes can log errors of their own (missing scripts); only the routing is tested here.
    [SetUp]
    public void IgnoreLoadErrors() => LogAssert.ignoreFailingMessages = true;

    [TearDown]
    public void RestoreLoadErrors() => LogAssert.ignoreFailingMessages = false;

    [Test]
    public void EveryPrefabAudioSource_HasAMixerGroup()
    {
        var unrouted = new List<string>();

        foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { AssetsFolder }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (!path.EndsWith(PrefabExtension)) continue;

            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab != null) AddUnrouted(prefab, path, unrouted);
        }

        Assert.That(unrouted, Is.Empty);
    }

    [TestCaseSource(nameof(BuildScenes))]
    public void EveryBuildSceneAudioSource_HasAMixerGroup(string path)
    {
        var unrouted = new List<string>();
        Scene scene = EditorSceneManager.OpenPreviewScene(path);

        try
        {
            foreach (GameObject root in scene.GetRootGameObjects()) AddUnrouted(root, path, unrouted);
        }
        finally
        {
            EditorSceneManager.ClosePreviewScene(scene);
        }

        Assert.That(unrouted, Is.Empty);
    }

    private static IEnumerable<string> BuildScenes() =>
        EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path);

    private static void AddUnrouted(GameObject root, string path, List<string> unrouted)
    {
        foreach (AudioSource source in root.GetComponentsInChildren<AudioSource>(true))
        {
            if (source.outputAudioMixerGroup == null) unrouted.Add($"{path}: {source.name}");
        }
    }
}
