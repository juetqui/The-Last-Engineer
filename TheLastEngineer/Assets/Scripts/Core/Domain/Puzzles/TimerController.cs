using UnityEngine;

public class TimerController : MonoBehaviour
{
    [SerializeField] private float _transparencyDuration = 1f;
    [SerializeField] private float _moveDuration = 0.5f;
    [Tooltip("Seconds the glitcheable stays reintegrated (still corrupted) before disintegrating again. 0 = no pause.")]
    [SerializeField] private float _transitionCD = 1f;

    public float TransparencyDuration { get; private set; }
    public float MoveDuration { get; private set; }
    public float TransitionCD { get; private set; }

    private float _baseTransparency;
    private float _baseMove;
    private float _baseTransition;

    private void Awake()
    {
        _baseTransparency = Mathf.Max(0.0001f, _transparencyDuration);
        _baseMove = Mathf.Max(0.0001f, _moveDuration);
        // No minimum floor: 0 is valid and means no pause.
        _baseTransition = Mathf.Max(0f, _transitionCD);

        TransparencyDuration = _baseTransparency;
        MoveDuration = _baseMove;
        TransitionCD = _baseTransition;
    }

    public void ResetToBaseline()
    {
        TransparencyDuration = _baseTransparency;
        MoveDuration = _baseMove;
        TransitionCD = _baseTransition;
    }
}
