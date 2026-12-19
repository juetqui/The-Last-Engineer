using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

namespace DialogueSystem
{
    /// <summary>
    /// Asset con la secuencia de líneas de un diálogo. No guarda estado de ejecución:
    /// el mismo asset puede usarse en varios triggers y escenas a la vez.
    /// Crear desde: Project > Create > Dialogue > Dialogue Data.
    /// </summary>
    [CreateAssetMenu(fileName = "DLG_NewDialogue", menuName = "Dialogue/Dialogue Data", order = 0)]
    public class DialogueData : ScriptableObject
    {
        [Tooltip("Notas internas para el equipo (no se muestran en el juego).")]
        [SerializeField, TextArea(1, 4)] private string _designerNotes;

        [Tooltip("Cómo avanzan todas las líneas de este diálogo.\n" +
                 "Manual: esperan el input del jugador. Automatic: avanzan solas tras su 'Delay Before Advance'.")]
        [SerializeField] private DialogueAdvanceMode _advanceMode = DialogueAdvanceMode.Manual;

        [Header("Style")]
        [Tooltip("Font for the body text of this dialogue. Empty = the font already set on the Dialogue UI.")]
        [SerializeField] private TMP_FontAsset _bodyFont;

        [Tooltip("Frame sprite around the portrait (Border_Portrait). Empty = the sprite already set on the Dialogue UI.")]
        [SerializeField, FormerlySerializedAs("_panelSprite")] private Sprite _portraitBorderSprite;

        [Tooltip("Background sprite of the dialogue panel (DialoguePanel). Empty = the sprite already set on the Dialogue UI.")]
        [SerializeField] private Sprite _dialoguePanelSprite;

        [Tooltip("Material of the dialogue panel (DialoguePanel). A UI/GlitchPanel material keeps the glitch animated; " +
                 "any other shader is applied as-is with the glitch paused. Empty = the material already set on the Dialogue UI.")]
        [SerializeField] private Material _dialoguePanelMaterial;

        [Tooltip("Background sprite behind the portrait (BG_Portrait). Empty = the sprite already set on the Dialogue UI.")]
        [SerializeField] private Sprite _portraitBackgroundSprite;

        [Tooltip("Material of the portrait background (BG_Portrait). A UI/GlitchPanel material keeps the glitch animated; " +
                 "any other shader (e.g. UI/TVStatic) is applied as-is with the glitch paused. Empty = the material already set on the Dialogue UI.")]
        [SerializeField] private Material _portraitBackgroundMaterial;

        [Tooltip("Glitch distortion on the body text and the speaker name of this dialogue, with the settings below.")]
        [SerializeField] private bool _glitchText;

        [Tooltip("Strength and timing of the text glitch. Editable in Play Mode: changes show at once (and stay in the asset).")]
        [SerializeField] private TextGlitchSettings _textGlitchSettings = new TextGlitchSettings();

        [Tooltip("Líneas que se muestran en orden.")]
        [SerializeField] private List<DialogueLine> _lines = new List<DialogueLine>();

        public DialogueAdvanceMode AdvanceMode => _advanceMode;
        public TMP_FontAsset BodyFont => _bodyFont;
        public Sprite PortraitBorderSprite => _portraitBorderSprite;
        public Sprite DialoguePanelSprite => _dialoguePanelSprite;
        public Material DialoguePanelMaterial => _dialoguePanelMaterial;
        public Sprite PortraitBackgroundSprite => _portraitBackgroundSprite;
        public Material PortraitBackgroundMaterial => _portraitBackgroundMaterial;
        public bool GlitchText => _glitchText;
        public TextGlitchSettings TextGlitchSettings => _textGlitchSettings;
        public int LineCount => _lines.Count;

        /// <summary>Un diálogo es reproducible si tiene al menos una línea con texto.</summary>
        public bool IsValid
        {
            get
            {
                for (int i = 0; i < _lines.Count; i++)
                {
                    if (_lines[i] != null && _lines[i].HasText) return true;
                }
                return false;
            }
        }

        public DialogueLine GetLine(int index) => _lines[index];

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (_textGlitchSettings == null) _textGlitchSettings = new TextGlitchSettings();
            _textGlitchSettings.Validate();

            for (int i = 0; i < _lines.Count; i++)
            {
                if (_lines[i] != null && !_lines[i].HasText)
                    Debug.LogWarning($"[Dialogue] '{name}': la línea {i} no tiene texto.", this);
            }
        }
#endif
    }
}
