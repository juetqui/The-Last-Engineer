using UnityEngine;

public interface IInteractable
{
    public Transform Transform {  get; }
    public InteractablePriority Priority { get; }
    public bool CanInteract(PlayerNodeHandler playerNodeHandler);
    public void Interact(PlayerNodeHandler playerNodeHandler, out bool succededInteraction);
    public bool RequiresHoldInteraction { get; }
    // Default Near: only the types with their own distance override it (Glitcheable and Intangible
    // from farther away, PlatformTeleport from closer), so the others don't have to declare it.
    public InteractionRange Range => InteractionRange.Near;
}
