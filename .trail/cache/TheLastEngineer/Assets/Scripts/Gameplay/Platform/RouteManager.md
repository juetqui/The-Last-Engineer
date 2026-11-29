# TheLastEngineer/Assets/Scripts/Gameplay/Platform/RouteManager.cs

- RouteManager · class · L3-L44 — public class RouteManager
- RouteManager · method · L10-L14 — public RouteManager(Vector3[] points, PlatformController platformController)
- IsValid · variable · L16-L16 — public bool IsValid => _points != null && _points.Length > 0;
- CurrentPoint · variable · L17-L17 — public Vector3 CurrentPoint => IsValid ? _points[_index] : Vector3.zero;
- AtStart · method · L18-L18 — public bool AtStart() => _index == 0;
- HasToWait · method · L19-L19 — public bool HasToWait(bool algo) => algo;
- TravelDir · variable · L20-L20 — public int TravelDir => _dir;
- CurrentIndex · variable · L23-L23 — public int CurrentIndex => _index;
- Advance · method · L25-L30 — public void Advance()
- NextStation · method · L33-L38 — public int NextStation(bool[] isStation)
- ForceReverse · method · L40-L43 — public void ForceReverse()
