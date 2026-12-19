using DialogueSystem;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

/// <summary>
/// Crea en la escena el DialogueManager con su UI ya cableada, para que un Level Designer
/// no tenga que armar la jerarquía a mano. Menú: GameObject > Dialogue > Dialogue System.
/// </summary>
public static class DialogueSystemCreator
{
    private const string MenuPath = "GameObject/Dialogue/Dialogue System (Manager + UI)";
    private const int MenuPriority = 10;
    private const string MixerPath = "Assets/AudioMixer.mixer";
    private const string SfxGroupName = "SFX";

    private static readonly Vector2 ReferenceResolution = new Vector2(1920f, 1080f);
    private const float ScalerMatch = 0.5f;
    private const int CanvasSortingOrder = 50;

    // Panel inferior centrado: márgenes en fracción de pantalla.
    private static readonly Vector2 PanelAnchorMin = new Vector2(0.18f, 0.04f);
    private static readonly Vector2 PanelAnchorMax = new Vector2(0.82f, 0.26f);
    private static readonly Color PanelColor = new Color(0.05f, 0.07f, 0.1f, 0.85f);
    private static readonly Color SpeakerColor = new Color(1f, 0.84f, 0.31f, 1f);
    private const int PanelPadding = 24;
    private const float PanelSpacing = 20f;
    private const float PortraitSize = 160f;
    private const float SpeakerFontSize = 30f;
    private const float BodyFontSize = 34f;
    private const float IndicatorSize = 18f;
    private const float IndicatorMargin = 18f;
    private const float IndicatorRotation = 45f;

    // Without a mixer group the options menu can't control the volume.
    private static AudioMixerGroup FindSfxGroup()
    {
        AudioMixer mixer = AssetDatabase.LoadAssetAtPath<AudioMixer>(MixerPath);
        AudioMixerGroup[] groups = mixer != null ? mixer.FindMatchingGroups(SfxGroupName) : null;
        if (groups != null && groups.Length > 0) return groups[0];

        Debug.LogWarning($"{nameof(DialogueSystemCreator)}: no '{SfxGroupName}' group in '{MixerPath}'; assign the typing AudioSource's output by hand.");
        return null;
    }

    [MenuItem(MenuPath, false, MenuPriority)]
    private static void Create(MenuCommand command)
    {
        GameObject root = new GameObject("DialogueSystem");
        GameObjectUtility.SetParentAndAlign(root, command.context as GameObject);
        DialogueManager manager = root.AddComponent<DialogueManager>();

        // Canvas
        GameObject canvasGo = new GameObject("DialogueCanvas", typeof(RectTransform));
        canvasGo.transform.SetParent(root.transform, false);
        Canvas canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = CanvasSortingOrder;
        CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = ReferenceResolution;
        scaler.matchWidthOrHeight = ScalerMatch;
        AudioSource audioSource = canvasGo.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
        audioSource.outputAudioMixerGroup = FindSfxGroup();
        DialogueUI ui = canvasGo.AddComponent<DialogueUI>();

        // Panel
        RectTransform panel = CreateRect("DialoguePanel", canvasGo.transform);
        panel.anchorMin = PanelAnchorMin;
        panel.anchorMax = PanelAnchorMax;
        panel.offsetMin = Vector2.zero;
        panel.offsetMax = Vector2.zero;
        Image panelImage = panel.gameObject.AddComponent<Image>();
        panelImage.color = PanelColor;
        panelImage.raycastTarget = false;
        CanvasGroup canvasGroup = panel.gameObject.AddComponent<CanvasGroup>();
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
        HorizontalLayoutGroup row = panel.gameObject.AddComponent<HorizontalLayoutGroup>();
        row.padding = new RectOffset(PanelPadding, PanelPadding, PanelPadding, PanelPadding);
        row.spacing = PanelSpacing;
        row.childAlignment = TextAnchor.MiddleLeft;
        row.childControlWidth = true;
        row.childControlHeight = true;
        row.childForceExpandWidth = false;
        row.childForceExpandHeight = false;

        // Retrato
        RectTransform portrait = CreateRect("Portrait", panel);
        Image portraitImage = portrait.gameObject.AddComponent<Image>();
        portraitImage.preserveAspect = true;
        portraitImage.raycastTarget = false;
        LayoutElement portraitLayout = portrait.gameObject.AddComponent<LayoutElement>();
        // El mínimo fija el tamaño: sin él, el HorizontalLayoutGroup encoge el retrato cuando el texto es largo.
        portraitLayout.minWidth = PortraitSize;
        portraitLayout.minHeight = PortraitSize;
        portraitLayout.preferredWidth = PortraitSize;
        portraitLayout.preferredHeight = PortraitSize;
        portrait.gameObject.SetActive(false);

        // Columna de contenido
        RectTransform content = CreateRect("Content", panel);
        VerticalLayoutGroup column = content.gameObject.AddComponent<VerticalLayoutGroup>();
        column.spacing = PanelSpacing * 0.5f;
        column.childControlWidth = true;
        column.childControlHeight = true;
        column.childForceExpandWidth = true;
        column.childForceExpandHeight = false;
        LayoutElement contentLayout = content.gameObject.AddComponent<LayoutElement>();
        // Preferred 0 ignora el ancho de una línea sin cortes que reporta TMP: la columna usa solo el espacio sobrante.
        contentLayout.preferredWidth = 0f;
        contentLayout.flexibleWidth = 1f;
        contentLayout.flexibleHeight = 1f;

        TextMeshProUGUI speaker = CreateText("SpeakerName", content, SpeakerFontSize, FontStyles.Bold, SpeakerColor);

        TextMeshProUGUI body = CreateText("DialogueText", content, BodyFontSize, FontStyles.Normal, Color.white);
        body.textWrappingMode = TextWrappingModes.Normal;
        body.overflowMode = TextOverflowModes.Overflow;
        body.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;
        DialogueTypewriter typewriter = body.gameObject.AddComponent<DialogueTypewriter>();
        DialogueTextGlitch textGlitch = body.gameObject.AddComponent<DialogueTextGlitch>();

        // Indicador de avance (rombo abajo a la derecha, fuera del layout)
        RectTransform indicator = CreateRect("AdvanceIndicator", panel);
        indicator.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
        indicator.anchorMin = indicator.anchorMax = new Vector2(1f, 0f);
        indicator.pivot = new Vector2(0.5f, 0.5f);
        indicator.sizeDelta = new Vector2(IndicatorSize, IndicatorSize);
        indicator.anchoredPosition = new Vector2(-IndicatorMargin - IndicatorSize, IndicatorMargin + IndicatorSize);
        indicator.localRotation = Quaternion.Euler(0f, 0f, IndicatorRotation);
        indicator.gameObject.AddComponent<Image>().raycastTarget = false;
        indicator.gameObject.SetActive(false);

        // Cableado de referencias serializadas
        SetReferences(typewriter, ("_text", body), ("_audioSource", audioSource));
        SetReferences(ui,
            ("_canvasGroup", canvasGroup),
            ("_dialoguePanelImage", panelImage),
            ("_speakerNameText", speaker),
            ("_portraitImage", portraitImage),
            ("_typewriter", typewriter),
            ("_textGlitch", textGlitch),
            ("_speakerGlitch", speaker.gameObject.AddComponent<DialogueTextGlitch>()),
            ("_advanceIndicator", indicator.gameObject));
        SetReferences(manager, ("_ui", ui));

        Undo.RegisterCreatedObjectUndo(root, "Create Dialogue System");
        Selection.activeGameObject = root;
    }

    private static RectTransform CreateRect(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return (RectTransform)go.transform;
    }

    private static TextMeshProUGUI CreateText(string name, Transform parent, float size, FontStyles style, Color color)
    {
        TextMeshProUGUI text = CreateRect(name, parent).gameObject.AddComponent<TextMeshProUGUI>();
        text.fontSize = size;
        text.fontStyle = style;
        text.color = color;
        text.raycastTarget = false;
        text.richText = true;
        return text;
    }

    private static void SetReferences(Object target, params (string field, Object value)[] references)
    {
        SerializedObject serialized = new SerializedObject(target);
        foreach ((string field, Object value) in references)
        {
            SerializedProperty property = serialized.FindProperty(field);
            if (property == null)
            {
                Debug.LogError($"[Dialogue] Campo '{field}' no encontrado en {target.GetType().Name}.");
                continue;
            }
            property.objectReferenceValue = value;
        }
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }
}
