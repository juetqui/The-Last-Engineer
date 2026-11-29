# TheLastEngineer/Assets/Editor/Glitch/GlitchComponentEditor.cs

- GlitchComponentEditor · class · L10-L69 — [CustomEditor(typeof(GlitchComponent))]
- OnEnable · method · L20-L20 — private void OnEnable() => _state = serializedObject.FindProperty(StateField);
- OnInspectorGUI · method · L22-L50 — public override void OnInspectorGUI()
- AllowedStates · method · L52-L60 — private static List<GlitchState> AllowedStates(GlitchContainerKind kind)
- Names · method · L62-L68 — private static string[] Names(List<GlitchState> states)
