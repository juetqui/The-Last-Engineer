using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DialogueSystem
{
    /// <summary>
    /// Vista del diálogo: muestra una DialogueLine y hace fade in/out con un CanvasGroup.
    /// No conoce triggers, colas ni input: el DialogueManager le dice qué mostrar.
    /// El panel nunca bloquea raycasts para no interferir con el juego.
    /// </summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("Dialogue/Dialogue UI")]
    public class DialogueUI : MonoBehaviour
    {
        private const float DefaultFadeDuration = 0.2f;

        [Header("Panel")]
        [Tooltip("CanvasGroup del panel. Controla el alpha del fade.")]
        [SerializeField] private CanvasGroup _canvasGroup;

        [Header("Speaker")]
        [Tooltip("Texto del nombre del interlocutor.")]
        [SerializeField] private TextMeshProUGUI _speakerNameText;

        [Tooltip("Opcional. Objeto que contiene el nombre (placa); se oculta si la línea no tiene nombre.")]
        [SerializeField] private GameObject _speakerNameRoot;

        [Tooltip("Opcional. Imagen del retrato; se oculta si la línea no tiene retrato.")]
        [SerializeField] private Image _portraitImage;

        [Tooltip("Opcional. Objeto que contiene el retrato (marco). Vacío = se usa el de la Image.")]
        [SerializeField] private GameObject _portraitRoot;

        [Header("Body")]
        [Tooltip("Typewriter que escribe el texto del diálogo (va sobre el TextMeshProUGUI del cuerpo).")]
        [SerializeField] private DialogueTypewriter _typewriter;

        [Tooltip("Indicador de 'presioná para continuar'. Solo se ve con el texto completo y avance manual.")]
        [SerializeField] private GameObject _advanceIndicator;

        [Header("Fade")]
        [SerializeField, Min(0f)] private float _fadeInDuration = DefaultFadeDuration;
        [SerializeField, Min(0f)] private float _fadeOutDuration = DefaultFadeDuration;

        [Tooltip("Fade con tiempo no escalado (no se congela con el juego en pausa).")]
        [SerializeField] private bool _useUnscaledTime = true;

        private Coroutine _fadeRoutine;
        private bool _isOpen;

        public bool IsTyping => _typewriter != null && _typewriter.IsTyping;
        public bool IsOpen => _isOpen;

        private void Awake()
        {
            if (_canvasGroup == null || _typewriter == null)
            {
                Debug.LogError("[Dialogue] DialogueUI necesita CanvasGroup y DialogueTypewriter asignados.", this);
                enabled = false;
                return;
            }

            _canvasGroup.interactable = false;
            _canvasGroup.blocksRaycasts = false;
            SetAlpha(0f);
            SetAdvanceIndicatorVisible(false);
        }

        private void OnDisable()
        {
            // Si se desactiva a mitad de un fade, quedamos en el estado final pedido.
            if (_fadeRoutine == null) return;
            StopCoroutine(_fadeRoutine);
            _fadeRoutine = null;
            SetAlpha(_isOpen ? 1f : 0f);
        }

        public void Open()
        {
            _isOpen = true;
            FadeTo(1f, _fadeInDuration);
        }

        public void Close()
        {
            _isOpen = false;
            if (_typewriter != null) _typewriter.Stop();
            SetAdvanceIndicatorVisible(false);
            FadeTo(0f, _fadeOutDuration);
        }

        public void ShowLine(DialogueLine line)
        {
            if (line == null || _typewriter == null) return;

            SetAdvanceIndicatorVisible(false);
            ApplySpeaker(line);
            ApplyPortrait(line);
            _typewriter.Play(line.Text, line.CharactersPerSecond, line.TypingSound);
        }

        public void CompleteLine()
        {
            if (_typewriter != null) _typewriter.Complete();
        }

        public void StopTyping()
        {
            if (_typewriter != null) _typewriter.Stop();
        }

        public void SetAdvanceIndicatorVisible(bool visible)
        {
            if (_advanceIndicator != null && _advanceIndicator.activeSelf != visible)
                _advanceIndicator.SetActive(visible);
        }

        private void ApplySpeaker(DialogueLine line)
        {
            bool hasSpeaker = line.HasSpeaker;
            if (_speakerNameText != null) _speakerNameText.text = hasSpeaker ? line.SpeakerName : string.Empty;

            GameObject root = _speakerNameRoot != null ? _speakerNameRoot : (_speakerNameText != null ? _speakerNameText.gameObject : null);
            if (root != null && root.activeSelf != hasSpeaker) root.SetActive(hasSpeaker);
        }

        private void ApplyPortrait(DialogueLine line)
        {
            if (_portraitImage == null) return;

            bool hasPortrait = line.Portrait != null;
            _portraitImage.sprite = line.Portrait;

            GameObject root = _portraitRoot != null ? _portraitRoot : _portraitImage.gameObject;
            if (root.activeSelf != hasPortrait) root.SetActive(hasPortrait);
        }

        private void FadeTo(float target, float duration)
        {
            if (_canvasGroup == null) return;

            if (_fadeRoutine != null)
            {
                StopCoroutine(_fadeRoutine);
                _fadeRoutine = null;
            }

            if (duration <= 0f || !isActiveAndEnabled)
            {
                SetAlpha(target);
                return;
            }

            _fadeRoutine = StartCoroutine(FadeRoutine(target, duration));
        }

        private IEnumerator FadeRoutine(float target, float fullDuration)
        {
            float start = _canvasGroup.alpha;
            // Un fade que arranca a mitad de camino dura proporcionalmente menos.
            float duration = fullDuration * Mathf.Abs(target - start);
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += _useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
                SetAlpha(Mathf.Lerp(start, target, elapsed / duration));
                yield return null;
            }

            SetAlpha(target);
            _fadeRoutine = null;

            if (!_isOpen && _typewriter != null) _typewriter.Clear();
        }

        private void SetAlpha(float alpha)
        {
            if (_canvasGroup != null) _canvasGroup.alpha = alpha;
        }
    }
}
