using UnityEditor;
using UnityEditor.IMGUI.Controls;
using UnityEngine;

/// <summary>Scene View handles to resize a <see cref="DitherVolume"/>, plus a menu item to create one.</summary>
[CustomEditor(typeof(DitherVolume))]
[CanEditMultipleObjects]
public class DitherVolumeEditor : Editor
{
    private const string MenuPath = "GameObject/The Last Engineer/Dither Volume";
    private const int MenuPriority = 10;
    private const string CenterField = "center";
    private const string SizeField = "size";
    private static readonly Color HandleColor = new(1f, 0.75f, 0f, 1f);

    private readonly BoxBoundsHandle _boundsHandle = new();

    private void OnSceneGUI()
    {
        // Unity calls this once per selected target. The shared serializedObject spans every target, so a
        // per-target one keeps each box's handle (and its edits) to that box alone.
        if (target is not DitherVolume volume) return;

        using var volumeObject = new SerializedObject(volume);
        var center = volumeObject.FindProperty(CenterField);
        var size = volumeObject.FindProperty(SizeField);

        using (new Handles.DrawingScope(HandleColor, volume.transform.localToWorldMatrix))
        {
            _boundsHandle.center = center.vector3Value;
            _boundsHandle.size = size.vector3Value;

            EditorGUI.BeginChangeCheck();
            _boundsHandle.DrawHandle();
            if (!EditorGUI.EndChangeCheck()) return;

            // SerializedObject records Undo and prefab overrides; OnValidate clamps the size.
            center.vector3Value = _boundsHandle.center;
            size.vector3Value = _boundsHandle.size;
            volumeObject.ApplyModifiedProperties();
        }
    }

    [MenuItem(MenuPath, false, MenuPriority)]
    private static void CreateVolume(MenuCommand command)
    {
        var go = new GameObject("DitherVolume", typeof(DitherVolume));
        GameObjectUtility.SetParentAndAlign(go, command.context as GameObject);
        Undo.RegisterCreatedObjectUndo(go, "Create Dither Volume");
        Selection.activeObject = go;
    }
}
