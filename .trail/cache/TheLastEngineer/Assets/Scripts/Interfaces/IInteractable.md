# TheLastEngineer/Assets/Scripts/Interfaces/IInteractable.cs

- IInteractable · interface · L3-L13 — public interface IInteractable
- Transform · variable · L5-L5 — public Transform Transform {  get; }
- Priority · variable · L6-L6 — public InteractablePriority Priority { get; }
- CanInteract · method · L7-L7 — public bool CanInteract(PlayerNodeHandler playerNodeHandler);
- Interact · method · L8-L8 — public void Interact(PlayerNodeHandler playerNodeHandler, out bool succededInteraction);
- RequiresHoldInteraction · variable · L9-L9 — public bool RequiresHoldInteraction { get; }
- Range · variable · L12-L12 — public InteractionRange Range => InteractionRange.Near;
