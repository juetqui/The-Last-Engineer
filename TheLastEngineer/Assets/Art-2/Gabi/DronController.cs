using UnityEngine;

// Hovers above the player and only moves when the player gets farther than a fixed horizontal
// distance; then it eases back to the edge of that range. Rotation is left untouched.
// Hidden while the player is dead, it reappears right above them once they respawn.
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

        transform.position = Vector3.SmoothDamp(transform.position, GetTargetPosition(), ref _velocity,
            _smoothTime, _maxSpeed);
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
        transform.position = _player.transform.position + Vector3.up * _heightOffset;
        gameObject.SetActive(true);
    }

    private Vector3 GetTargetPosition()
    {
        Vector3 playerPosition = _player.transform.position;
        Vector3 position = transform.position;

        Vector3 toDrone = new Vector3(position.x - playerPosition.x, 0f, position.z - playerPosition.z);
        Vector3 horizontal = toDrone.sqrMagnitude > _maxDistance * _maxDistance
            ? toDrone.normalized * _maxDistance
            : toDrone;

        return new Vector3(playerPosition.x + horizontal.x, playerPosition.y + _heightOffset,
            playerPosition.z + horizontal.z);
    }
}
