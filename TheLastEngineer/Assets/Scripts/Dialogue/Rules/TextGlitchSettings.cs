using System;
using UnityEngine;

namespace DialogueSystem
{
    /// <summary>
    /// Strength and timing of the dialogue text glitch. Each DialogueData owns one; DialogueTextGlitch reads it
    /// by reference every frame, so editing the asset in Play Mode shows at once.
    /// </summary>
    [Serializable]
    public class TextGlitchSettings
    {
        public const float MaxBurstStretch = 3f;

        private const float DefaultIdlePixels = 1.5f;
        private const float DefaultJitterRate = 20f;
        private const float DefaultVerticalRatio = 0.3f;
        private const float DefaultBurstIntervalMin = 1.5f;
        private const float DefaultBurstIntervalMax = 4f;
        private const float DefaultBurstDurationMin = 0.08f;
        private const float DefaultBurstDurationMax = 0.25f;
        private const float DefaultBurstOffsetPixels = 14f;
        private const float DefaultBurstStretch = 1.35f;
        private const float DefaultSliceHeight = 0.35f;

        [Header("Constant interference")]
        [Tooltip("Max pixels each letter shifts at random.")]
        [SerializeField, Min(0f)] private float _idlePixels = DefaultIdlePixels;

        [Tooltip("Times per second the jitter changes.")]
        [SerializeField, Min(DialogueTextGlitchRules.MinJitterRate)] private float _jitterRate = DefaultJitterRate;

        [Tooltip("Vertical jitter as a fraction of the horizontal one (more sideways reads as a bad signal).")]
        [SerializeField, Range(0f, 1f)] private float _verticalRatio = DefaultVerticalRatio;

        [Header("Bursts")]
        [Tooltip("Seconds between bursts (min, max).")]
        [SerializeField] private Vector2 _burstInterval = new Vector2(DefaultBurstIntervalMin, DefaultBurstIntervalMax);

        [Tooltip("Duration of each burst (min, max).")]
        [SerializeField] private Vector2 _burstDuration = new Vector2(DefaultBurstDurationMin, DefaultBurstDurationMax);

        [Tooltip("Max pixels the slice jumps sideways at the start of a burst.")]
        [SerializeField, Min(0f)] private float _burstOffsetPixels = DefaultBurstOffsetPixels;

        [Tooltip("Horizontal stretch of each letter in the slice at the start of a burst (1 = none).")]
        [SerializeField, Range(1f, MaxBurstStretch)] private float _burstStretch = DefaultBurstStretch;

        [Tooltip("Height of the displaced slice, as a fraction of the text's height.")]
        [SerializeField, Range(0f, 1f)] private float _sliceHeight = DefaultSliceHeight;

        public float IdlePixels => _idlePixels;
        public float JitterRate => _jitterRate;
        public float VerticalRatio => _verticalRatio;
        public Vector2 BurstInterval => _burstInterval;
        public Vector2 BurstDuration => _burstDuration;
        public float BurstOffsetPixels => _burstOffsetPixels;
        public float BurstStretch => _burstStretch;
        public float SliceHeight => _sliceHeight;

        /// <summary>Keeps every range valid: no negatives, and each (min, max) pair with max ≥ min.</summary>
        public void Validate()
        {
            _idlePixels = Mathf.Max(0f, _idlePixels);
            _jitterRate = Mathf.Max(DialogueTextGlitchRules.MinJitterRate, _jitterRate);
            _verticalRatio = Mathf.Clamp01(_verticalRatio);
            _burstInterval = ValidRange(_burstInterval);
            _burstDuration = ValidRange(_burstDuration);
            _burstOffsetPixels = Mathf.Max(0f, _burstOffsetPixels);
            _burstStretch = Mathf.Clamp(_burstStretch, 1f, MaxBurstStretch);
            _sliceHeight = Mathf.Clamp01(_sliceHeight);
        }

        private static Vector2 ValidRange(Vector2 range)
        {
            float min = Mathf.Max(0f, range.x);
            return new Vector2(min, Mathf.Max(min, range.y));
        }
    }
}
