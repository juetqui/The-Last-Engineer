using UnityEngine;
using UnityEngine.SocialPlatforms;

public class GlitchDeathController : MonoBehaviour
{
    public static GlitchDeathController Instance;
    
    [Header("Material del Shader Graph")]
    public Material glitchMaterial;

    [Header("Duración total del efecto (en segundos)")]
    public float glitchDuration = 2f;

    private enum Phase { Idle, In, Covered, Out }

    private static readonly int FullScreenColorId = Shader.PropertyToID("_FullScreenColor");
    private static readonly int NoGlitchInScreenId = Shader.PropertyToID("_NoGlitchInScreen");

    [Tooltip("Share of the total duration spent covering the screen.")]
    [SerializeField, Range(0f, 1f)] private float _inRatio = 0.4f;
    [Tooltip("Minimum share spent fully covered; it extends until the respawn is ready. The rest of the duration is the fade out.")]
    [SerializeField, Range(0f, 1f)] private float _holdRatio = 0.2f;

    private Phase _phase = Phase.Idle;
    // While true the effect stays fully covered until ReleaseHold (player and camera in place).
    private bool _isHolding = false;
    private float _timer = 0f;
    private int _coveredFrame;

    public bool IsPlaying => _phase != Phase.Idle;

    // True from the frame after the one that applied full coverage: that one was already rendered.
    public bool IsFullyCovered => _phase == Phase.Covered && Time.frameCount > _coveredFrame;

    void Awake()
    {
        ApplyCoverage(0f);

        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject); // Por si lo instanciás más de una vez sin querer
        }
    }

    private void OnValidate()
    {
        _holdRatio = Mathf.Min(_holdRatio, 1f - _inRatio);
    }

    // The material is a shared asset: a scene unload or leaving Play Mode mid-effect must not leave it on.
    private void OnDisable()
    {
        _phase = Phase.Idle;
        ApplyCoverage(0f);
    }

    void Update()
    {
        if (_phase == Phase.Idle) return;

        _timer += Time.deltaTime;

        switch (_phase)
        {
            case Phase.In:
                float shown = Progress(_inRatio);
                ApplyCoverage(shown);
                if (shown < 1f) return;
                _coveredFrame = Time.frameCount;
                Enter(Phase.Covered);
                break;

            case Phase.Covered:
                if (!_isHolding && Progress(_holdRatio) >= 1f) Enter(Phase.Out);
                break;

            case Phase.Out:
                float hidden = Progress(1f - _inRatio - _holdRatio);
                ApplyCoverage(1f - hidden);
                if (hidden >= 1f) Enter(Phase.Idle);
                break;
        }
    }

    // Covers the screen and keeps it covered until ReleaseHold. Ignored while already playing.
    public void TriggerGlitch()
    {
        if (IsPlaying) return;

        _isHolding = true;
        Enter(Phase.In);
    }

    // Lets the effect fade out once its minimum covered time has passed.
    public void ReleaseHold()
    {
        _isHolding = false;
    }

    private void Enter(Phase phase)
    {
        _phase = phase;
        _timer = 0f;
    }

    private float Progress(float ratio)
    {
        float duration = glitchDuration * ratio;
        return duration <= 0f ? 1f : Mathf.Clamp01(_timer / duration);
    }

    private void ApplyCoverage(float coverage)
    {
        DeathGlitchCoverage.Evaluate(coverage, out float fullScreenColor, out float noGlitchInScreen);
        glitchMaterial.SetFloat(FullScreenColorId, fullScreenColor);
        glitchMaterial.SetFloat(NoGlitchInScreenId, noGlitchInScreen);
    }
}
