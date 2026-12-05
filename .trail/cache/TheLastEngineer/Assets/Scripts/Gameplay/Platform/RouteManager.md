# TheLastEngineer/Assets/Scripts/Gameplay/Platform/RouteManager.cs

- RouteManager · class · L3-L63 — public class RouteManager
- RouteManager · method · L10-L14 — public RouteManager(Vector3[] points, PlatformController platformController)
- IsValid · variable · L16-L16 — public bool IsValid => _points != null && _points.Length > 0;
- CurrentPoint · variable · L17-L17 — public Vector3 CurrentPoint => IsValid ? _points[_index] : Vector3.zero;
- TravelDir · variable · L18-L18 — public int TravelDir => _dir;
- CurrentIndex · variable · L20-L20 — public int CurrentIndex => _index;
- Advance · method · L22-L27 — public void Advance()
- NextStation · method · L30-L35 — public int NextStation(bool[] isStation)
- StepsToNextStation · method · L38-L43 — public int StepsToNextStation(bool[] isStation)
- AppendPath · method · L49-L62 — public void AppendPath(PlatformTrip trip, int steps)
