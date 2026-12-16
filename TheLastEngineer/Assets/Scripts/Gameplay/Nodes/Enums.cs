public enum PlayerState
{
    Default,
    Corrupted
}

public enum StopType
{
    None,
    TimeStop,
    CorruptedStop
}

public enum InteractablePriority
{
    Low = 0,
    Medium = 1,
    High = 2,
    Highest = 3,
    MaxPriority = 4,
}

// Which of the player's detection spheres registers an interactable: Near is the small one,
// Far the wide one and Teleport the smallest, used only by PlatformTeleport. Each
// PlayerInteractionDetector only accepts its own category.
public enum InteractionRange
{
    Near = 0,
    Far = 1,
    Teleport = 2,
}
