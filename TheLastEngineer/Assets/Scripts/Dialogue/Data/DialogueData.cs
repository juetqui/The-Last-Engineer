using System.Collections.Generic;
using UnityEngine;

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

        [Tooltip("Líneas que se muestran en orden.")]
        [SerializeField] private List<DialogueLine> _lines = new List<DialogueLine>();

        public DialogueAdvanceMode AdvanceMode => _advanceMode;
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
            for (int i = 0; i < _lines.Count; i++)
            {
                if (_lines[i] != null && !_lines[i].HasText)
                    Debug.LogWarning($"[Dialogue] '{name}': la línea {i} no tiene texto.", this);
            }
        }
#endif
    }
}
