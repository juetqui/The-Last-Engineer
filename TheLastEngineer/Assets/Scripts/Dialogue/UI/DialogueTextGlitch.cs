using TMPro;
using UnityEngine;

namespace DialogueSystem
{
    /// <summary>
    /// Glitch distortion on a dialogue text (body or speaker name): constant per-letter jitter plus random bursts
    /// where a horizontal slice of the text jumps sideways and stretches. Moves TextMeshPro vertices only, so it
    /// works with the typewriter (only letters already written are touched).
    /// Strength comes from the current dialogue's TextGlitchSettings, read by reference every frame so edits to the
    /// DialogueData in Play Mode show at once. Idle while DialogueUI gives it no settings.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(TMP_Text))]
    [AddComponentMenu("Dialogue/Dialogue Text Glitch")]
    public class DialogueTextGlitch : MonoBehaviour
    {
        private const int VerticesPerCharacter = 4;
        private const float Half = 0.5f;

        [Tooltip("Keeps glitching with the game paused (Time.timeScale = 0).")]
        [SerializeField] private bool _useUnscaledTime = true;

        private TMP_Text _text;
        private TextGlitchSettings _settings;
        private Vector2 _scheduledInterval;
        private float _nextBurstTime;
        private float _burstStart;
        private float _burstEnd;
        private float _sliceMin;
        private float _sliceMax;
        private float _burstDirection;

        public bool IsActive => _settings != null;

        private float Now => _useUnscaledTime ? Time.unscaledTime : Time.time;

        private void Awake()
        {
            _text = GetComponent<TMP_Text>();
        }

        /// <summary>Glitches with these settings; null turns it off and restores the text's original geometry.</summary>
        public void SetSettings(TextGlitchSettings settings)
        {
            if (_settings == settings) return;

            bool wasActive = _settings != null;
            _settings = settings;

            if (settings != null)
            {
                _burstEnd = _burstStart = 0f;
                ScheduleNextBurst(Now);
            }
            else if (wasActive && _text != null && isActiveAndEnabled)
            {
                _text.ForceMeshUpdate();
            }
        }

        private void LateUpdate()
        {
            if (_settings == null || _text == null) return;

            float now = Now;
            // An interval edited live takes effect now instead of after the burst already scheduled.
            if (_settings.BurstInterval != _scheduledInterval) ScheduleNextBurst(now);
            if (now >= _nextBurstTime) StartBurst(now);

            // Rebuild from the clean layout every frame, then displace; keeps the typewriter's visible count.
            _text.ForceMeshUpdate();
            TMP_TextInfo info = _text.textInfo;
            int count = Mathf.Min(info.characterCount, _text.maxVisibleCharacters);
            if (count <= 0) return;

            int step = DialogueTextGlitchRules.JitterStep(now, _settings.JitterRate);
            float burst = DialogueTextGlitchRules.BurstStrength(now, _burstStart, _burstEnd);

            for (int i = 0; i < count; i++)
            {
                TMP_CharacterInfo character = info.characterInfo[i];
                if (!character.isVisible) continue;

                Vector3[] vertices = info.meshInfo[character.materialReferenceIndex].vertices;
                int first = character.vertexIndex;

                Vector2 offset = DialogueTextGlitchRules.JitterOffset(i, step, _settings.IdlePixels, _settings.VerticalRatio);
                float stretch = 1f;

                // TMP quad order: 0 bottom-left, 1 top-left, 2 top-right, 3 bottom-right.
                float centerY = (vertices[first].y + vertices[first + 1].y) * Half;
                if (burst > 0f && DialogueTextGlitchRules.IsInSlice(centerY, _sliceMin, _sliceMax))
                {
                    offset.x += _burstDirection * _settings.BurstOffsetPixels * burst;
                    stretch = Mathf.Lerp(1f, _settings.BurstStretch, burst);
                }

                float centerX = (vertices[first].x + vertices[first + 2].x) * Half;
                for (int v = first; v < first + VerticesPerCharacter; v++)
                {
                    Vector3 vertex = vertices[v];
                    vertex.x = centerX + (vertex.x - centerX) * stretch + offset.x;
                    vertex.y += offset.y;
                    vertices[v] = vertex;
                }
            }

            _text.UpdateVertexData(TMP_VertexDataUpdateFlags.Vertices);
        }

        private void StartBurst(float now)
        {
            Vector2 duration = _settings.BurstDuration;
            _burstStart = now;
            _burstEnd = now + Random.Range(duration.x, duration.y);
            _burstDirection = Random.value < Half ? -1f : 1f;

            Rect rect = _text.rectTransform.rect;
            float sliceHalf = rect.height * _settings.SliceHeight * Half;
            float center = Random.Range(rect.yMin + sliceHalf, rect.yMax - sliceHalf);
            _sliceMin = center - sliceHalf;
            _sliceMax = center + sliceHalf;

            ScheduleNextBurst(_burstEnd);
        }

        private void ScheduleNextBurst(float from)
        {
            _scheduledInterval = _settings.BurstInterval;
            _nextBurstTime = from + Random.Range(_scheduledInterval.x, _scheduledInterval.y);
        }
    }
}
