using System;
using UnityEngine;

namespace DialogueSystem
{
    /// <summary>
    /// Pedido de reproducción de un diálogo. Separa "qué se reproduce" (DialogueData, inmutable)
    /// de "cómo y para quién" (prioridad, bloqueo de movimiento, callbacks), que es estado de runtime.
    /// Quien lo crea puede reutilizarlo entre activaciones para no generar basura.
    /// </summary>
    public sealed class DialogueRequest
    {
        public DialogueData Data { get; set; }

        /// <summary>Mayor número = mayor prioridad.</summary>
        public int Priority { get; set; }

        /// <summary>Si es true, el Manager bloquea el movimiento del Player mientras dure el diálogo.</summary>
        public bool BlockMovement { get; set; }

        /// <summary>Objeto que originó el pedido (para debug).</summary>
        public UnityEngine.Object Source { get; }

        /// <summary>Se invoca cuando el diálogo empieza a mostrarse (no al encolarse).</summary>
        public event Action<DialogueRequest> Started;

        /// <summary>Se invoca al terminar por cualquier motivo, también si se cancela estando en cola.</summary>
        public event Action<DialogueRequest, DialogueEndReason> Ended;

        public DialogueRequest(DialogueData data, int priority = 0, bool blockMovement = false, UnityEngine.Object source = null)
        {
            Data = data;
            Priority = priority;
            BlockMovement = blockMovement;
            Source = source;
        }

        internal void NotifyStarted() => Started?.Invoke(this);
        internal void NotifyEnded(DialogueEndReason reason) => Ended?.Invoke(this, reason);

        public override string ToString()
        {
            string dataName = Data != null ? Data.name : "null";
            string sourceName = Source != null ? Source.name : "code";
            return $"{dataName} (prio {Priority}, from {sourceName})";
        }
    }
}
