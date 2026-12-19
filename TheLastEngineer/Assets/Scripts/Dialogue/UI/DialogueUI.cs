using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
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

        [Tooltip("Optional. Background Image of the dialogue panel, restyled per dialogue. Empty = the Image on the CanvasGroup's object.")]
        [SerializeField, FormerlySerializedAs("_panelImage")] private Image _dialoguePanelImage;

        [Tooltip("Optional. Glitch effect of the dialogue panel; per-dialogue materials go through it so the glitch keeps animating. " +
                 "Empty = the UIGlitchPanel on the Dialogue Panel Image, if any.")]
        [SerializeField] private UIGlitchPanel _dialoguePanelGlitch;

        [Tooltip("Optional. Frame Image around the portrait, restyled per dialogue. Empty = the Image on Portrait Root.")]
        [SerializeField] private Image _portraitBorderImage;

        [Tooltip("Optional. Background Image behind the portrait (BG_Portrait), restyled per dialogue. Empty = not restyled.")]
        [SerializeField] private Image _portraitBackgroundImage;

        [Tooltip("Optional. Glitch effect of the portrait background; per-dialogue materials go through it so the glitch keeps animating. " +
                 "Empty = the UIGlitchPanel on the Portrait Background Image, if any.")]
        [SerializeField] private UIGlitchPanel _portraitBackgroundGlitch;

        [Header("Speaker")]
        [Tooltip("Texto del nombre del interlocutor.")]
        [SerializeField] private TextMeshProUGUI _speakerNameText;

        [Tooltip("Optional. Glitch distortion of the speaker name, on with the body's. Empty = the Dialogue Text Glitch on the speaker name text, if any.")]
        [SerializeField] private DialogueTextGlitch _speakerGlitch;

        [Tooltip("Opcional. Objeto que contiene el nombre (placa); se oculta si la línea no tiene nombre.")]
        [SerializeField] private GameObject _speakerNameRoot;

        [Tooltip("Opcional. Imagen del retrato; se oculta si la línea no tiene retrato.")]
        [SerializeField] private Image _portraitImage;

        [Tooltip("Opcional. Objeto que contiene el retrato (marco). Vacío = se usa el de la Image.")]
        [SerializeField] private GameObject _portraitRoot;

        [Header("Body")]
        [Tooltip("Typewriter que escribe el texto del diálogo (va sobre el TextMeshProUGUI del cuerpo).")]
        [SerializeField] private DialogueTypewriter _typewriter;

        [Tooltip("Optional. Glitch distortion of the body text, turned on by dialogues that ask for it. " +
                 "Empty = the Dialogue Text Glitch on the typewriter's text, if any.")]
        [SerializeField] private DialogueTextGlitch _textGlitch;

        [Tooltip("Indicador de 'presioná para continuar'. Solo se ve con el texto completo y avance manual.")]
        [SerializeField] private GameObject _advanceIndicator;

        [Header("Fade")]
        [SerializeField, Min(0f)] private float _fadeInDuration = DefaultFadeDuration;
        [SerializeField, Min(0f)] private float _fadeOutDuration = DefaultFadeDuration;

        [Tooltip("Fade con tiempo no escalado (no se congela con el juego en pausa).")]
        [SerializeField] private bool _useUnscaledTime = true;

        private Coroutine _fadeRoutine;
        private bool _isOpen;

        // Style the prefab ships with; a dialogue that leaves a style field empty goes back to it.
        private TMP_FontAsset _defaultBodyFont;
        private Sprite _defaultDialoguePanelSprite;
        private Sprite _defaultPortraitBorderSprite;
        // Only used without a UIGlitchPanel; with one, its DefaultSourceMaterial is the default.
        private Material _defaultDialoguePanelMaterial;
        private Sprite _defaultPortraitBackgroundSprite;
        // Only used without a UIGlitchPanel on BG_Portrait; with one, its DefaultSourceMaterial is the default.
        private Material _defaultPortraitBackgroundMaterial;

        // Set per dialogue: with a portrait background material, the frame shows even on lines without a portrait.
        private bool _alwaysShowPortraitFrame;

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
            CacheDefaultStyle();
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
            SetTextGlitch(null);
            SetAdvanceIndicatorVisible(false);
            FadeTo(0f, _fadeOutDuration);
        }

        /// <summary>
        /// Applies the dialogue's body font, panel and portrait sprites/materials and text glitch,
        /// or the defaults where it leaves them empty.
        /// </summary>
        public void ApplyStyle(DialogueData data)
        {
            TMP_Text body = _typewriter != null ? _typewriter.Text : null;
            if (body != null)
            {
                TMP_FontAsset font = data != null && data.BodyFont != null ? data.BodyFont : _defaultBodyFont;
                if (font != null && body.font != font) body.font = font;
            }

            ApplySprite(_dialoguePanelImage, data != null ? data.DialoguePanelSprite : null, _defaultDialoguePanelSprite);
            ApplySprite(_portraitBorderImage, data != null ? data.PortraitBorderSprite : null, _defaultPortraitBorderSprite);
            ApplySprite(_portraitBackgroundImage, data != null ? data.PortraitBackgroundSprite : null, _defaultPortraitBackgroundSprite);
            ApplyMaterial(_dialoguePanelImage, _dialoguePanelGlitch,
                data != null ? data.DialoguePanelMaterial : null, _defaultDialoguePanelMaterial);
            ApplyMaterial(_portraitBackgroundImage, _portraitBackgroundGlitch,
                data != null ? data.PortraitBackgroundMaterial : null, _defaultPortraitBackgroundMaterial);
            _alwaysShowPortraitFrame = data != null && data.PortraitBackgroundMaterial != null;

            SetTextGlitch(data != null && data.GlitchText ? data.TextGlitchSettings : null);
        }

        // Body and speaker name share the dialogue's settings by reference, so live edits reach both.
        private void SetTextGlitch(TextGlitchSettings settings)
        {
            if (_textGlitch != null) _textGlitch.SetSettings(settings);
            if (_speakerGlitch != null) _speakerGlitch.SetSettings(settings);
        }

        // fallback is only used without a glitch; with one, its DefaultSourceMaterial is the default.
        private static void ApplyMaterial(Image image, UIGlitchPanel glitch, Material custom, Material fallback)
        {
            if (glitch != null)
            {
                // The glitch owns the Image's material (it animates a copy), so the swap goes through it.
                glitch.SetSourceMaterial(custom != null ? custom : glitch.DefaultSourceMaterial);
                return;
            }

            if (image == null) return;

            Material material = custom != null ? custom : fallback;
            if (material != null && image.material != material) image.material = material;
        }

        private static void ApplySprite(Image image, Sprite custom, Sprite fallback)
        {
            if (image == null) return;

            Sprite sprite = custom != null ? custom : fallback;
            if (sprite != null && image.sprite != sprite) image.sprite = sprite;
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

        private void CacheDefaultStyle()
        {
            if (_dialoguePanelImage == null) _dialoguePanelImage = _canvasGroup.GetComponent<Image>();
            if (_dialoguePanelImage != null)
            {
                _defaultDialoguePanelSprite = _dialoguePanelImage.sprite;
                if (_dialoguePanelGlitch == null) _dialoguePanelGlitch = _dialoguePanelImage.GetComponent<UIGlitchPanel>();
                // Without a glitch, the Image's material is the default; with one, the glitch keeps it.
                if (_dialoguePanelGlitch == null) _defaultDialoguePanelMaterial = _dialoguePanelImage.material;
            }

            if (_portraitBorderImage == null && _portraitRoot != null) _portraitBorderImage = _portraitRoot.GetComponent<Image>();
            if (_portraitBorderImage != null) _defaultPortraitBorderSprite = _portraitBorderImage.sprite;

            if (_portraitBackgroundImage != null)
            {
                _defaultPortraitBackgroundSprite = _portraitBackgroundImage.sprite;
                if (_portraitBackgroundGlitch == null) _portraitBackgroundGlitch = _portraitBackgroundImage.GetComponent<UIGlitchPanel>();
                if (_portraitBackgroundGlitch == null) _defaultPortraitBackgroundMaterial = _portraitBackgroundImage.material;
            }

            TMP_Text body = _typewriter.Text;
            if (body != null)
            {
                _defaultBodyFont = body.font;
                if (_textGlitch == null) _textGlitch = body.GetComponent<DialogueTextGlitch>();
            }

            if (_speakerGlitch == null && _speakerNameText != null)
                _speakerGlitch = _speakerNameText.GetComponent<DialogueTextGlitch>();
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
            // Hidden without a sprite so an empty Image doesn't draw a white box over the frame/background.
            _portraitImage.enabled = hasPortrait;

            GameObject root = _portraitRoot != null ? _portraitRoot : _portraitImage.gameObject;
            bool showRoot = hasPortrait || _alwaysShowPortraitFrame;
            if (root.activeSelf != showRoot) root.SetActive(showRoot);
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
