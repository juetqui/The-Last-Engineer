/// <summary>
/// Single source of truth for which interactables have an Interact prompt and what it says. Both
/// halves of the HUD ask here (UIActionController for the text and icon, UpdatePosToTarget for the
/// panel), so one can't show up without the other. To give a new type a prompt, add it here.
/// </summary>
public static class InteractionPromptText
{
    /// <summary>False when nothing must be shown: null, destroyed, or a type without a prompt.</summary>
    public static bool TryGet(IInteractable interactable, out string text)
    {
        // Through UnityEngine.Object: an interface reference skips Unity's destroyed check.
        if (interactable is UnityEngine.Object obj && obj == null)
        {
            text = null;
            return false;
        }

        text = interactable switch
        {
            Connection => "Put",
            // "Grab" and not "Take": Take is the action that pulls the glitch out of an object.
            NodeController => "Grab",
            Inspectionable => "Fix Reactor",
            PlatformTeleport => "Teleport",
            _ => null
        };

        return text != null;
    }
}
