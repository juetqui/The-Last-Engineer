using PrimeTween;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Fades the Image on this GameObject in or out.</summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(Image))]
public class ImageFade : MonoBehaviour
{
    public static ImageFade Instance;
 
    private const float TransparentAlpha = 0f;
    private const float OpaqueAlpha = 1f;
    private const float MinDuration = 0.01f;

    [SerializeField] private Ease _easeType = Ease.InOutSine;
    [SerializeField, Min(MinDuration)] private float _easeTime = 0.5f;
    [Tooltip("Keeps fading with the game paused (Time.timeScale = 0).")]
    [SerializeField] private bool _useUnscaledTime = true;

    private Image _image;
    private Tween _tween;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    /// <summary>true fades in (to alpha 1), false fades out (to alpha 0), from the current alpha.</summary>
    public void Fade(bool fadeIn)
    {
        // Resolved here, not in Awake, so it also works before this object's Awake has run.
        if (_image == null) _image = GetComponent<Image>();

        _tween.Stop();

        var targetAlpha = fadeIn ? OpaqueAlpha : TransparentAlpha;
        if (Mathf.Approximately(_image.color.a, targetAlpha)) return;

        _tween = Tween.Alpha(_image, targetAlpha, _easeTime, _easeType, useUnscaledTime: _useUnscaledTime);
    }
}
