
/// <summary>State describing the stance of the fighter, standing or crouched</summary>
public enum FighterStanceState : byte
{
    /// <summary>Fighter is standing</summary>
    Standing,
    /// <summary>Fighter is crouching</summary>
    Crouching,

    /// <summary>Fighter is laying on the ground</summary>
    Knockdown,
    /// <summary>Fighter has stood up and from KD state, but is still recovering</summary>
    Wakeup,
}