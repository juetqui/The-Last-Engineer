# TheLastEngineer/Assets/Scripts/Gameplay/Connection/ConnectionLightView.cs

- ConnectionLightView · class · L7-L19 — public class ConnectionLightView : ConnectionPulseView
- OffColor · variable · L13-L13 — protected override Color OffColor => _lightOff;
- CurrentColor · variable · L14-L14 — protected override Color CurrentColor => _light.color;
- CacheComponents · method · L16-L16 — protected override void CacheComponents() => _light = GetComponent<Light>();
- OnColorFor · method · L17-L17 — protected override Color OnColorFor(GlitchState level) => GlitchPalette.Default.ColorFor(level);
- ApplyColor · method · L18-L18 — protected override void ApplyColor(Color color) => _light.color = color;
