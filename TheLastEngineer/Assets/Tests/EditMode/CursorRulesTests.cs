using NUnit.Framework;

public class CursorRulesTests
{
    [Test]
    public void Resolve_Loading_IsCenteredInEveryContext(
        [Values] CursorContext context, [Values] bool isGamepadInUse, [Values] bool hasCanvasCursor)
    {
        Assert.That(CursorRules.Resolve(true, context, isGamepadInUse, hasCanvasCursor), Is.EqualTo(CursorDisplay.Centered));
    }

    [Test]
    public void Resolve_MenuWithMouse_ShowsPointer(
        [Values(CursorContext.Paused, CursorContext.MainMenu)] CursorContext context, [Values] bool hasCanvasCursor)
    {
        Assert.That(CursorRules.Resolve(false, context, false, hasCanvasCursor), Is.EqualTo(CursorDisplay.Pointer));
    }

    [Test]
    public void Resolve_MenuWithGamepad_IsCentered(
        [Values(CursorContext.Paused, CursorContext.MainMenu)] CursorContext context, [Values] bool hasCanvasCursor)
    {
        Assert.That(CursorRules.Resolve(false, context, true, hasCanvasCursor), Is.EqualTo(CursorDisplay.Centered));
    }

    [Test]
    public void Resolve_Gameplay_IsCenteredWithAnyDevice([Values] bool isGamepadInUse, [Values] bool hasCanvasCursor)
    {
        Assert.That(CursorRules.Resolve(false, CursorContext.Gameplay, isGamepadInUse, hasCanvasCursor), Is.EqualTo(CursorDisplay.Centered));
    }

    [Test]
    public void Resolve_InspectionWithCanvasCursor_IsHiddenButFree([Values] bool isGamepadInUse)
    {
        Assert.That(CursorRules.Resolve(false, CursorContext.Inspection, isGamepadInUse, true), Is.EqualTo(CursorDisplay.HiddenFree));
    }

    [Test]
    public void Resolve_InspectionWithMouseAndNoCanvasCursor_ShowsPointer()
    {
        Assert.That(CursorRules.Resolve(false, CursorContext.Inspection, false, false), Is.EqualTo(CursorDisplay.Pointer));
    }

    [Test]
    public void Resolve_InspectionWithGamepadAndNoCanvasCursor_IsHiddenButFree()
    {
        Assert.That(CursorRules.Resolve(false, CursorContext.Inspection, true, false), Is.EqualTo(CursorDisplay.HiddenFree));
    }
}
