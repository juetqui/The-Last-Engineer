using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DialogueSystem
{
    /// <summary>
    /// Estado global de los diálogos: arranca, secuencia, avanza, cancela y encola pedidos, y lee el
    /// input de avance. Un solo diálogo visible a la vez.
    /// Expone Instance (un Manager por escena) siguiendo el patrón que el proyecto ya usa para
    /// sistemas globales (InputManager, PlayerController); quien prefiera, puede asignarlo por Inspector.
    /// </summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("Dialogue/Dialogue Manager")]
    public class DialogueManager : MonoBehaviour
    {
        private const int DefaultMaxQueueSize = 8;
        private const float DefaultInputGraceTime = 0.15f;

        public static DialogueManager Instance { get; private set; }

        [Header("References")]
        [Tooltip("Vista donde se muestran las líneas.")]
        [SerializeField] private DialogueUI _ui;

        [Header("Input")]
        [Tooltip("Acción de tipo Button para avanzar/completar. Por defecto: DialogueInputs > Dialogue/Advance.")]
        [SerializeField] private InputActionReference _advanceAction;

        [Tooltip("Segundos tras empezar un diálogo en los que se ignora el input (evita saltear la primera línea con la misma pulsación que lo disparó).")]
        [SerializeField, Min(0f)] private float _inputGraceTime = DefaultInputGraceTime;

        [Header("Conflicts & Queue")]
        [Tooltip("Qué pasa si se pide un diálogo mientras otro está activo.")]
        [SerializeField] private DialogueConflictPolicy _conflictPolicy = DialogueConflictPolicy.Queue;

        [Tooltip("Con 'Interrupt If Higher Priority': si el pedido NO interrumpe, se encola en vez de descartarse.")]
        [SerializeField] private bool _queueWhenNotInterrupting = true;

        [Tooltip("Máximo de diálogos pendientes. Los pedidos extra se descartan.")]
        [SerializeField, Min(1)] private int _maxQueueSize = DefaultMaxQueueSize;

        [Header("Flow")]
        [Tooltip("Permite que el input adelante las líneas automáticas una vez escritas.")]
        [SerializeField] private bool _allowSkippingAutomaticLines = true;

        [Tooltip("Las esperas entre líneas usan tiempo no escalado (siguen con el juego en pausa).")]
        [SerializeField] private bool _useUnscaledTime;

        [Header("Debug")]
        [SerializeField] private bool _logStateChanges;

        /// <summary>Un diálogo empezó a mostrarse.</summary>
        public event Action<DialogueRequest> DialogueStarted;
        /// <summary>Empezó a escribirse una línea (índice, línea).</summary>
        public event Action<DialogueRequest, int, DialogueLine> LineStarted;
        /// <summary>Una línea terminó de escribirse.</summary>
        public event Action<DialogueRequest, int> LineTyped;
        /// <summary>Un diálogo terminó (completado, cancelado o interrumpido).</summary>
        public event Action<DialogueRequest, DialogueEndReason> DialogueEnded;
        /// <summary>Cambió el bloqueo de movimiento (true = bloqueado).</summary>
        public event Action<bool> MovementBlockChanged;

        private readonly List<IDialogueMovementBlocker> _movementBlockers = new List<IDialogueMovementBlocker>();
        private PriorityFifoQueue<DialogueRequest> _queue;
        private DialogueRequest _current;
        private Coroutine _dialogueRoutine;
        private InputAction _boundAction;
        private bool _actionEnabledByManager;
        private int _lineIndex = -1;
        private bool _acceptsAdvance;
        private bool _advanceRequested;
        private float _inputUnlockTime;
        private bool _movementBlocked;

        public bool IsDialogueActive => _current != null;
        public DialogueRequest CurrentRequest => _current;
        public int CurrentLineIndex => _lineIndex;
        public int QueuedCount => _queue != null ? _queue.Count : 0;
        public bool IsMovementBlocked => _movementBlocked;

        private float Now => _useUnscaledTime ? Time.unscaledTime : Time.time;
        private float DeltaTime => _useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;

        #region Lifecycle

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Debug.LogWarning("[Dialogue] Hay más de un DialogueManager en la escena; se desactiva el duplicado.", this);
                enabled = false;
                return;
            }

            Instance = this;
            _queue = new PriorityFifoQueue<DialogueRequest>(_maxQueueSize);

            if (_ui == null)
            {
                Debug.LogError("[Dialogue] DialogueManager no tiene DialogueUI asignada.", this);
                enabled = false;
            }
        }

        private void OnEnable()
        {
            if (Instance != this) return;
            BindInput();
        }

        private void OnDisable()
        {
            if (Instance != this) return;

            UnbindInput();
            // Las corrutinas mueren con el componente: cerramos todo para no dejar triggers
            // esperando ni el movimiento del Player bloqueado.
            CancelAll();
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        #endregion

        #region Public API

        /// <summary>
        /// Pide reproducir un diálogo. Devuelve true si empezó o quedó en cola; false si se descartó
        /// (datos inválidos, política Ignore o cola llena).
        /// </summary>
        public bool Request(DialogueRequest request)
        {
            if (!isActiveAndEnabled)
            {
                Debug.LogWarning("[Dialogue] DialogueManager inactivo: se descarta el pedido.", this);
                return false;
            }

            if (request == null || request.Data == null || !request.Data.IsValid)
            {
                Debug.LogWarning($"[Dialogue] Pedido inválido: {request}", request?.Source);
                return false;
            }

            // Pedido ya en curso o en cola: no se duplica.
            if (request == _current || _queue.Contains(request)) return true;

            DialogueAdmission admission = DialogueArbitration.Decide(
                _conflictPolicy,
                _current != null,
                _current != null ? _current.Priority : 0,
                request.Priority,
                _queueWhenNotInterrupting,
                _queue.HasRoom);

            switch (admission)
            {
                case DialogueAdmission.StartNow:
                    Begin(request);
                    return true;

                case DialogueAdmission.Enqueue:
                    _queue.TryEnqueue(request, request.Priority);
                    Log("Encolado", request);
                    return true;

                case DialogueAdmission.InterruptAndStart:
                    End(DialogueEndReason.Interrupted, false);
                    // Los callbacks del interrumpido pudieron pedir otro diálogo: se vuelve a evaluar.
                    return Request(request);

                default:
                    Log("Descartado", request);
                    return false;
            }
        }

        /// <summary>Cancela un pedido, esté activo o en cola.</summary>
        public bool Cancel(DialogueRequest request)
        {
            if (request == null) return false;

            if (request == _current)
            {
                End(DialogueEndReason.Cancelled, true);
                return true;
            }

            if (_queue != null && _queue.Remove(request))
            {
                Log("Quitado de la cola", request);
                request.NotifyEnded(DialogueEndReason.Cancelled);
                return true;
            }

            return false;
        }

        /// <summary>Cancela el diálogo activo y vacía la cola, notificando a todos.</summary>
        public void CancelAll()
        {
            if (_queue != null)
            {
                while (_queue.TryDequeue(out DialogueRequest queued))
                    queued.NotifyEnded(DialogueEndReason.Cancelled);
            }

            End(DialogueEndReason.Cancelled, false);
        }

        /// <summary>
        /// Misma lógica que el input: completa la línea si se está escribiendo, si no avanza
        /// (o termina si era la última). Útil para botones de UI o tutoriales scripteados.
        /// </summary>
        public void Advance()
        {
            if (_current == null || _ui == null) return;

            if (_ui.IsTyping)
            {
                _ui.CompleteLine();
                return;
            }

            if (_acceptsAdvance) _advanceRequested = true;
        }

        /// <summary>Muestra la línea actual completa sin avanzar.</summary>
        public void CompleteCurrentLine()
        {
            if (_current != null && _ui != null && _ui.IsTyping) _ui.CompleteLine();
        }

        public void RegisterMovementBlocker(IDialogueMovementBlocker blocker)
        {
            if (blocker == null || _movementBlockers.Contains(blocker)) return;

            _movementBlockers.Add(blocker);
            if (_movementBlocked) blocker.SetMovementBlocked(true);
        }

        public void UnregisterMovementBlocker(IDialogueMovementBlocker blocker)
        {
            _movementBlockers.Remove(blocker);
        }

        #endregion

        #region Flow

        private void Begin(DialogueRequest request)
        {
            _current = request;
            _lineIndex = -1;
            _acceptsAdvance = false;
            _advanceRequested = false;
            _inputUnlockTime = Time.unscaledTime + _inputGraceTime;

            Log("Inicia", request);

            if (request.BlockMovement) SetMovementBlocked(true);
            _ui.Open();

            request.NotifyStarted();
            DialogueStarted?.Invoke(request);

            // Un callback pudo cancelarlo.
            if (_current != request) return;

            _dialogueRoutine = StartCoroutine(RunDialogue(request));
        }

        private IEnumerator RunDialogue(DialogueRequest request)
        {
            DialogueData data = request.Data;

            for (int i = 0; i < data.LineCount; i++)
            {
                DialogueLine line = data.GetLine(i);
                if (line == null || !line.HasText) continue;

                _lineIndex = i;
                _acceptsAdvance = false;
                _advanceRequested = false;

                _ui.ShowLine(line);
                LineStarted?.Invoke(request, i, line);
                if (_current != request) yield break;

                while (_ui.IsTyping) yield return null;

                LineTyped?.Invoke(request, i);
                if (_current != request) yield break;

                bool isManual = line.AdvanceMode == DialogueAdvanceMode.Manual;

                // Automática: se puede adelantar con input. Manual: espera mínima sin aceptar input.
                _acceptsAdvance = !isManual && _allowSkippingAutomaticLines;
                float elapsed = 0f;
                while (elapsed < line.DelayBeforeAdvance && !_advanceRequested)
                {
                    elapsed += DeltaTime;
                    yield return null;
                }

                if (isManual)
                {
                    _acceptsAdvance = true;
                    _ui.SetAdvanceIndicatorVisible(true);
                    while (!_advanceRequested) yield return null;
                    _ui.SetAdvanceIndicatorVisible(false);
                }
            }

            _dialogueRoutine = null;
            End(DialogueEndReason.Completed, true);
        }

        /// <param name="startNextFromQueue">false cuando quien llama va a iniciar otro diálogo enseguida.</param>
        private void End(DialogueEndReason reason, bool startNextFromQueue)
        {
            if (_current == null) return;

            DialogueRequest ended = _current;

            if (_dialogueRoutine != null)
            {
                StopCoroutine(_dialogueRoutine);
                _dialogueRoutine = null;
            }

            // Primero se deja el estado limpio; recién después se notifica, porque los callbacks
            // pueden volver a llamar a Request/Cancel.
            _current = null;
            _lineIndex = -1;
            _acceptsAdvance = false;
            _advanceRequested = false;

            // Al descargar la escena la UI puede destruirse antes que el Manager.
            bool uiAlive = _ui != null;
            if (uiAlive)
            {
                _ui.StopTyping();
                _ui.SetAdvanceIndicatorVisible(false);
            }

            if (ended.BlockMovement) SetMovementBlocked(false);

            Log($"Termina ({reason})", ended);
            ended.NotifyEnded(reason);
            DialogueEnded?.Invoke(ended, reason);

            if (_current != null) return; // Un callback ya inició otro diálogo.

            if (startNextFromQueue && uiAlive && isActiveAndEnabled && _queue.TryDequeue(out DialogueRequest next))
            {
                Begin(next);
                return;
            }

            if (uiAlive) _ui.Close();
        }

        private void SetMovementBlocked(bool blocked)
        {
            if (_movementBlocked == blocked) return;
            _movementBlocked = blocked;

            for (int i = _movementBlockers.Count - 1; i >= 0; i--)
            {
                IDialogueMovementBlocker blocker = _movementBlockers[i];
                // Un MonoBehaviour destruido sin desregistrarse se limpia acá.
                if (blocker == null || (blocker is UnityEngine.Object obj && obj == null))
                {
                    _movementBlockers.RemoveAt(i);
                    continue;
                }
                blocker.SetMovementBlocked(blocked);
            }

            MovementBlockChanged?.Invoke(blocked);
        }

        #endregion

        #region Input

        private void BindInput()
        {
            if (_advanceAction == null || _advanceAction.action == null)
            {
                Debug.LogWarning("[Dialogue] DialogueManager sin acción de avance: solo funcionarán las líneas automáticas y Advance() por código.", this);
                return;
            }

            _boundAction = _advanceAction.action;
            _boundAction.performed += OnAdvancePerformed;

            // Solo habilitamos esta acción puntual; nunca tocamos los Action Maps del Player.
            if (!_boundAction.enabled)
            {
                _boundAction.Enable();
                _actionEnabledByManager = true;
            }
        }

        private void UnbindInput()
        {
            if (_boundAction == null) return;

            _boundAction.performed -= OnAdvancePerformed;
            if (_actionEnabledByManager) _boundAction.Disable();

            _actionEnabledByManager = false;
            _boundAction = null;
        }

        private void OnAdvancePerformed(InputAction.CallbackContext context)
        {
            if (_current == null || Time.unscaledTime < _inputUnlockTime) return;
            Advance();
        }

        #endregion

        private void Log(string message, DialogueRequest request)
        {
            if (_logStateChanges) Debug.Log($"[Dialogue] {message}: {request}", this);
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (_ui == null) _ui = GetComponentInChildren<DialogueUI>(true);
        }
#endif
    }
}
