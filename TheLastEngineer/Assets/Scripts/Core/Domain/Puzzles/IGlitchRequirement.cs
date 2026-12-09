// Glitch state an activation source asks for (a Connection's node, a LaserReceptor's laser),
// so its views can take the matching palette color without knowing the concrete source.
public interface IGlitchRequirement
{
    GlitchState RequiredState { get; }
}
