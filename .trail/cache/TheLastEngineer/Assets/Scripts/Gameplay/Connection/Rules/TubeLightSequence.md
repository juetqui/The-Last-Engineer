# TheLastEngineer/Assets/Scripts/Gameplay/Connection/Rules/TubeLightSequence.cs

- TubeLightSequence · class · L10-L62 — public sealed class TubeLightSequence
- CurrentIndex · variable · L18-L18 — public int CurrentIndex { get; private set; } = NoTube;
- IsRunning · variable · L19-L19 — public bool IsRunning => CurrentIndex != NoTube;
- Fill · variable · L20-L20 — public bool Fill { get; private set; }
- TubeLightSequence · method · L22-L28 — public TubeLightSequence(int tubeCount)
- Start · method · L34-L42 — public int Start(bool fill)
- Advance · method · L48-L55 — public int Advance()
- Stop · method · L58-L61 — public void Stop()
