using UnityEngine;
using System.Linq;
using System.Collections.Generic;
using PrimeTween;

[System.Serializable]
public class StationsStops
{
    public Transform Position;
    public bool IsStation;
}

[DefaultExecutionOrder(ExecutionOrder.Platform)]
public class PlatformController : MonoBehaviour
{
    [Header("Configuraci�n")]
    [Tooltip("Seconds every trip to the next station takes, acceleration and braking included, whatever its length.")]
    [SerializeField] private float _moveTime = 2f;
    [SerializeField] private float _waitCD = 1f;
    [Tooltip("Speed curve of every trip: an InOut ease accelerates on leaving and brakes on arriving.")]
    [SerializeField] private Ease _travelEase = Ease.InOutSine;
    [SerializeField] private Connection _connection = default;
    [SerializeField] private StationsStops[] _positions2;

    public Dictionary<Vector3, bool> myDictionary;
    // Route points without duplicate positions, in route order (aligned with Route's indices).
    private StationsStops[] _stops;
    private bool[] _isStation;
    private Transform _targetStation;
    private IMovablePassenger _passenger;
    private IPlatformState _state;
    private PlatformStateMachine _fsm;
    private GlitchState _requiredLevel = GlitchState.Clean;
    private Coroutine _changingColor = null;
    private PlayerController _player = default;
    private Tween _tween = default;
    private readonly PlatformTrip _trip = new PlatformTrip();
    private float _tripProgress;
    // Route advances from the trip's first point to its last one; NoStation when the route has no station
    // and the trip is a single segment.
    private int _tripSteps;
    private bool _hasTravelled;

    public bool isReversed;
    public bool isVertical;

    /// <summary>A connection with the required level powered the platform on (also on scene load, for connections that start plugged).</summary>
    public event System.Action PoweredOn;

    /// <summary>The platform came to rest unpowered: it entered the Inactive state (after ToStop, or straight from Waiting).</summary>
    public event System.Action BecameInactive;

    /// <summary>The player got on (true) or off (false): trigger exit, death on the platform, or the platform being destroyed.</summary>
    public event System.Action<bool> PassengerChanged;

    /// <summary>The platform started travelling (Moving; stays true while decelerating in ToStop) or came to rest (Waiting/Inactive).</summary>
    public event System.Action<bool> MovingChanged;

    /// <summary>The connection stopped powering the platform (unplugged or wrong level). It may still be travelling to its target.</summary>
    public event System.Action PoweredOff;

    /// <summary>The platform arrived at a station and stopped there while powered.</summary>
    public event System.Action<Transform> StationReached;

    /// <summary>The station the platform is heading to changed (always raised after arriving at a station). Null when the route has none.</summary>
    public event System.Action<Transform> TargetStationChanged;

    public float MoveTime => _moveTime;
    public float WaitCD => _waitCD;
    public float WaitTimer { get; set; }

    /// <summary>A connection with the required level is powering the platform.</summary>
    public bool IsPowered { get; private set; }

    /// <summary>The connection that powers the platform (available before Awake). Null when it has none.</summary>
    public Connection Connection => _connection;

    /// <summary>The glitch level its connection needs to power it (available before Awake). Clean without a connection.</summary>
    public GlitchState RequiredLevel => _connection != null ? _connection.RequiredLevel : GlitchState.Clean;

    public IMovablePassenger Passenger => _passenger;
    public PlatformMotor Motor { get; private set; }
    public RouteManager Route { get; private set; }
    public Vector3 CurrentTarget => Route.CurrentPoint;

    /// <summary>The route as serialized in the Inspector (available before Awake).</summary>
    public IReadOnlyList<StationsStops> Stops => _positions2;

    /// <summary>The station the platform is heading to, or null when the route has none.</summary>
    public Transform TargetStation => _targetStation;

    private void Awake()
    {
        myDictionary = new Dictionary<Vector3, bool>();
        var uniqueStops = new List<StationsStops>(_positions2.Length);

        for(int i = 0; i < _positions2.Length; i++)
        {
            StationsStops stop = _positions2[i];

            if (stop == null || stop.Position == null)
            {
                Debug.LogWarning($"{nameof(PlatformController)} on '{name}' has an empty route point at {i}; skipping it.", this);
                continue;
            }

            if (myDictionary.ContainsKey(stop.Position.position)) continue;

            myDictionary.Add(stop.Position.position, stop.IsStation);
            uniqueStops.Add(stop);
        }

        _stops = uniqueStops.ToArray();
        _isStation = _stops.Select(s => s.IsStation).ToArray();

        Route = new RouteManager(myDictionary.Keys.ToArray(),this);
        _targetStation = StopAt(Route.NextStation(_isStation));
        Motor = new PlatformMotor(KinematicBody.Ensure(gameObject), transform);

        if (_connection != null)
            _connection.OnInitialized += Initialize;
    }

    private void Initialize()
    {
        _connection.OnNodeConnected += OnConnectionChanged;
        _requiredLevel = _connection.RequiredLevel;
        _fsm = new PlatformStateMachine(this, _connection.StartsConnected);
        SetPositiveFeedback(_connection.StartsConnected);
    }

    private void OnDestroy()
    {
        _tween.Stop();
        ReleasePassenger();

        if (_connection != null)
            _connection.OnNodeConnected -= OnConnectionChanged;
    }


    private void Update()
    {
        if (!Route.IsValid) return;
        _fsm?.Tick(Time.deltaTime);
    }

    public void SetPositiveFeedback(bool Active)
    {
        //refuerzoPositivo.SetActive(Active);

        if (_changingColor != null) StopCoroutine(_changingColor);

        Color targetColor = Active ? Color.cyan : Color.black;
        //_changingColor = StartCoroutine(ChangeColor(targetColor));
    }

    /* -------------------- Eventos externos -------------------- */
    private void OnConnectionChanged(GlitchState type, bool active)
    {
        bool canMove = (type == _requiredLevel) && active;
        IsPowered = canMove;

        SetPositiveFeedback(canMove);

        if (canMove)
        {
            // A trip under way just keeps going. At rest, the first activation leaves at once; after any
            // trip the platform sits at a station and waits there before leaving.
            if (_fsm.Current == _fsm.Inactive)
            {
                if (_hasTravelled)
                    _fsm.ToWaiting();
                else
                    _fsm.ToMoving();
            }

            PoweredOn?.Invoke();
        }
        else
        {
            // A trip under way always finishes with its normal curve; it comes to rest on arrival.
            if (_fsm.Current != _fsm.Moving)
                _fsm.ToInactive();

            PoweredOff?.Invoke();
        }
    }

    private Transform StopAt(int index)
    {
        return index >= 0 && index < _stops.Length ? _stops[index].Position : null;
    }

    /* -------------------- API interna usada por los estados -------------------- */
    #region
    /// <param name="notifyTarget">Raise <see cref="TargetStationChanged"/> even if the target is the same station (heading back to it).</param>
    public void AdvanceRoute(bool notifyTarget = false)
    {
        Route.Advance();

        Transform target = StopAt(Route.NextStation(_isStation));
        if (target == _targetStation && !notifyTarget) return;

        _targetStation = target;
        TargetStationChanged?.Invoke(target);
    }

    /// <summary>
    /// Starts a trip from where the platform is to the next station (through the waypoints before it), or to
    /// the next route point when the route has no station. It always takes <see cref="MoveTime"/> with the
    /// same eased curve, so every trip accelerates on leaving and brakes on arriving.
    /// </summary>
    public void BeginTrip()
    {
        CancelTripTween();
        _hasTravelled = true;

        int steps = Route.StepsToNextStation(_isStation);
        _tripSteps = steps;

        _trip.Begin(transform.position);
        Route.AppendPath(_trip, steps == RouteStep.NoStation ? 0 : steps);

        if (_trip.IsEmpty)
        {
            // Already on its target (e.g. it starts on a station): arrive this frame, as before.
            _tripProgress = 1f;
            return;
        }

        _tripProgress = 0f;
        _tween = Tween.Custom(this, 0f, 1f, Mathf.Max(MinMoveTime, _moveTime),
            (platform, progress) => platform._tripProgress = progress, _travelEase);
    }

    /// <summary>Moves the platform along the trip for this frame. True once it is on the trip's end.</summary>
    public bool TravelStep()
    {
        Motor.MoveTo(_trip.PositionAt(_tripProgress), ActivePassenger);
        return _tripProgress >= 1f;
    }

    /// <summary>
    /// Ends the trip on its last point: walks the route through the waypoints it passed, then waits at the
    /// station while powered, or comes to rest when the power went off during the trip.
    /// </summary>
    public void CompleteTrip()
    {
        CancelTripTween();

        bool atStation = _tripSteps != RouteStep.NoStation;

        for (int i = 0; i < _tripSteps; i++)
            Route.Advance();

        if (!IsPowered)
        {
            _fsm.ToInactive();
            AdvanceRoute();
            return;
        }

        if (!atStation)
        {
            // A route without stations never stops: the next segment starts right away.
            AdvanceRoute();
            BeginTrip();
            return;
        }

        StationReached?.Invoke(StopAt(Route.CurrentIndex));
        _fsm.ToWaiting();
        AdvanceRoute(notifyTarget: true);
    }

    public void NotifyInactive()
    {
        BecameInactive?.Invoke();
    }

    public void NotifyMoving(bool isMoving)
    {
        MovingChanged?.Invoke(isMoving);
    }

    public void BeginWait()
    {
        WaitTimer = _waitCD;
    }

    public void StopPassenger()
    {
        if (_passenger == null) return;

        Motor.Stop(ActivePassenger);
    }

    // The passenger is always the player; a destroyed player must not be called through the interface.
    private IMovablePassenger ActivePassenger => _player == null ? null : _passenger;

    // PrimeTween rejects a zero duration; a trip this short is a snap anyway.
    private const float MinMoveTime = 0.01f;

    private void CancelTripTween()
    {
        _tween.Stop();
    }
    #endregion

    // Releases the rider for every way of getting off: leaving the trigger, dying on the platform, or the
    // platform being destroyed. Restores gravity a vertical platform switched off.
    private void ReleasePassenger()
    {
        // C# null check on the interface: a destroyed player still counts as a rider to release.
        bool hadPassenger = _passenger != null;

        if (_player != null)
        {
            _player.OnPlatformMoving(Vector3.zero);

            if (isVertical)
                _player.SetVerticalPlatform(false);

            _player.OnDied -= ReleasePassenger;
        }

        _player = null;
        _passenger = null;

        if (hadPassenger)
            PassengerChanged?.Invoke(false);
    }

    private void OnTriggerEnter(Collider coll)
    {
        if (coll.TryGetComponent(out IMovablePassenger passenger))
        {
            if (passenger is not PlayerController player || player.IsDead)
            {
                ReleasePassenger();
                return;
            }

            // A second collider of the same player (or of this platform's compound) must not subscribe twice.
            if (player == _player) return;

            ReleasePassenger();
            _passenger = passenger;
            _player = player;
            if (isVertical)
            {
                _player.SetVerticalPlatform(true);
            }
            _player.OnDied += ReleasePassenger;
            PassengerChanged?.Invoke(true);
        }
    }

    private void OnTriggerExit(Collider coll)
    {
        if (coll.TryGetComponent(out IMovablePassenger passenger) && _passenger == passenger)
            ReleasePassenger();
    }
}