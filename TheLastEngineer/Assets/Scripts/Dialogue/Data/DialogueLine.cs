using System;
using UnityEngine;

namespace DialogueSystem
{
    /// <summary>
    /// Una línea de diálogo. Datos puros de solo lectura en runtime: todos los campos son privados
    /// y se exponen mediante getters, así ningún sistema puede modificar el asset durante el juego.
    /// Los valores en 0 significan "usar el valor por defecto" para que un elemento nuevo de la lista
    /// sea válido sin tocar nada.
    /// </summary>
    [Serializable]
    public class DialogueLine
    {
        [Tooltip("Nombre que se muestra arriba del texto. Vacío = se oculta la placa del nombre.")]
        [SerializeField] private string _speakerName;

        [Tooltip("Texto de la línea. Admite Rich Text de TextMeshPro: <b>, <i>, <color=#FFD54F>, <size=120%>, <sprite name=...>.")]
        [SerializeField, TextArea(3, 8)] private string _text;

        [Tooltip("Retrato opcional del interlocutor. Vacío = se oculta el retrato.")]
        [SerializeField] private Sprite _portrait;

        [Tooltip("Sonido de escritura para esta línea. Vacío = usa el sonido por defecto del Typewriter.")]
        [SerializeField] private AudioClip _typingSound;

        [Tooltip("Caracteres por segundo. 0 = usa la velocidad por defecto del Typewriter.")]
        [SerializeField, Min(0f)] private float _charactersPerSecond;

        [Tooltip("Manual: espera el input del jugador. Automatic: avanza sola tras 'Delay Before Advance'.")]
        [SerializeField] private DialogueAdvanceMode _advanceMode = DialogueAdvanceMode.Manual;

        [Tooltip("Automatic: segundos que la línea queda en pantalla tras escribirse.\n" +
                 "Manual: segundos mínimos antes de aceptar el input (evita saltear la línea por accidente).")]
        [SerializeField, Min(0f)] private float _delayBeforeAdvance;

        public string SpeakerName => _speakerName;
        public string Text => _text;
        public Sprite Portrait => _portrait;
        public AudioClip TypingSound => _typingSound;
        public float CharactersPerSecond => _charactersPerSecond;
        public DialogueAdvanceMode AdvanceMode => _advanceMode;
        public float DelayBeforeAdvance => _delayBeforeAdvance;

        public bool HasSpeaker => !string.IsNullOrWhiteSpace(_speakerName);
        public bool HasText => !string.IsNullOrEmpty(_text);
    }
}
