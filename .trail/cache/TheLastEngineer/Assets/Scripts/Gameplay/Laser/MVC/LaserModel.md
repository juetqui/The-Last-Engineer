# TheLastEngineer/Assets/Scripts/Gameplay/Laser/MVC/LaserModel.cs

- LaserModel · class · L3-L85 — public class LaserModel
- MaxDistance · variable · L5-L5 — public int MaxDistance { get; private set; }
- LaserLayer · variable · L6-L6 — public LayerMask LaserLayer { get; private set; }
- CurrentDist · variable · L7-L7 — public float CurrentDist { get; private set; }
- TargetDist · variable · L8-L8 — public float TargetDist { get; private set; }
- IsTransitioning · variable · L14-L14 — public bool IsTransitioning => _isTransitioning;
- LaserModel · method · L22-L28 — public LaserModel(int maxDist, LayerMask layer, float easeTime, bool debug)
- ProcessReceptor · method · L32-L46 — public void ProcessReceptor(RaycastHit hit, ILaserReceptor own, GlitchState emitterState)
- ClearReceptor · method · L48-L52 — public void ClearReceptor()
- SetLaserLength · method · L54-L60 — public void SetLaserLength(float length)
- SetInstant · method · L62-L68 — public void SetInstant(float length)
- UpdateRaycastDistance · method · L70-L84 — public float UpdateRaycastDistance()
