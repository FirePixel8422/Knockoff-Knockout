
/// <summary>State describing the movement behaviour of the fighter.</summary>
public enum FighterMovementState : byte
{
    /// <summary>Fighter is not moving</summary>
    Idle,

    /// <summary>Fighter is walking away from opponent</summary>
    Retreating,
    /// <summary>Fighter is walking towards opponent</summary>
    Pushing,

    /// <summary>Fighter is dashing away from opponent</summary>
    DashingBack,
    /// <summary>Fighter is dashing towards opponent</summary>
    DashingForward,

    /// <summary>Fighter is recovering from a moveAction (like Dashing)</summary>
    Recovery,
}