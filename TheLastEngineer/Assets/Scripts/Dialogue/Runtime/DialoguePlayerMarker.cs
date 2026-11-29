using UnityEngine;

namespace DialogueSystem
{
    /// <summary>
    /// Marca la raíz del Player para que los DialogueTrigger lo reconozcan sin depender de su Tag,
    /// su Layer ni de scripts específicos del Player. Se detecta desde cualquier collider hijo.
    /// </summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("Dialogue/Dialogue Player Marker")]
    public class DialoguePlayerMarker : MonoBehaviour
    {
    }
}
