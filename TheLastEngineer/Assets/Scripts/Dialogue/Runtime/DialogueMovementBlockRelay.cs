using UnityEngine;
using UnityEngine.Events;

namespace DialogueSystem
{
    /// <summary>
    /// Adaptador sin código: traduce el bloqueo de movimiento del DialogueManager a UnityEvents,
    /// que se conectan desde el Inspector a cualquier controlador (ej. PlayerController.SetCanMove).
    /// Se registra solo en el DialogueManager de la escena.
    /// </summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("Dialogue/Dialogue Movement Block Relay")]
    public class DialogueMovementBlockRelay : MonoBehaviour, IDialogueMovementBlocker
    {
        [Header("References")]
        [Tooltip("Opcional. Vacío = usa DialogueManager.Instance.")]
        [SerializeField] private DialogueManager _manager;

        [Header("Events")]
        [Tooltip("Recibe TRUE cuando el Player puede moverse y FALSE cuando no. " +
                 "Conectar en modo Dynamic bool a, por ejemplo, PlayerController.SetCanMove.")]
        [SerializeField] private UnityEvent<bool> _onCanMoveChanged = new UnityEvent<bool>();

        [Tooltip("Se invoca cuando un diálogo bloquea el movimiento.")]
        [SerializeField] private UnityEvent _onMovementBlocked = new UnityEvent();

        [Tooltip("Se invoca cuando el diálogo libera el movimiento.")]
        [SerializeField] private UnityEvent _onMovementUnblocked = new UnityEvent();

        private DialogueManager _registeredManager;

        private void Start()
        {
            // En Start (no en OnEnable) para que el Manager ya haya ejecutado su Awake.
            _registeredManager = _manager != null ? _manager : DialogueManager.Instance;

            if (_registeredManager == null)
            {
                Debug.LogWarning("[Dialogue] DialogueMovementBlockRelay: no hay DialogueManager en la escena.", this);
                return;
            }

            _registeredManager.RegisterMovementBlocker(this);
        }

        private void OnDestroy()
        {
            if (_registeredManager != null)
                _registeredManager.UnregisterMovementBlocker(this);
        }

        public void SetMovementBlocked(bool blocked)
        {
            _onCanMoveChanged.Invoke(!blocked);

            if (blocked) _onMovementBlocked.Invoke();
            else _onMovementUnblocked.Invoke();
        }
    }
}
