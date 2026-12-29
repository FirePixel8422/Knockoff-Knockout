
/// <summary>
/// Sub Player system handler class that is responsible for performing and tracking attack states.
/// </summary>
[System.Serializable]
public class PlayerAttackHandler
{
    private readonly PlayerInputHandler inputHandler;
    private readonly PlayerStateMachine stateMachine;
    private readonly PlayerColliderHandler colliderHandler;
    private readonly PlayerMovementHandler movementHandler;

    private ActionSequenceTimeline<FighterCombatState> sequenceTimeline;
    private StateSequence<FighterCombatState> attackSequence;

    public AttackData ActiveAttack { get; private set; }

    public PlayerAttackHandler(PlayerStateMachine stateMachine, PlayerInputHandler inputHandler, PlayerColliderHandler colliderHandler, PlayerMovementHandler movementHandler)
    {
        this.stateMachine = stateMachine;
        this.inputHandler = inputHandler;
        this.colliderHandler = colliderHandler;
        this.movementHandler = movementHandler;

        sequenceTimeline = new ActionSequenceTimeline<FighterCombatState>(new((FighterCombatState.Idle, 0)));
        attackSequence = new StateSequence<FighterCombatState>(
            (FighterCombatState.ActionStartup, 0),
            (FighterCombatState.AttackActive, 0),
            (FighterCombatState.Recovering, 0),
            (FighterCombatState.Idle, 0));

        stateMachine.OnPlayerStunnedEvent += OnStunned;
    }
    private PlayerAttackHandler() { }


    #region Attack Hit Detection and Impact

    /// <summary>
    /// Check if any move is active from this fighter (attacker perpective), check collision between any active hurtboxes with the opponents hitboxes.
    /// </summary>
    public bool CheckAttackIntersection(PlayerController target)
    {
        colliderHandler.RecalculateActiveHurtBoxes();

        // Check if any opponent hitbox is hit
        return CollisionUtils.CheckIntersection(target.ColliderHandler.HitBoxOBBs, colliderHandler.HurtBoxOBBs);
    }

    // Mental/Logic Notes:
    //
    // Inputs are always between ticks, either before or after, NEVER during. (This is because inputs get collected in Update and Update runs before and sepperately from Tick)
    //
    // Crouching (State) transitions to sidestep (State) when the down input gets pressed + released within 1-3ish frames.
    // When sidestep is inputted, animation cancels from wherever crouch was into sidestep INSTANTLY and the fighter is now INSTANTLY considered standing
    //
    // When fighter presses down before next tick, they are considered crouched in that next tick.
    // And so when fighter releases down before next tick, they are considered standing in that next tick.
    //
    // When an attack is inputted, on the next frame it gets executed, that tick counts towards the attacks duration (That tick is the first tick of the attack startup).
    //
    // When an attack connects, instantly advance from active to recovery state.

    /// <summary>
    /// Get <see cref="AttackResult"/> based on what type of attack hit this fighter (defender perspective) in what state
    /// </summary>
    public AttackResult GetInboundAttackResult(AttackLevel attackLevel, bool doesKnockDown)
    {
        FighterState defenderState = stateMachine.State;

        // If defender is knocked down, they can only be hit by lows
        if (defenderState.StanceState == FighterStanceState.Knockdown ||
            defenderState.StanceState == FighterStanceState.Wakeup)
        {
            return attackLevel switch
            {
                AttackLevel.Overhead or AttackLevel.Mid =>
                    AttackResult.Missed,

                _ => doesKnockDown ?
                    AttackResult.KnockDown :
                    AttackResult.Hit,
            };
        }

        // If defender cant block or the incoming attack is unblockable, the defender gets hit or counterhit
        if ((defenderState.CanBlock() == false) || attackLevel == AttackLevel.Unblockable)
        {
            if (attackLevel == AttackLevel.Overhead && stateMachine.State.StanceState == FighterStanceState.Crouching)
            {
                return AttackResult.Missed;
            }
            if (doesKnockDown)
            {
                return AttackResult.KnockDown;
            }
            if (defenderState.CombatState == FighterCombatState.ActionStartup)
            {
                return AttackResult.CounterHit;
            }
            return AttackResult.Hit;
        }

        // If defender is crouching, they blocks lows, dodge highs but lose to mids
        if (defenderState.StanceState == FighterStanceState.Crouching)
        {
            return attackLevel switch
            {
                AttackLevel.Low or AttackLevel.Mid =>
                    AttackResult.CrouchBlocked,

                _ => doesKnockDown ?
                    AttackResult.KnockDown :
                    AttackResult.Hit,
            };
        }
        // If defender is standing
        if (defenderState.StanceState == FighterStanceState.Standing)
        {
            return defenderState.MovementState switch
            {
                // If defender is standing still or walking backwards, they blocks mids and highs and lose to lows
                FighterMovementState.Idle or FighterMovementState.Retreating =>
                    attackLevel switch
                    {
                        AttackLevel.Mid or AttackLevel.Overhead =>
                            AttackResult.StandingBlocked,

                        _ => doesKnockDown ?
                            AttackResult.KnockDown :
                            AttackResult.Hit,
                    },

                _ => doesKnockDown ?
                    AttackResult.KnockDown :
                    AttackResult.Hit,
            };
        }

        DebugLogger.Log("Gatcha");
        // Should be unreachable, so "Missed" to allow quicker debugging.
        return AttackResult.Missed;
    }

    #endregion


    /// <summary>
    /// Update any active attack action sequence
    /// </summary>
    public void TickUpdateAttackSequence()
    {
        if (!sequenceTimeline.IsActive) return;

        UpdateActiveAttackAction();
    }
    public void TickUpdateAttackInput(bool isInCombatLock)
    {
        if (sequenceTimeline.IsActive &&
            sequenceTimeline.ElapsedTicks == ActiveAttack.FrameData.Startup + ActiveAttack.FrameData.CancelWindow)
        {
            if (!inputHandler.TryReadStringAttack(ActiveAttack.BakedStringTransitions, out AttackData attackData)) return;

            StartNewAttackSequence(attackData);
            return;
        }
        
        // If input for an attack was found in inputbuffer, start an attack sequence
        if (isInCombatLock || !inputHandler.TryReadAttack(out AttackData targetAttack)) return;

        StartNewAttackSequence(targetAttack);
    }

    /// <summary>
    /// TickUpdate active attack sequence and send state changes to the <see cref="PlayerStateMachine"/>. Also handle lunge movement if active attack has lunge data.
    /// </summary>
    private void UpdateActiveAttackAction()
    {
        // Tick update attack sequence and update colliders based on state changes
        if (sequenceTimeline.TickUpdateState(out FighterCombatState newState, out int elapsedSequenceTicks))
        {
            stateMachine.SetCombatState(newState);

            if (newState == FighterCombatState.AttackActive)
            {
                colliderHandler.EnableTargetHurtBoxes(ActiveAttack.HurtBoxIds);
            }
            else if (newState == FighterCombatState.Recovering)
            {
                colliderHandler.DisableAllHurtBoxes();
            }
        }

        // Dont count attack active frames towards total elapsed ticks for attack seqeunces
        if (sequenceTimeline.CurrentState == FighterCombatState.AttackActive)
        {
            sequenceTimeline.ElapsedTicks -= 1;
        }

        LungeData lungeData = ActiveAttack.Lunge;
        if (lungeData.TotalLunge != 0 &&
            elapsedSequenceTicks >= lungeData.Window.x &&
            elapsedSequenceTicks <= lungeData.Window.y)
        {
            float t = (elapsedSequenceTicks - lungeData.Window.x) / (float)(lungeData.Window.y - lungeData.Window.x);
            float tPrev = (elapsedSequenceTicks - 1 - lungeData.Window.x) / (float)(lungeData.Window.y - lungeData.Window.x);

            float prevLunge = lungeData.Curve.Evaluate(tPrev);
            float currentLunge = lungeData.Curve.Evaluate(t);

            movementHandler.AddForwardForce((currentLunge - prevLunge) * lungeData.TotalLunge);
        }
    }

    /// <summary>
    /// Start a new attack sequence.
    /// </summary>
    private void StartNewAttackSequence(AttackData targetAttack)
    {
        ActiveAttack = targetAttack;

        stateMachine.PlayAnimation(targetAttack.AnimData);

        stateMachine.SetCombatState(FighterCombatState.ActionStartup);
        stateMachine.SetStanceState(targetAttack.Stance);

        movementHandler.DoAttackRealignment();

        attackSequence.Sequence[0] = (FighterCombatState.ActionStartup, targetAttack.FrameData.Startup);
        attackSequence.Sequence[1] = (FighterCombatState.AttackActive, targetAttack.FrameData.Active);
        attackSequence.Sequence[2] = (FighterCombatState.Recovering, targetAttack.FrameData.Recovery);
        //attackSequence.Sequence[3] = (CombatState.Idle, 0);

        sequenceTimeline = new ActionSequenceTimeline<FighterCombatState>(attackSequence);
        movementHandler.OnAttackStart();
    }

    /// <summary>
    /// Called by the <see cref="PlayerController"/> when the current active attack hits a target.
    /// </summary>
    public void OnActiveAttackConnected()
    {
        int activeTicksLeft = sequenceTimeline.AdvanceState();
        stateMachine.TickAdvanceAnimation(activeTicksLeft);
    }

    /// <summary>
    /// Called when this fighter gets stunned by a parry or an attack
    /// </summary>
    public void OnStunned()
    {
        // When fighter gets stunned by an attack, clear their input buffer to avoid unintended buffered inputs after hitstun wears off.
        // This to ensure the player doesnt accidentally do a buffer spammed move that makes them even more vulnerable after getting hit.
        inputHandler.ClearInputBuffer();
        sequenceTimeline.Cancel();
    }
}