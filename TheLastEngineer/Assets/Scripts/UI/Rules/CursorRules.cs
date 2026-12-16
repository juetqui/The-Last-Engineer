/// <summary>What the player is doing, as far as the mouse cursor is concerned.</summary>
public enum CursorContext
{
    MainMenu,
    Gameplay,
    Inspection,
    Paused
}

/// <summary>How the system cursor has to be.</summary>
public enum CursorDisplay
{
    /// <summary>Hidden and locked to the center of the screen.</summary>
    Centered,

    /// <summary>Hidden but free to move: a canvas cursor follows it.</summary>
    HiddenFree,

    /// <summary>Visible and free to move.</summary>
    Pointer
}

/// <summary>When the system cursor is shown. Pure so it can be tested in EditMode.</summary>
public static class CursorRules
{
    public static CursorDisplay Resolve(bool isLoading, CursorContext context, bool isGamepadInUse, bool hasCanvasCursor)
    {
        if (isLoading) return CursorDisplay.Centered;

        switch (context)
        {
            case CursorContext.MainMenu:
            case CursorContext.Paused:
                return isGamepadInUse ? CursorDisplay.Centered : CursorDisplay.Pointer;

            // Never locked: a locked mouse keeps its position still and the player couldn't aim.
            case CursorContext.Inspection:
                return isGamepadInUse || hasCanvasCursor ? CursorDisplay.HiddenFree : CursorDisplay.Pointer;

            default:
                return CursorDisplay.Centered;
        }
    }
}
