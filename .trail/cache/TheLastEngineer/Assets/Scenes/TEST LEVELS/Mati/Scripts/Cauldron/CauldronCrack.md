# TheLastEngineer/Assets/Scenes/TEST LEVELS/Mati/Scripts/Cauldron/CauldronCrack.cs

- CauldronCrack · class · L21-L110 — [RequireComponent(typeof(Rigidbody))]
- IsCovered · variable · L29-L29 — public bool IsCovered => _inside.Count > 0;
- Awake · method · L37-L41 — private void Awake()
- Reset · method · L43-L48 — private void Reset()
- OnTriggerEnter · method · L50-L53 — private void OnTriggerEnter(Collider other)
- OnTriggerExit · method · L55-L58 — private void OnTriggerExit(Collider other)
- OnDisable · method · L60-L69 — private void OnDisable()
- Register · method · L71-L82 — private void Register(Glitcheable g)
- OnGlitchStateChanged · method · L84-L88 — private void OnGlitchStateChanged(Glitcheable g)
- Unregister · method · L90-L95 — private void Unregister(Glitcheable g)
- Unsubscribe · method · L97-L101 — private static void Unsubscribe(Glitcheable g, Action<IState> handler)
- Notify · method · L103-L103 — private void Notify(bool covered) => OnCrackCovered?.Invoke(covered);
- UpdateCovered · method · L105-L109 — private void UpdateCovered(bool covered)
