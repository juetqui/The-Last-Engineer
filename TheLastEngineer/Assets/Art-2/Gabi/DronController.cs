using System.Collections.Generic;
using UnityEngine;

// Hovers above the player and only moves when the player gets farther than a fixed horizontal
// distance; then it eases back to the edge of that range. Rotation is left untouched.
// Hidden while the player is dead, it reappears right above them once they respawn.
// A vertical flight offset (set by DronOverviewFlight) is added on top of the follow position,
// outside the smoothing, so the flight curve is followed exactly.
// Presence (set by DronOverviewAnimator) blends the drone between the player's pivot (0) and its
// follow position (1), and its scale by a fraction of its original scale.
// Several systems can ask to hide its renderers and lights; it stays hidden while any of them does.
public class DronController : MonoBehaviour
{
    private const float DefaultMaxDistance = 3f;
    private const float DefaultHeightOffset = 2f;
    private const float DefaultSmoothTime = 0.3f;
    private const float DefaultMaxSpeed = 10f;

    [Tooltip("Horizontal distance (XZ) to the player the drone tolerates before following.")]
    [SerializeField, Min(0f)] private float _maxDistance = DefaultMaxDistance;
    [Tooltip("Height above the player's position the drone flies at.")]
    [SerializeField] private float _heightOffset = DefaultHeightOffset;
    [Tooltip("Approximate time (seconds) to reach the target position.")]
    [SerializeField, Min(0.01f)] private float _smoothTime = DefaultSmoothTime;
    [Tooltip("Top speed (m/s) while catching up.")]
    [SerializeField, Min(0f)] private float _maxSpeed = DefaultMaxSpeed;

    private PlayerController _player;
    private Vector3 _velocity;
    // Where the follow logic keeps the drone, without the flight offset.
    private Vector3 _followPosition;
    private float _flightHeight;
    // 1 = at the follow position (default, so the drone follows as usual without a presence driver).
    private float _presence = 1f;

    private bool _hasOriginalScale;
    private Vector3 _originalScale;

    private RenderVisibilityToggle _visibility;
    private readonly HashSet<object> _hideOwners = new HashSet<object>();

    /// <summary>Extra height (m) above the follow position; 0 = normal hover.</summary>
    public void SetFlightHeight(float height)
    {
        _flightHeight = height;
    }

    /// <summary>
    /// presence: 0 = on the player's pivot, 1 = at the follow position.
    /// scaleMultiplier: fraction of the drone's original scale.
    /// </summary>
    public void SetPresence(float presence, float scaleMultiplier)
    {
        CacheOriginalScale();
        _presence = Mathf.Clamp01(presence);
        transform.localScale = _originalScale * Mathf.Max(0f, scaleMultiplier);
    }

    /// <summary>Asks (or stops asking) to hide the drone's renderers and lights, keyed by owner.</summary>
    public void SetHidden(object owner, bool hidden)
    {
        if (owner == null) return;

        // Lazy: other components may call this from their OnEnable before this Awake ran.
        _visibility ??= new RenderVisibilityToggle(gameObject);

        if (hidden) _hideOwners.Add(owner);
        else _hideOwners.Remove(owner);

        if (_hideOwners.Count > 0) _visibility.Hide();
        else _visibility.Show();
    }

    private void Awake()
    {
        _followPosition = transform.position;
        CacheOriginalScale();
        _visibility ??= new RenderVisibilityToggle(gameObject);
    }

    // Lazy: SetPresence may arrive before this Awake ran; capture before anything rescales it.
    private void CacheOriginalScale()
    {
        if (_hasOriginalScale) return;
        _originalScale = transform.localScale;
        _hasOriginalScale = true;
    }

    private void Start()
    {
        _player = PlayerController.Instance;
        if (_player == null)
        {
            Debug.LogError($"{nameof(DronController)}: no {nameof(PlayerController)} in the scene; the drone won't follow.", this);
            enabled = false;
            return;
        }

        _player.OnDied += HandleDied;
        _player.OnRespawned += HandleRespawned;
    }

    private void OnDestroy()
    {
        if (_player == null) return;
        _player.OnDied -= HandleDied;
        _player.OnRespawned -= HandleRespawned;
    }

    // LateUpdate: follow the player's position after it moved this frame.
    private void LateUpdate()
    {
        if (_player == null) return;

        _followPosition = Vector3.SmoothDamp(_followPosition, GetTargetPosition(), ref _velocity,
            _smoothTime, _maxSpeed);

        Vector3 pivot = _player.transform.position;
        transform.position = Vector3.Lerp(pivot, _followPosition, _presence) +
            Vector3.up * _flightHeight;
    }

    // Hidden while dead so it doesn't fly across the map to the checkpoint behind the death effect.
    private void HandleDied()
    {
        gameObject.SetActive(false);
    }

    // C# events still reach an inactive GameObject, so this brings it back.
    private void HandleRespawned()
    {
        if (_player == null) return;

        _velocity = Vector3.zero;
        _flightHeight = 0f;
        _followPosition = _player.transform.position + Vector3.up * _heightOffset;
        transform.position = _followPosition;
        gameObject.SetActive(true);
    }

    private Vector3 GetTargetPosition()
    {
        Vector3 playerPosition = _player.transform.position;
        Vector3 position = _followPosition;

        Vector3 toDrone = new Vector3(position.x - playerPosition.x, 0f, position.z - playerPosition.z);
        Vector3 horizontal = toDrone.sqrMagnitude > _maxDistance * _maxDistance
            ? toDrone.normalized * _maxDistance
            : toDrone;

        return new Vector3(playerPosition.x + horizontal.x, playerPosition.y + _heightOffset,
            playerPosition.z + horizontal.z);
    }
}
