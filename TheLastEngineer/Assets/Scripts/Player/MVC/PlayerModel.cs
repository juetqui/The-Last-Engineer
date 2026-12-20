using System;
using System.Collections;
using UnityEngine;
using PrimeTween;

public class PlayerModel
{
    private CharacterController _cc = default;
    private Transform _transform = default;
    private Collider _collider = default;

    private float _moveSpeed = default, _rotSpeed = default, _teleportSpeed;
    private float _dashSpeed = default, _dashDuration = default, _dashCD = default;
    private float _coyoteTimeCounter = 0f, _coyoteTime = default;
    // Height lost to gravity since the player left the ground; a coyote-time dash gives it back.
    private float _fallenHeight = 0f;

    private float _gravity = -50f;
    private bool _isDashing = false, _canDash = true, _useGravity = true;

    private Vector3 _cinematicMovementDirection = Vector3.zero;
    private bool _isInCinematicMode = false;

    #region Teleport Variables
    private float _teleportDuration = 0.25f;
    private Vector3 _teleportStartPos;
    private Vector3 _teleportTargetPos;
    private bool _isTeleporting = false;
    #endregion

    private Vector3 _velocity = default, _cameraForward = Vector3.zero;
    private readonly PassengerDisplacement _platformDisplacement = new PassengerDisplacement();

    private readonly AnimationCurve _moveSpeedByTilt;
    private readonly float _minMoveSpeedFraction;
    private float _speedFraction = 0f;

    public bool IsDashing { get { return _isDashing; } }
    // isGrounded flickers for single frames (moving platforms, tiny downward moves); the coyote
    // window smooths it, same tolerance the dash uses.
    public bool IsGroundedWithCoyoteTime => _cc.isGrounded || _coyoteTimeCounter > 0f;
    public bool CanDash { get { return _canDash; } }
    /// <summary>Fraction (0..1) of the max move speed applied this frame; drives the walk/run blend.</summary>
    public float SpeedFraction => _speedFraction;

    public Action<float> OnDashCDStarted = delegate { };

    public PlayerModel(CharacterController cc, Transform transform, PlayerData playerData, Collider colider)
    {
        if (cc == null || transform == null || playerData == null)
            throw new System.ArgumentNullException("Dependences can not be null");

        _cc = cc;
        _transform = transform;
        _collider = colider;
        _moveSpeed = playerData.moveSpeed;
        _rotSpeed = playerData.rotSpeed;
        _teleportSpeed = playerData.teleportSpeed;
        _dashSpeed = playerData.dashSpeed;
        _dashDuration = playerData.dashDuration;
        _dashCD = playerData.dashCD;
        _coyoteTime = playerData.coyoteTime;
        _moveSpeedByTilt = playerData.MoveSpeedByTilt;
        _minMoveSpeedFraction = playerData.MinMoveSpeedFraction;
    }

    public Vector3 OnUpdate(Vector3 moveDir, Vector3 cameraForward, Vector3 cameraRight, float moveSpeed)
    {
        _moveSpeed = moveSpeed;
        _cameraForward = cameraForward;
        
        var actualMovement = MovePlayer(moveDir, _cameraForward, cameraRight);
        
        UpdateCoyoteTimer();
        
        return actualMovement;
    }
    public void SetVerticalPlatform(bool bul)
    {
        if(bul== true)
        {
            _gravity = 0;
        }
        else
        {
            _gravity = -50;
        }
    }
    private Vector3 MovePlayer(Vector3 moveDir, Vector3 cameraForward, Vector3 cameraRight)
    {
        if (_isDashing || _isTeleporting)
        {
            // The dash isn't carried by platforms (as before); drop it so it isn't applied in one lump afterwards.
            _platformDisplacement.Consume();
            _speedFraction = 0f;
            return Vector3.zero;
        }

        if (_isInCinematicMode)
            moveDir = _cinematicMovementDirection;

        // Read the stick tilt before the direction is normalized; the cinematic direction is already unit length.
        _speedFraction = AnalogMoveSpeed.Evaluate(moveDir.magnitude, _moveSpeedByTilt, _minMoveSpeedFraction);

        var actualDirection = Vector3.zero;

        if (moveDir.magnitude > 0.0001f)
        {
            cameraForward.y = 0f;
            cameraForward.Normalize();

            cameraRight.y = 0f;
            cameraRight.Normalize();

            // Only apply camera-relative movement if NOT in cinematic mode
            if (!_isInCinematicMode)
            {
                moveDir = (cameraForward * moveDir.z + cameraRight * moveDir.x).normalized;
            }

            RotatePlayer(moveDir);
            actualDirection = moveDir;
        }

        var horizontal = GetHorizontalMovement(moveDir);
        var vertical = HandleVerticalMovement();
        // The platform's displacement goes in its own Move, before the player's: isGrounded only reflects a
        // Move whose net vertical component goes down, so a single combined Move on a rising platform
        // would report "not grounded" every frame and gravity would make the player bob.
        var platformDisplacement = _platformDisplacement.Consume();
        if (platformDisplacement != Vector3.zero)
            _cc.Move(platformDisplacement);

        // Measured around this Move only, so a descending platform's displacement doesn't count as falling.
        float heightBeforeMove = _transform.position.y;
        _cc.Move(horizontal + vertical);
        _fallenHeight = _cc.isGrounded ? 0f : _fallenHeight + heightBeforeMove - _transform.position.y;
    
        return actualDirection; // Return the actual movement direction for animation
    }

    public void StopTweens()
    {
        Tween.StopAll(onTarget: _transform);
    }

    public void StartTeleport(Vector3 teleportPos, float duration)
    {
        _teleportStartPos = _transform.position;
        _teleportTargetPos = teleportPos;
        _teleportDuration = duration;
        Tween.StopAll(onTarget: _transform);

        _isTeleporting = true;

        // Con el CharacterController activo y Auto Sync Transforms apagado, cada _cc.Move() de
        // MovePlayer parte de la posición física interna (la vieja) y la vuelve a escribir en el
        // Transform, pisando el tween frame a frame. Se apaga mientras dura el desplazamiento.
        bool ccWasEnabled = _cc.enabled;
        _cc.enabled = false;

        Tween.Position(_transform, teleportPos, _teleportDuration, Ease.InOutQuad)
            .OnComplete(() =>
            {
                _transform.position = _teleportTargetPos;
                _velocity = Vector3.zero;
                _fallenHeight = 0f;
                _cc.enabled = ccWasEnabled;
                _isTeleporting = false;
                _cc.enabled = true;
            });
    }

    public bool Teleport()
    {
        return !_isTeleporting;
    }

    private Vector3 GetHorizontalMovement(Vector3 moveDir)
    {
        return moveDir.normalized * (_moveSpeed * _speedFraction * Time.deltaTime);
    }

    private Vector3 HandleVerticalMovement()
    {
        if (!_isDashing && _useGravity)
        {
            if (_cc.isGrounded) _velocity.y = -1f;
            else _velocity.y += _gravity * Time.deltaTime;
        }
        else _velocity.y = 0f;

        return _velocity * Time.deltaTime;
    }

    private void UpdateCoyoteTimer()
    {
        _coyoteTimeCounter = _cc.isGrounded ? _coyoteTime : _coyoteTimeCounter - Time.deltaTime;
    }

    public void OnPlatformMoving(Vector3 displacementPerFrame)
    {
        _platformDisplacement.Add(displacementPerFrame);
    }

    public bool CanDashWithCoyoteTime()
    {
        return (_canDash && (_cc.isGrounded || _coyoteTimeCounter > 0f));
    }

    public void SetPos(Vector3 newPos)
    {
        bool wasEnabled = _cc.enabled;
        _cc.enabled = false;
        _transform.position = newPos;
        _fallenHeight = 0f;
        _cc.enabled = wasEnabled;
    }

    // Also cancels any motion left from before the death (dash, platform teleport, fall speed), which
    // would move the player away from the checkpoint.
    public void SetRespawnPos(Vector3 respawnPos)
    {
        // A platform teleport turns the controller off until its tween ends, and it is cancelled here.
        bool wasEnabled = _cc.enabled || _isTeleporting;

        StopTweens();
        _isTeleporting = false;
        _isDashing = false;
        _velocity = Vector3.zero;
        _fallenHeight = 0f;
        _platformDisplacement.Consume();

        _cc.enabled = false;
        _transform.position = respawnPos;
        _cc.enabled = wasEnabled;
    }

    public void RotatePlayer(Vector3 rotDir)
    {
        Quaternion toRotation = Quaternion.LookRotation(rotDir.normalized, Vector3.up);
        _transform.rotation = Quaternion.Lerp(_transform.rotation, toRotation, _rotSpeed * Time.deltaTime);
    }

    public void SetGravity(bool setGravity)
    {
        _useGravity = setGravity;
    }

    public void SetCinematicMovement(Vector3 direction)
    {
        _cinematicMovementDirection = direction;
        _isInCinematicMode = true;
    }

    public void ClearCinematicMovement()
    {
        _cinematicMovementDirection = Vector3.zero;
        _isInCinematicMode = false;
    }

    public bool IsInCinematicMode()
    {
        return _isInCinematicMode;
    }

    public IEnumerator Dash(Vector3 dashDir)
    {
        if (dashDir == Vector3.zero)
            dashDir = _cameraForward;

        RotatePlayer(dashDir);
        RecoverFallenHeight();

        float dashTimer = Time.time;
        _isDashing = true;
        _canDash = false;

        float dashSpeed = _dashSpeed;

        // A respawn clears _isDashing to cut the dash short.
        while (_isDashing && Time.time < dashTimer + _dashDuration)
        {
            _cc.Move(dashDir.normalized * dashSpeed * Time.deltaTime);
            yield return null;
        }

        _isDashing = false;
    }

    // Through Move and not by writing the position, so a ceiling stops it. The fall speed is dropped
    // too: a dash that ends in the air starts falling from zero.
    private void RecoverFallenHeight()
    {
        if (_fallenHeight > 0f)
            _cc.Move(Vector3.up * _fallenHeight);

        _fallenHeight = 0f;
        _velocity.y = 0f;
    }

    public IEnumerator DashCD()
    {
        OnDashCDStarted?.Invoke(_dashCD);
        yield return new WaitForSeconds(_dashCD);
        _canDash = true;
    }
}
