using System;

/// <summary>
/// One screen of a menu (pause, options, main menu pages) as the <see cref="MenuNavigator"/> sees it.
/// A blocked panel takes no input but keeps each control's own interactable value untouched.
/// </summary>
public interface IMenuPanel
{
    /// <summary>Stops input on the panel right away.</summary>
    void Block();

    /// <summary>Lets input in and selects the panel's control for keyboard/gamepad.</summary>
    void Unblock();

    /// <summary>Transition in. The panel stays blocked; onShown runs when it ends.</summary>
    void Show(Action onShown);

    /// <summary>Transition out. onHidden runs when it ends.</summary>
    void Hide(Action onHidden);

    /// <summary>Shown with no transition, still blocked.</summary>
    void SnapShown();

    /// <summary>Hidden with no transition, blocked.</summary>
    void SnapHidden();
}
