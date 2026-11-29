# TheLastEngineer/Assets/Scripts/Player/PlayerXRayTarget.cs

- PlayerXRayTarget · class · L16-L224 — public class PlayerXRayTarget : MonoBehaviour
- ActiveCount · variable · L23-L23 — public static int ActiveCount { get; private set; }
- ResetStatics · method · L52-L53 — [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
- Awake · method · L55-L62 — private void Awake()
- OnEnable · method · L64-L89 — private void OnEnable()
- OnDisable · method · L91-L115 — private void OnDisable()
- HandleNodeGrabbed · method · L118-L132 — private void HandleNodeGrabbed(bool hasNode, GlitchState level)
- GetPaletteTints · method · L135-L144 — private void GetPaletteTints(GlitchState level, out Color outline, out Color fill)
- ApplyTints · method · L148-L152 — private void ApplyTints()
- HandleDied · method · L154-L158 — private void HandleDied()
- HandleRespawned · method · L160-L165 — private void HandleRespawned()
- HandleDissolving · method · L168-L172 — private void HandleDissolving(float timer)
- HandleCinematicSetup · method · L174-L178 — private void HandleCinematicSetup(Transform parent, LayerMask cinematicLayer, bool storeCCState)
- HandleCinematicRestore · method · L180-L184 — private void HandleCinematicRestore(LayerMask defaultLayer, bool restoreCCState)
- RefreshFade · method · L186-L196 — private void RefreshFade()
- ApplyIntensity · method · L198-L209 — private void ApplyIntensity()
- SetLayer · method · L212-L223 — private void SetLayer(bool enable)
