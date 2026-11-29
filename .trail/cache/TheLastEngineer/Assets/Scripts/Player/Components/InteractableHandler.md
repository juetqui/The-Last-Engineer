# TheLastEngineer/Assets/Scripts/Player/Components/InteractableHandler.cs

- InteractableHandler · class · L12-L99 — public class InteractableHandler
- Interactables · variable · L21-L21 — public IReadOnlyList<IInteractable> Interactables => _interactables;
- Add · method · L23-L27 — public void Add(IInteractable it)
- Remove · method · L29-L35 — public void Remove(IInteractable it)
- Clear · method · L37-L41 — public void Clear()
- SetLineOfSight · method · L43-L49 — public void SetLineOfSight(IInteractable it, bool visible)
- HasLineOfSight · method · L51-L51 — public bool HasLineOfSight(IInteractable it) => it != null && !_blocked.Contains(it);
- IsSelectable · method · L58-L58 — public bool IsSelectable(IInteractable it) => HasLineOfSight(it) && _interactables.Contains(it);
- GetInteractable · method · L60-L70 — public IInteractable GetInteractable(PlayerNodeHandler nodeHandler, Vector3 playerPos)
- GetClosest · method · L78-L98 — public T GetClosest<T>(Vector3 playerPos, Func<T, bool> filter = null) where T : class, IInteractable
