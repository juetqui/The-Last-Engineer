using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Editor tool that keeps only the selected scene objects sharing a base name (ignoring the
/// " (n)" suffix Unity adds on duplicate) and renames them in Hierarchy order as
/// "Name", "Name (01)", "Name (02)", ...
/// </summary>
public class NameOrganizerWindow : EditorWindow
{
    private const string MenuPath = "Tools/Name Organizer";
    // "%&n" is Unity's syntax for Ctrl+Alt+N (Cmd+Option+N on macOS).
    private const string OrganizeMenuPath = "Tools/Organizar nombres %&n";
    private const string WindowTitle = "Name Organizer";
    private const string OrganizeButtonLabel = "Organizar nombres";
    private const string UndoLabel = "Organizar nombres";
    private const string NameFieldLabel = "Nombre";
    private const string NumberFormat = "D2";
    private const float OrganizeButtonHeight = 30f;

    // Matches "Base (12)" and captures "Base"; the whitespace before the parenthesis is required.
    private static readonly Regex DuplicateSuffix = new Regex(@"^(.*?)\s+\(\d+\)$");

    private static readonly Color KeptColor = new Color(0.55f, 0.9f, 0.55f);
    private static readonly Color DiscardedColor = new Color(0.6f, 0.6f, 0.6f);

    [SerializeField] private string _baseName = string.Empty;
    // True once the user types in the name field; reset when the selection is emptied.
    [SerializeField] private bool _nameEditedByUser;

    private readonly List<GameObject> _ordered = new List<GameObject>();
    private Vector2 _scroll;

    [MenuItem(MenuPath)]
    public static void ShowWindow()
    {
        GetWindow<NameOrganizerWindow>(WindowTitle);
    }

    /// <summary>
    /// Organizes the current selection without opening the window, using the base name of the
    /// first selected object in Hierarchy order.
    /// </summary>
    [MenuItem(OrganizeMenuPath)]
    private static void OrganizeSelection()
    {
        List<GameObject> ordered = GetOrderedSelection();
        if (ordered.Count == 0)
            return;

        string targetName = GetBaseName(ordered[0].name);
        if (string.IsNullOrEmpty(targetName))
        {
            Debug.LogWarning($"{WindowTitle}: the first selected object has no base name.", ordered[0]);
            return;
        }

        Organize(targetName, GetKept(ordered, targetName));
    }

    [MenuItem(OrganizeMenuPath, true)]
    private static bool CanOrganizeSelection()
    {
        return GetOrderedSelection().Count > 0;
    }

    private void OnEnable()
    {
        Selection.selectionChanged += RefreshSelection;
        RefreshSelection();
    }

    private void OnDisable()
    {
        Selection.selectionChanged -= RefreshSelection;
    }

    private void OnFocus()
    {
        RefreshSelection();
    }

    /// <summary>
    /// Rebuilds the list of selected scene objects in Hierarchy order and pre-fills the name
    /// field with the first object's base name unless the user already typed one.
    /// </summary>
    private void RefreshSelection()
    {
        _ordered.Clear();
        _ordered.AddRange(GetOrderedSelection());

        if (_ordered.Count == 0)
            _nameEditedByUser = false;
        else if (!_nameEditedByUser)
            _baseName = GetBaseName(_ordered[0].name);

        Repaint();
    }

    private static List<GameObject> GetOrderedSelection()
    {
        var ordered = new List<GameObject>();
        foreach (GameObject go in Selection.gameObjects)
        {
            // Scene objects only: project assets are not part of a Hierarchy.
            if (go != null && go.scene.IsValid())
                ordered.Add(go);
        }

        ordered.Sort(CompareHierarchyOrder);
        return ordered;
    }

    private void OnGUI()
    {
        EditorGUILayout.LabelField("Objetos seleccionados en la escena", EditorStyles.boldLabel);

        EditorGUI.BeginChangeCheck();
        string typed = EditorGUILayout.TextField(NameFieldLabel, _baseName);
        if (EditorGUI.EndChangeCheck())
        {
            _baseName = typed;
            _nameEditedByUser = true;
        }

        string targetName = _baseName.Trim();
        List<GameObject> kept = GetKept(_ordered, targetName);

        EditorGUILayout.Space();
        EditorGUILayout.LabelField(
            $"Se mantienen: {kept.Count}   Descartados: {_ordered.Count - kept.Count}",
            EditorStyles.miniLabel);

        DrawList(targetName);

        EditorGUILayout.Space();

        if (_ordered.Count == 0)
            EditorGUILayout.HelpBox("Seleccioná objetos en la Hierarchy.", MessageType.Info);
        else if (string.IsNullOrEmpty(targetName))
            EditorGUILayout.HelpBox("Escribí el nombre base a usar.", MessageType.Warning);

        using (new EditorGUI.DisabledScope(kept.Count == 0 || string.IsNullOrEmpty(targetName)))
        {
            if (GUILayout.Button(OrganizeButtonLabel, GUILayout.Height(OrganizeButtonHeight)))
                Organize(targetName, kept);
        }
    }

    private void DrawList(string targetName)
    {
        _scroll = EditorGUILayout.BeginScrollView(_scroll);
        Color previousColor = GUI.color;

        foreach (GameObject go in _ordered)
        {
            if (go == null)
                continue;

            bool isKept = GetBaseName(go.name) == targetName;
            GUI.color = isKept ? KeptColor : DiscardedColor;
            string status = isKept ? "✔" : "✖";
            EditorGUILayout.LabelField($"{status}  {go.name}");
        }

        GUI.color = previousColor;
        EditorGUILayout.EndScrollView();
    }

    private static List<GameObject> GetKept(List<GameObject> ordered, string targetName)
    {
        var kept = new List<GameObject>();
        foreach (GameObject go in ordered)
        {
            if (go != null && GetBaseName(go.name) == targetName)
                kept.Add(go);
        }
        return kept;
    }

    /// <summary>
    /// Drops the non-matching objects from the editor selection and renames the rest in
    /// Hierarchy order, as a single undo step.
    /// </summary>
    private static void Organize(string targetName, List<GameObject> kept)
    {
        int undoGroup = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName(UndoLabel);
        Undo.RecordObjects(kept.ToArray(), UndoLabel);

        for (int i = 0; i < kept.Count; i++)
            kept[i].name = FormatName(targetName, i);

        var dirtyScenes = new HashSet<Scene>();
        foreach (GameObject go in kept)
            dirtyScenes.Add(go.scene);
        foreach (Scene scene in dirtyScenes)
            EditorSceneManager.MarkSceneDirty(scene);

        Undo.CollapseUndoOperations(undoGroup);

        // Triggers selectionChanged, which refreshes the list with only the kept objects.
        Selection.objects = kept.ToArray();
    }

    /// <summary>The first object keeps the bare name; the n-th repeat gets " (0n)".</summary>
    private static string FormatName(string baseName, int index)
    {
        return index == 0 ? baseName : $"{baseName} ({index.ToString(NumberFormat)})";
    }

    private static string GetBaseName(string objectName)
    {
        Match match = DuplicateSuffix.Match(objectName);
        return (match.Success ? match.Groups[1].Value : objectName).Trim();
    }

    /// <summary>
    /// Orders objects as the Hierarchy shows them: by loaded-scene order, then by the chain of
    /// sibling indices from the root, so objects under different parents compare correctly.
    /// </summary>
    private static int CompareHierarchyOrder(GameObject a, GameObject b)
    {
        int sceneCompare = GetSceneOrder(a.scene).CompareTo(GetSceneOrder(b.scene));
        if (sceneCompare != 0)
            return sceneCompare;

        List<int> pathA = GetSiblingPath(a.transform);
        List<int> pathB = GetSiblingPath(b.transform);

        int depth = Mathf.Min(pathA.Count, pathB.Count);
        for (int i = 0; i < depth; i++)
        {
            int compare = pathA[i].CompareTo(pathB[i]);
            if (compare != 0)
                return compare;
        }

        // A parent comes before its own children.
        return pathA.Count.CompareTo(pathB.Count);
    }

    private static int GetSceneOrder(Scene scene)
    {
        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            if (SceneManager.GetSceneAt(i) == scene)
                return i;
        }
        return int.MaxValue;
    }

    private static List<int> GetSiblingPath(Transform transform)
    {
        var path = new List<int>();
        for (Transform t = transform; t != null; t = t.parent)
            path.Add(t.GetSiblingIndex());
        path.Reverse();
        return path;
    }
}
