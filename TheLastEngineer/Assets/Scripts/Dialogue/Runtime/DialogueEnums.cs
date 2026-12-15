namespace DialogueSystem
{
    // DialogueConflictPolicy vive en Dialogue.Rules (DialogueArbitration.cs) porque la usa la lógica testeable.

    /// <summary>Cómo avanzan las líneas de un diálogo una vez que terminaron de escribirse.</summary>
    public enum DialogueAdvanceMode
    {
        /// <summary>Espera el input de avance del jugador.</summary>
        Manual = 0,
        /// <summary>Avanza sola tras "Delay Before Advance" segundos.</summary>
        Automatic = 1
    }

    /// <summary>Motivo por el que terminó un diálogo.</summary>
    public enum DialogueEndReason
    {
        Completed = 0,
        Cancelled = 1,
        Interrupted = 2
    }

    /// <summary>Qué hace un DialogueTrigger cuando el Player sale de su collider.</summary>
    public enum DialogueExitBehavior
    {
        /// <summary>El diálogo sigue aunque el Player salga.</summary>
        Continue = 0,
        /// <summary>El diálogo (o su espera / lugar en la cola) se cancela.</summary>
        Cancel = 1
    }

    /// <summary>Cómo reconoce un DialogueTrigger al Player.</summary>
    public enum PlayerDetectionMode
    {
        /// <summary>Busca un DialoguePlayerMarker en el collider o en sus padres.</summary>
        Marker = 0,
        /// <summary>Compara el Tag del GameObject del collider o de su Rigidbody.</summary>
        Tag = 1,
        /// <summary>Compara la Layer del collider contra una LayerMask.</summary>
        Layer = 2
    }
}
