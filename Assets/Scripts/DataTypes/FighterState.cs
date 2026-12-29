
/// <summary>
/// Struct containing fighter state info. <see cref="MovementState"/> and <see cref="CombatState"/>.
/// </summary>
[System.Serializable]
public struct FighterState
{
    public FighterStanceState StanceState;
    public KnockDownType KnockdownType;
    public FighterMovementState MovementState;
    public FighterCombatState CombatState;


    /// <summary>
    /// Whether the fighter is able to block attacks in their current state.
    /// </summary>
    public readonly bool CanBlock()
    {
        // Defender can block if they are moving backwards or idle + they are not doing an attack or are in blockstun
        return
            (MovementState == FighterMovementState.Idle || MovementState == FighterMovementState.Retreating) &&
            (CombatState == FighterCombatState.Idle || CombatState == FighterCombatState.BlockStun);
    }
}