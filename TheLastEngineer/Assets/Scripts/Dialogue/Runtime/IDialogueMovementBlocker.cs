namespace DialogueSystem
{
    /// <summary>
    /// Punto de integración con cualquier controlador de Player sin que el sistema de diálogos lo conozca.
    /// Se registra con DialogueManager.RegisterMovementBlocker. Ver DialogueMovementBlockRelay para
    /// una implementación lista para conectar desde el Inspector.
    /// </summary>
    public interface IDialogueMovementBlocker
    {
        void SetMovementBlocked(bool blocked);
    }
}
