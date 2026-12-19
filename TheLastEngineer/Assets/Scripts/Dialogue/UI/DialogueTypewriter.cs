using System.Collections;
using TMPro;
using UnityEngine;

namespace DialogueSystem
{
    /// <summary>
    /// Escribe un texto de TextMeshPro carácter por carácter usando maxVisibleCharacters:
    /// el string se asigna una sola vez por línea, así el Rich Text queda intacto y no se
    /// reconstruye nada por frame. Reproduce un sonido de tipeo con variación de pitch.
    /// </summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("Dialogue/Dialogue Typewriter")]
    public class DialogueTypewriter : MonoBehaviour
    {
        private const float DefaultCharactersPerSecond = 40f;
        private const float SentenceEndPause = 0.25f;
        private const float ClausePause = 0.1f;
        private const string SentenceEndCharacters = ".!?";
        private const string ClauseCharacters = ",;:";

        [Header("References")]
        [Tooltip("Texto donde se escribe el diálogo.")]
        [SerializeField] private TMP_Text _text;

        [Tooltip("AudioSource para el sonido de tipeo. Opcional: sin él no suena nada.")]
        [SerializeField] private AudioSource _audioSource;

        [Header("Speed")]
        [Tooltip("Caracteres por segundo cuando la línea no define su propia velocidad.")]
        [SerializeField, Min(TypewriterRules.MinCharactersPerSecond)]
        private float _defaultCharactersPerSecond = DefaultCharactersPerSecond;

        [Tooltip("Si está activo, sigue escribiendo con el juego en pausa (Time.timeScale = 0).")]
        [SerializeField] private bool _useUnscaledTime;

        [Header("Punctuation Pauses")]
        [Tooltip("Pausas extra después de ciertos caracteres.")]
        [SerializeField] private PunctuationPause[] _punctuationPauses =
        {
            new PunctuationPause(SentenceEndCharacters, SentenceEndPause),
            new PunctuationPause(ClauseCharacters, ClausePause)
        };

        [Tooltip("Pausar solo si después del signo viene un espacio, salto de línea o el final. Evita frenar en '3.14' o en medio de '...'.")]
        [SerializeField] private bool _pauseOnlyBeforeWhitespace = true;

        [Header("Typing Sound")]
        [Tooltip("Sonido por defecto. Cada línea puede reemplazarlo con su propio clip.")]
        [SerializeField] private AudioClip _defaultTypingSound;

        [Tooltip("Suena cada N caracteres visibles (los espacios y saltos de línea no cuentan).")]
        [SerializeField, Min(1)] private int _soundEveryNCharacters = 2;

        [SerializeField, Range(0f, 1f)] private float _volume = 0.6f;

        [Tooltip("Pitch base del sonido.")]
        [SerializeField, Range(0.1f, 3f)] private float _basePitch = 1f;

        [Tooltip("Variación aleatoria del pitch: se usa basePitch ± este valor.")]
        [SerializeField, Range(0f, 1f)] private float _pitchVariation = 0.08f;

        private Coroutine _typingRoutine;

        /// <summary>Text the dialogue is written to; DialogueUI styles it per dialogue.</summary>
        public TMP_Text Text => _text;
        public bool IsTyping { get; private set; }
        public bool IsPlayingSound { get; private set; }
        AudioClip textCLip;


        private void Awake()
        {
            if (_text == null) _text = GetComponent<TMP_Text>();
            if (_text == null)
            {
                Debug.LogError("[Dialogue] DialogueTypewriter necesita un TMP_Text asignado.", this);
                enabled = false;
            }
        }

        private void OnDisable()
        {
            // Una corrutina muere con el objeto desactivado: dejamos el estado consistente.
            Stop();
        }

        /// <summary>Empieza a escribir un texto nuevo. Cancela cualquier escritura en curso.</summary>
        /// <param name="lineCharactersPerSecond">0 = velocidad por defecto.</param>
        /// <param name="typingSoundOverride">null = sonido por defecto.</param>
        public void Play(string text, float lineCharactersPerSecond, AudioClip typingSoundOverride)
        {
            Stop();
            if (_text == null) return;

            _text.text = text ?? string.Empty;
            _text.maxVisibleCharacters = 0;
            // Parseo inmediato para conocer la cantidad de caracteres visibles (sin tags de Rich Text),
            // aunque el objeto todavía esté a alpha 0 o inactivo.
            _text.ForceMeshUpdate(true, true);

            int total = _text.textInfo.characterCount;
            if (total == 0 || !isActiveAndEnabled)
            {
                ShowAll();
                IsTyping = false;
                return;
            }

            float secondsPerChar = TypewriterRules.SecondsPerCharacter(lineCharactersPerSecond, _defaultCharactersPerSecond);
            AudioClip clip = typingSoundOverride != null ? typingSoundOverride : _defaultTypingSound;
            if (typingSoundOverride!=null)
            {
                textCLip = typingSoundOverride;
            }
            IsTyping = true;
            PlayTextSound(clip);
            _typingRoutine = StartCoroutine(TypeRoutine(total, secondsPerChar, clip));
        }

        /// <summary>Muestra todo el texto de inmediato.</summary>
        public void Complete()
        {
            if (!IsTyping) return;

            StopRoutine();
            _audioSource.Stop();
            ShowAll();
            IsTyping = false;
        }

        /// <summary>Corta la escritura dejando el texto como está (para cancelar diálogos).</summary>
        public void Stop()
        {
            StopRoutine();
            _audioSource.Stop();
            IsTyping = false;
        }

        public void Clear()
        {
            Stop();
            if (_text == null) return;
            _text.text = string.Empty;
            _text.maxVisibleCharacters = 0;
        }

        private IEnumerator TypeRoutine(int total, float secondsPerChar, AudioClip clip)
        {
            TMP_CharacterInfo[] characters = _text.textInfo.characterInfo;
            int visible = 0;
            int soundCounter = 0;
            float nextDelay = secondsPerChar;
            float timer = nextDelay; // El primer carácter aparece en el mismo frame.

            while (true)
            {
                bool playedSoundThisFrame = false;
                // Puede revelar varios caracteres en un frame si la velocidad supera el framerate.
                while (visible < total && timer >= nextDelay)
                {
                    timer -= nextDelay;
                    char current = characters[visible].character;
                    visible++;

                    bool nextIsWhitespaceOrEnd = visible >= total || TypewriterRules.IsSilent(characters[visible].character);
                    nextDelay = secondsPerChar + TypewriterRules.GetExtraPause(
                        current, nextIsWhitespaceOrEnd, _punctuationPauses, _pauseOnlyBeforeWhitespace);

                    if (TypewriterRules.IsSilent(current)) continue;

                    soundCounter++;
                    if (!_audioSource.isPlaying && IsPlayingSound)
                    {
                        PlayTextSound(textCLip);
                    }

                        if (soundCounter >= _soundEveryNCharacters)
                    {
                        soundCounter = 0;
                        if (!playedSoundThisFrame)
                        {
                            //comento esto para que no se ejecute el sonido cada frame
                            //PlayTypingSound(clip);
                            playedSoundThisFrame = true;
                        }
                    }
                }

                _text.maxVisibleCharacters = visible;
                if (visible >= total) break;

                yield return null;
                timer += _useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
            }
            _audioSource.Stop();
            _typingRoutine = null;
            IsTyping = false;
        }
        private void PlayTextSound(AudioClip clip)
        {
            if (clip == null || _audioSource == null) return;
            _audioSource.pitch = _basePitch + UnityEngine.Random.Range(-_pitchVariation, _pitchVariation);
            _audioSource.PlayOneShot(clip, _volume);

            if (!IsPlayingSound)
            {
                IsPlayingSound = true;
            }

        }
        private void PlayTypingSound(AudioClip clip)
        {
            if (clip == null || _audioSource == null) return;

            _audioSource.pitch = _basePitch + UnityEngine.Random.Range(-_pitchVariation, _pitchVariation);
            _audioSource.PlayOneShot(clip, _volume);
        }

        private void ShowAll()
        {
            if (_text != null) _text.maxVisibleCharacters = _text.textInfo.characterCount;
        }

        private void StopRoutine()
        {
            if (_typingRoutine == null) return;
            StopCoroutine(_typingRoutine);
            _typingRoutine = null;
        }

        private void Reset()
        {
            _text = GetComponent<TMP_Text>();
        }
    }
}
