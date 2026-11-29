# TheLastEngineer/Assets/Editor/PrefabPainter/PrefabPainterSceneTool.cs

- PrefabPainterSceneTool · class · L7-L186 — public class PrefabPainterSceneTool
- SnapMode · enum · L9-L9 — public enum SnapMode { Grid, Chain }
- Settings · struct · L11-L19 — public struct Settings
- SetSettings · method · L26-L26 — public void SetSettings(Settings s) => _settings = s;
- SetCurrentPrefab · method · L27-L31 — public void SetCurrentPrefab(GameObject prefab)
- ClearLastPlaced · method · L33-L33 — public void ClearLastPlaced() => _lastPlaced = null;
- Dispose · method · L35-L38 — public void Dispose()
- RefreshGhost · method · L40-L56 — private void RefreshGhost()
- SetHierarchyStatic · method · L58-L62 — private static void SetHierarchyStatic(GameObject go, bool isStatic)
- DuringSceneGUI · method · L64-L149 — public void DuringSceneGUI(SceneView sceneView)
- Place · method · L151-L159 — private void Place(Vector3 pos, Quaternion rot)
- GetHierarchyBounds · method · L161-L168 — private static Bounds GetHierarchyBounds(GameObject go)
- GetPrefabBounds · method · L170-L176 — private static Bounds GetPrefabBounds(GameObject prefab)
- GetSnapStep · method · L178-L185 — private static float GetSnapStep(Bounds last, Bounds cur, Vector3 dir)
