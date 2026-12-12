using UnityEngine;
using UnityEngine.SceneManagement;
using PrimeTween;

/// <summary>
/// Main menu camera: moves between the menu pages' poses and asks <see cref="LevelLoader"/> for the
/// level once the camera reaches the level pose. Pages, fades and loading screens are not its job.
/// </summary>
public class MainMenu : MonoBehaviour
{
    [Header("Tween Transition")]
    [SerializeField] private Ease _tweentype = Ease.InOutSine;
    [SerializeField] private float _duration = 1f;

    [SerializeField] private Transform _startPos = default;

    private string _targetLevel = "";
    private bool _isMoving;
    private bool _isLeaving;

    void Start()
    {
        MoveToPos(_startPos);
    }

    /// <summary>Button target: moves the camera to a page pose. Ignored while the camera is moving.</summary>
    public void MoveToPos(Transform newPos)
    {
        if (_isMoving || _isLeaving || newPos == null) return;

        MoveCamera(newPos).OnComplete(this, menu => menu._isMoving = false, warnIfTargetDestroyed: false);
    }

    /// <summary>Button target: moves the camera to the level pose and loads the target level on arrival.</summary>
    public void MoveToPosAndFade(Transform newPos)
    {
        // Leaving to a level: a second click (or any other page) must not start another move.
        if (_isMoving || _isLeaving || newPos == null) return;
        _isLeaving = true;

        MoveCamera(newPos).OnComplete(this, menu => menu.LoadTargetLevel(), warnIfTargetDestroyed: false);
    }

    public void SetTargetLevel(string targetLevel)
    {
        _targetLevel = targetLevel;
    }

    public void Quit()
    {
        Application.Quit();
    }

    private void OnDestroy()
    {
        Tween.StopAll(onTarget: transform);
    }

    private Tween MoveCamera(Transform pose)
    {
        _isMoving = true;

        Tween.StopAll(onTarget: transform);
        Tween.Rotation(transform, pose.rotation, _duration, _tweentype);
        return Tween.Position(transform, pose.position, _duration, _tweentype);
    }

    private void LoadTargetLevel()
    {
        _isMoving = false;

        if (string.IsNullOrEmpty(_targetLevel))
        {
            Debug.LogError($"{nameof(MainMenu)}: no target level set; call SetTargetLevel before MoveToPosAndFade.", this);
            _isLeaving = false;
            return;
        }

        if (LevelLoader.Instance == null)
        {
            Debug.LogError($"{nameof(MainMenu)}: no {nameof(LevelLoader)} in the scene; loading '{_targetLevel}' without a loading screen.", this);
            SceneManager.LoadScene(_targetLevel);
            return;
        }

        LevelLoader.Instance.SetScene(_targetLevel);
    }
}
