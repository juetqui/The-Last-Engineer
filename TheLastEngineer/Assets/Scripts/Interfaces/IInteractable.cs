using UnityEngine;

public interface IInteractable
{
    public Transform Transform {  get; }
    public InteractablePriority Priority { get; }
    public bool CanInteract(PlayerNodeHandler playerNodeHandler);
    public void Interact(PlayerNodeHandler playerNodeHandler, out bool succededInteraction);
    public bool RequiresHoldInteraction { get; }
    // Default Near: only the types that must be reachable from farther away (Glitcheable,
    // Intangible) override it, so the other implementers don't have to declare it.
    public InteractionRange Range => InteractionRange.Near;
}
