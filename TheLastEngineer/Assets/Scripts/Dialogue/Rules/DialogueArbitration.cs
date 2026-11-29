namespace DialogueSystem
{
    /// <summary>Qué hace el DialogueManager cuando llega un pedido mientras otro diálogo está activo.</summary>
    public enum DialogueConflictPolicy
    {
        /// <summary>Descarta el diálogo nuevo.</summary>
        Ignore = 0,
        /// <summary>Lo agrega a la cola (ordenada por prioridad, FIFO entre iguales).</summary>
        Queue = 1,
        /// <summary>Interrumpe el actual si el nuevo tiene prioridad estrictamente mayor.</summary>
        InterruptIfHigherPriority = 2
    }

    /// <summary>Resultado de evaluar un pedido de diálogo.</summary>
    public enum DialogueAdmission
    {
        StartNow = 0,
        Enqueue = 1,
        InterruptAndStart = 2,
        Reject = 3
    }

    /// <summary>
    /// Regla pura que decide qué hacer con un pedido de diálogo según el estado y la política.
    /// Sin dependencias de escena: se prueba en EditMode.
    /// </summary>
    public static class DialogueArbitration
    {
        /// <param name="policy">Política configurada en el Manager.</param>
        /// <param name="hasActiveDialogue">Si ya hay un diálogo en pantalla.</param>
        /// <param name="activePriority">Prioridad del diálogo activo (ignorada si no hay).</param>
        /// <param name="requestPriority">Prioridad del pedido nuevo.</param>
        /// <param name="queueWhenNotInterrupting">Con InterruptIfHigherPriority: encolar en vez de descartar si no interrumpe.</param>
        /// <param name="queueHasRoom">Si la cola admite otro elemento.</param>
        public static DialogueAdmission Decide(
            DialogueConflictPolicy policy,
            bool hasActiveDialogue,
            int activePriority,
            int requestPriority,
            bool queueWhenNotInterrupting,
            bool queueHasRoom)
        {
            if (!hasActiveDialogue)
                return DialogueAdmission.StartNow;

            switch (policy)
            {
                case DialogueConflictPolicy.Queue:
                    return queueHasRoom ? DialogueAdmission.Enqueue : DialogueAdmission.Reject;

                case DialogueConflictPolicy.InterruptIfHigherPriority:
                    if (requestPriority > activePriority)
                        return DialogueAdmission.InterruptAndStart;
                    return queueWhenNotInterrupting && queueHasRoom
                        ? DialogueAdmission.Enqueue
                        : DialogueAdmission.Reject;

                default:
                    return DialogueAdmission.Reject;
            }
        }
    }
}
