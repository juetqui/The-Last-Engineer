using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace DialogueSystem
{
    /// <summary>
    /// Zona que dispara un diálogo cuando entra el Player. Se agrega a cualquier GameObject con un
    /// Collider marcado como Is Trigger. Todo el estado de ejecución (usado, cooldown, pedido en curso)
    /// vive acá, nunca en el DialogueData.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Collider))]
    [AddComponentMenu("Dialogue/Dialogue Trigger")]
    public class DialogueTrigger : MonoBehaviour
    {
        private const string DefaultPlayerTag = "Player";

        private enum TriggerState { Idle, WaitingDelay, Requested }

        [Header("Dialogue")]
        [Tooltip("Diálogo que se reproduce. El mismo asset puede usarse en varios triggers.")]
        [SerializeField] private DialogueData _dialogue;

        [Tooltip("Mayor número = mayor prioridad. Ordena la cola y decide interrupciones.")]
        [SerializeField] private int _priority;

        [Header("Activation")]
        [Tooltip("Se dispara al entrar el Player. Desactivado = solo con Play() (ej. desde un UnityEvent).")]
        [SerializeField] private bool _activateOnEnter = true;

        [Tooltip("Se reproduce una sola vez. Desactivado = repetible.")]
        [SerializeField] private bool _playOnce = true;

        [Tooltip("Con 'Play Once': marcarlo como usado solo si se completó. Si se cancela, podrá volver a dispararse.")]
        [SerializeField] private bool _consumeOnlyWhenCompleted;

        [Tooltip("Segundos, desde que terminó el diálogo, antes de poder dispararse otra vez.")]
        [SerializeField, Min(0f)] private float _cooldown;

        [Tooltip("Segundos de espera entre la entrada del Player y el inicio del diálogo.")]
        [SerializeField, Min(0f)] private float _startDelay;

        [Header("Player Detection")]
        [Tooltip("Marker: el Player tiene un DialoguePlayerMarker (recomendado). Tag / Layer: filtro clásico.")]
        [SerializeField] private PlayerDetectionMode _detectionMode = PlayerDetectionMode.Marker;

        [Tooltip("Tag del Player (modo Tag).")]
        [SerializeField] private string _playerTag = DefaultPlayerTag;

        [Tooltip("Layers del Player (modo Layer).")]
        [SerializeField] private LayerMask _playerLayers;

        [Header("Exit")]
        [Tooltip("Continue: el diálogo sigue al salir. Cancel: se cancela (también la espera o su lugar en la cola).")]
        [SerializeField] private DialogueExitBehavior _onPlayerExit = DialogueExitBehavior.Continue;

        [Header("Player Control")]
        [Tooltip("Solo para diálogos Automatic: retiene al Player mientras duren. Los Manual siempre lo retienen.\n" +
                 "Requiere un DialogueMovementBlockRelay en el Player.")]
        [SerializeField] private bool _blockPlayerMovement;

        [Header("Events")]
        [SerializeField] private UnityEvent _onDialogueStarted = new UnityEvent();
        [SerializeField] private UnityEvent _onDialogueCompleted = new UnityEvent();
        [Tooltip("Se invoca si se cancela o interrumpe, incluso si nunca llegó a mostrarse (estaba en cola).")]
        [SerializeField] private UnityEvent _onDialogueCancelled = new UnityEvent();

        // Un Player puede tener varios colliders: solo cuenta la primera entrada y la última salida.
        private readonly HashSet<Collider> _playerColliders = new HashSet<Collider>();
        private DialogueRequest _request;
        private DialogueManager _requestedManager;
        private Coroutine _delayRoutine;
        private TriggerState _state = TriggerState.Idle;
        private bool _consumed;
        private float _lastEndTime = float.NegativeInfinity;

        public bool IsPlayerInside => _playerColliders.Count > 0;
        public bool IsConsumed => _consumed;
        public bool IsBusy => _state != TriggerState.Idle;

        #region Lifecycle

        private void Awake()
        {
            _request = new DialogueRequest(_dialogue, _priority, _blockPlayerMovement, this);
            _request.Started += HandleDialogueStarted;
            _request.Ended += HandleDialogueEnded;
        }

        private void OnDisable()
        {
            Cancel();
            _playerColliders.Clear();
        }

        private void OnDestroy()
        {
            if (_request == null) return;
            _request.Started -= HandleDialogueStarted;
            _request.Ended -= HandleDialogueEnded;
        }

        #endregion

        #region Physics

        private void OnTriggerEnter(Collider other)
        {
            if (!IsPlayer(other)) return;

            // Colliders del Player desactivados o destruidos sin OnTriggerExit.
            _playerColliders.RemoveWhere(IsStalePredicate);

            bool firstEntry = _playerColliders.Count == 0;
            _playerColliders.Add(other);

            if (firstEntry && _activateOnEnter) Play();
        }

        private void OnTriggerExit(Collider other)
        {
            if (!_playerColliders.Remove(other)) return;

            _playerColliders.RemoveWhere(IsStalePredicate);
            if (_playerColliders.Count > 0) return;

            if (_onPlayerExit == DialogueExitBehavior.Cancel) Cancel();
        }

        #endregion

        #region Public API

        /// <summary>Intenta disparar el diálogo respetando uso único, cooldown y delay.</summary>
        public void Play()
        {
            if (!isActiveAndEnabled || _state != TriggerState.Idle) return;

            if (_dialogue == null)
            {
                Debug.LogWarning($"[Dialogue] '{name}': DialogueTrigger sin DialogueData asignado.", this);
                return;
            }

            if (!DialogueTriggerRules.CanActivate(_playOnce, _consumed, Time.time, _lastEndTime, _cooldown)) return;

            if (_startDelay > 0f)
            {
                _state = TriggerState.WaitingDelay;
                _delayRoutine = StartCoroutine(DelayedSubmit());
            }
            else
            {
                Submit();
            }
        }

        /// <summary>Cancela la espera o el diálogo de este trigger (activo o en cola).</summary>
        public void Cancel()
        {
            if (_delayRoutine != null)
            {
                StopCoroutine(_delayRoutine);
                _delayRoutine = null;
            }

            if (_state == TriggerState.WaitingDelay)
            {
                _state = TriggerState.Idle;
                return;
            }

            if (_state == TriggerState.Requested && _requestedManager != null)
            {
                // El Manager notifica Ended -> HandleDialogueEnded vuelve el estado a Idle.
                if (!_requestedManager.Cancel(_request)) _state = TriggerState.Idle;
            }
            else
            {
                _state = TriggerState.Idle;
            }
        }

        /// <summary>Permite volver a disparar un trigger de uso único (ej. al reiniciar un puzzle).</summary>
        public void ResetTrigger()
        {
            _consumed = false;
            _lastEndTime = float.NegativeInfinity;
        }

        #endregion

        #region Flow

        private IEnumerator DelayedSubmit()
        {
            float elapsed = 0f;
            while (elapsed < _startDelay)
            {
                elapsed += Time.deltaTime;
                yield return null;
            }

            _delayRoutine = null;
            _state = TriggerState.Idle;
            Submit();
        }

        private void Submit()
        {
            DialogueManager manager = DialogueManager.Instance;
            if (manager == null)
            {
                Debug.LogError($"[Dialogue] '{name}': no hay DialogueManager en la escena.", this);
                _state = TriggerState.Idle;
                return;
            }

            // Se copian los valores del Inspector en cada activación (pueden cambiarse en runtime).
            _request.Data = _dialogue;
            _request.Priority = _priority;
            _request.BlockMovement = _blockPlayerMovement;

            _state = TriggerState.Requested;
            _requestedManager = manager;

            // Si el Manager lo descarta no hay callbacks: queda listo para la próxima entrada.
            if (!manager.Request(_request) && _state == TriggerState.Requested)
            {
                _state = TriggerState.Idle;
                _requestedManager = null;
            }
        }

        private void HandleDialogueStarted(DialogueRequest request)
        {
            if (_playOnce && !_consumeOnlyWhenCompleted) _consumed = true;
            _onDialogueStarted.Invoke();
        }

        private void HandleDialogueEnded(DialogueRequest request, DialogueEndReason reason)
        {
            _state = TriggerState.Idle;
            _requestedManager = null;
            _lastEndTime = Time.time;

            if (reason == DialogueEndReason.Completed)
            {
                if (_playOnce) _consumed = true;
                _onDialogueCompleted.Invoke();
            }
            else
            {
                _onDialogueCancelled.Invoke();
            }
        }

        #endregion

        #region Detection

        private bool IsPlayer(Collider other)
        {
            // Los triggers del Player (rangos de detección) no son su cuerpo.
            if (other.isTrigger) return false;

            switch (_detectionMode)
            {
                case PlayerDetectionMode.Tag:
                    if (other.CompareTag(_playerTag)) return true;
                    Rigidbody body = other.attachedRigidbody;
                    return body != null && body.CompareTag(_playerTag);

                case PlayerDetectionMode.Layer:
                    return (_playerLayers.value & (1 << other.gameObject.layer)) != 0;

                default:
                    return other.GetComponentInParent<DialoguePlayerMarker>() != null;
            }
        }

        // Delegado cacheado: un method group crea un delegado nuevo en cada llamada.
        private static readonly System.Predicate<Collider> IsStalePredicate = IsStale;

        private static bool IsStale(Collider collider) =>
            collider == null || !collider.enabled || !collider.gameObject.activeInHierarchy;

        #endregion

        #region Editor

        private void Reset()
        {
            Collider ownCollider = GetComponent<Collider>();
            if (ownCollider != null) ownCollider.isTrigger = true;
        }

        public void CallToCanvasFade(bool fadeIn)
        {
            if (ImageFade.Instance != null)
                ImageFade.Instance.Fade(fadeIn);
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            Collider ownCollider = GetComponent<Collider>();
            if (ownCollider != null && !ownCollider.isTrigger)
                Debug.LogWarning($"[Dialogue] '{name}': el Collider del DialogueTrigger debería tener Is Trigger activado.", this);

            if (_detectionMode == PlayerDetectionMode.Tag && string.IsNullOrEmpty(_playerTag))
                Debug.LogWarning($"[Dialogue] '{name}': modo Tag sin tag configurado.", this);
        }

        private static readonly Color GizmoColor = new Color(0.3f, 0.8f, 1f, 0.6f);
        private static readonly Color GizmoUsedColor = new Color(0.5f, 0.5f, 0.5f, 0.4f);

        private void OnDrawGizmos()
        {
            Collider ownCollider = GetComponent<Collider>();
            if (ownCollider == null) return;

            Gizmos.color = _consumed ? GizmoUsedColor : GizmoColor;
            Bounds bounds = ownCollider.bounds;
            Gizmos.DrawWireCube(bounds.center, bounds.size);
        }
#endif

        #endregion
    }
}
