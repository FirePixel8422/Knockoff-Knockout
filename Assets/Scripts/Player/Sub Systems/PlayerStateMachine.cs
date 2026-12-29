using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

/// <summary>
/// Sub Player system handler class that is responsible for handling player state
/// </summary>
[System.Serializable]
public class PlayerStateMachine
{
    private readonly PlayerDataSO playerDataSO;
    private readonly Animator anim;

    [SerializeField, InspectorReadOnly] private FighterState state;
    [SerializeField, InspectorReadOnly] private FighterState nextState;
    public FighterState State => state;
    public void SetStanceState(FighterStanceState newState) => state.StanceState = newState;
    public void SetKnockdownType(KnockDownType newType) => state.KnockdownType = newType;
    public void SetMovementState(FighterMovementState newState) => state.MovementState = newState;
    public void SetCombatState(FighterCombatState newState) => state.CombatState = newState;


    [SerializeField, InspectorReadOnly] private int Recovery;
    [SerializeField, InspectorReadOnly] private int Stun;

    public bool IsAttackActive =>
        state.CombatState == FighterCombatState.AttackActive;
    public bool IsInCombatLock =>
        state.CombatState != FighterCombatState.Idle;
    public bool IsInMoveLock =>
        IsInCombatLock ||
        state.MovementState == FighterMovementState.Recovery;
    public bool IsInWakeUp =>
        state.StanceState == FighterStanceState.Knockdown &&
        Stun <= GameRules.AnimHashes.Wakeup.Duration;

    public Action<AttackData, AttackResult, bool> OnAttackConnected;
    public Action OnPlayerStunnedEvent;
    public Action<float> ApplyPlayerKnockbackEvent;

    [SerializeField, InspectorReadOnly] private AnimData currentAnimData;

#if UNITY_EDITOR
    [SerializeField] private bool doDebugMode;
    [SerializeField, InspectorReadOnly] private List<StateDebugInfo> stateHistory;
#endif


    public PlayerStateMachine(PlayerDataSO playerDataSO, Animator anim)
    {
        this.playerDataSO = playerDataSO;
        this.anim = anim;

        this.anim.enabled = false;
    }
    private PlayerStateMachine() { }
    public void Dispose()
    {
        OnAttackConnected = null;
        OnPlayerStunnedEvent = null;
        ApplyPlayerKnockbackEvent = null;
    }


    /// <summary>
    /// Resolve attack connection on both attacker and defender, with <paramref name="isDefender"/> as a filter flag
    /// </summary>
    public void ResolveAttack(AttackData attack, AttackResult result, bool isDefender)
    {
        OnAttackConnected?.Invoke(attack, result, isDefender);

        switch (result)
        {
            case AttackResult.KnockDown:
            {
                // Skip attacker
                if (!isDefender) break;

                OnPlayerStunnedEvent?.Invoke();
                bool playerDied = playerDataSO.TakeDamage(attack.Damage);
                ApplyPlayerKnockbackEvent?.Invoke(attack.HitKb);

                AnimData animData = playerDied ?
                    GameRules.AnimHashes.Hurt.Death : 
                    attack.OverrideHurtAnimData;
                
                SetStanceState(FighterStanceState.Knockdown);
                SetKnockdownType(attack.KnockDown);

                PlayAnimation(animData);
                Stun = attack.FrameData.HitStun;

                AudioManager.PlayKnockDownSFX();

                if (playerDied)
                {
                    SetStanceState(FighterStanceState.Knockdown);
                    Stun = 120;
                }
                break;
            }
            case AttackResult.Hit or AttackResult.CounterHit:
            {
                // Skip attacker
                if (!isDefender) break;
                
                bool playerDied = playerDataSO.TakeDamage(attack.Damage);
                OnPlayerStunnedEvent?.Invoke();
                ApplyPlayerKnockbackEvent?.Invoke(attack.HitKb);

                AnimData animData;
                if (playerDied)
                {
                    animData = GameRules.AnimHashes.Hurt.Death;
                }
                else if (attack.HasOverrideHurtAnimation)
                {
                    animData = attack.OverrideHurtAnimData;
                }
                else
                {
                    animData = state.StanceState switch
                    {
                        FighterStanceState.Standing => GameRules.AnimHashes.Hurt.Standing.GetFromAttackLevel(attack.Level),
                        FighterStanceState.Crouching => GameRules.AnimHashes.Hurt.Crouching.GetFromAttackLevel(attack.Level),

                        FighterStanceState.Knockdown => GameRules.AnimHashes.Hurt.Knockdown.GetFromKnockdownType(attack.KnockDown),
                        FighterStanceState.Wakeup => GameRules.AnimHashes.Hurt.Knockdown.WakeUp,
                        _ => GameRules.AnimHashes.Missing,
                    };
                }

                PlayAnimation(animData);
                Stun = result == AttackResult.CounterHit ?
                    attack.FrameData.CounterStun :
                    attack.FrameData.HitStun;

                AudioManager.PlayHitSFX();

                if (playerDied)
                {
                    SetStanceState(FighterStanceState.Knockdown);
                    Stun = 120;
                }
                break;
            }
            case AttackResult.StandingBlocked or AttackResult.CrouchBlocked:
            {
                // Skip attacker
                if (!isDefender) break;

                OnPlayerStunnedEvent?.Invoke();
                ApplyPlayerKnockbackEvent?.Invoke(attack.BlockKb); 

                PlayAnimation(result == AttackResult.StandingBlocked ?
                    GameRules.AnimHashes.Block.Standing :
                    GameRules.AnimHashes.Block.Crouching);
                Stun = attack.FrameData.BlockStun;

                AudioManager.PlayBlockSFX();
                break;
            }
            default: break;
        }

        if (!isDefender)
        {
            Recovery = attack.FrameData.Recovery;
        }

        if (Stun > 0)
        {
            // When Stunned, Reset Recovery
            Recovery = 0;

            bool isBlockStun =
                result == AttackResult.StandingBlocked ||
                result == AttackResult.CrouchBlocked;

            SetCombatState(isBlockStun ? FighterCombatState.BlockStun : FighterCombatState.HitStun);
        }
    }


    /// <summary>
    /// Tick down stun stat and update state based on stun recovery
    /// </summary>
    public void TickUpdateStuns()
    {
        // If player is no longer stunned this frame, recover
        if (Stun == 0 &&
            (state.CombatState == FighterCombatState.HitStun || state.CombatState == FighterCombatState.BlockStun))
        {
            SetCombatState(FighterCombatState.Idle);
        }

        Recovery = Mathf.Max(Recovery - 1, 0);
        Stun = Mathf.Max(Stun - 1, 0);
    }
    /// <summary>
    /// Update animator based on current state
    /// </summary>
    public void TickUpdateAnimator()
    {
        if (state.StanceState == FighterStanceState.Knockdown && Stun == GameRules.AnimHashes.Wakeup.Duration)
        {
            AnimData animData = GameRules.AnimHashes.Wakeup.GetFromKnockdownType(state.KnockdownType);

            // Remove knocked down state
            SetStanceState(FighterStanceState.Wakeup);
            SetKnockdownType(KnockDownType.None);

            PlayAnimation(animData);
        }
        else if (!IsInMoveLock)
        {
            AnimData animData;

            if (state.StanceState == FighterStanceState.Crouching)
            {
                animData = GameRules.AnimHashes.Movement.Crouching;
            }
            else
            {
                animData = state.MovementState switch
                {
                    FighterMovementState.Idle => GameRules.AnimHashes.Movement.Idle,
                    FighterMovementState.Retreating => GameRules.AnimHashes.Movement.Retreat,

                    FighterMovementState.Pushing => GameRules.AnimHashes.Movement.Push,

                    _ => GameRules.AnimHashes.Missing,
                };
            }

            PlayAnimation(animData);
        }

        anim.Update(GlobalGameData.TICK_TIME);

#if UNITY_EDITOR
        if (doDebugMode)
        {
            stateHistory.Add(new StateDebugInfo(state, Stun, Recovery));
        }
#endif
    }

    /// <summary>
    /// Play animation with <paramref name="animData"/> comfig.
    /// Skips if new animation is the same as current one.
    /// </summary>
    public void PlayAnimation(AnimData animData)
    {
        if (!animData.AllowSelfInterrupt && currentAnimData == animData) return;

#if UNITY_EDITOR
        if (animData == GameRules.AnimHashes.Missing)
        {
            DebugLogger.LogWarning($"Animator: an empty animation was requested, skipping, '{animData.Name}'");
            return;
        }
        if (!anim.HasState(0, animData.Hash))
        {
            DebugLogger.LogWarning($"Animation not found: '{animData.Name}'.");
            return;
        }
#endif

        AnimData prevAnimData = currentAnimData;
        currentAnimData = animData;

        int blendFrames = math.min(prevAnimData.BlendOut, currentAnimData.BlendIn);
        if (blendFrames == 0)
        {
            anim.PlayInFixedTime(animData.Hash);
        }
        else
        {
            float blendTime = blendFrames * GlobalGameData.TICK_TIME;
            anim.CrossFadeInFixedTime(animData.Hash, blendTime);
        }
    }

    /// <summary>
    /// Advance current animation by <paramref name="tickAdvanceCount"/> amount of ticks
    /// </summary>
    public void TickAdvanceAnimation(int tickAdvanceCount)
    {
        anim.Update(GlobalGameData.TICK_TIME * tickAdvanceCount);
    }
}


[System.Serializable]
public struct StateDebugInfo
{
    [SerializeField, InspectorReadOnly] private FighterStanceState stanceState;
    [SerializeField, InspectorReadOnly] private FighterMovementState movementState;
    [SerializeField, InspectorReadOnly] FighterCombatState combatState;

    [SerializeField, InspectorReadOnly] private int stun;
    [SerializeField, InspectorReadOnly] private int recovery;


    public StateDebugInfo(FighterState state, int stunLeft, int recoveryLeft)
    {
        stanceState = state.StanceState;
        movementState = state.MovementState;
        combatState = state.CombatState;

        stun = stunLeft;
        recovery = recoveryLeft;
    }
}