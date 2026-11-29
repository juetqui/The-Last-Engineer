using UnityEditor;
using UnityEditor.IMGUI.Controls;
using UnityEngine;

/// <summary>Scene View handles to resize a <see cref="DitherVolume"/>, plus a menu item to create one.</summary>
[CustomEditor(typeof(DitherVolume))]
public class DitherVolumeEditor : Editor
{
    private const string MenuPath = "GameObject/The Last Engineer/Dither Volume";
    private const int MenuPriority = 10;
    private const string CenterField = "center";
    private const string SizeField = "size";
    private static readonly Color HandleColor = new(1f, 0.75f, 0f, 1f);

    private readonly BoxBoundsHandle _boundsHandle = new();
    private SerializedProperty _center;
    private SerializedProperty _size;

    private void OnEnable()
    {
        _center = serializedObject.FindProperty(CenterField);
        _size = serializedObject.FindProperty(SizeField);
    }

    private void OnSceneGUI()
    {
        var volume = (DitherVolume)target;
        serializedObject.Update();

        using (new Handles.DrawingScope(HandleColor, volume.transform.localToWorldMatrix))
        {
            _boundsHandle.center = _center.vector3Value;
            _boundsHandle.size = _size.vector3Value;

            EditorGUI.BeginChangeCheck();
            _boundsHandle.DrawHandle();
            if (!EditorGUI.EndChangeCheck()) return;

            // SerializedObject records Undo and prefab overrides; OnValidate clamps the size.
            _center.vector3Value = _boundsHandle.center;
            _size.vector3Value = _boundsHandle.size;
            serializedObject.ApplyModifiedProperties();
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
