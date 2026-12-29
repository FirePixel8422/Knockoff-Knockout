using System.Runtime.CompilerServices;
using UnityEngine;

/// <summary>
/// Sub Player system handler class that is responsible for player movement
/// </summary>
[System.Serializable]
public class PlayerMovementHandler
{
    private readonly PlayerInputHandler inputHandler;
    private readonly PlayerStateMachine stateMachine;
    private readonly Transform transform;
    private readonly byte playerId;

    public readonly float pushingSpeed;
    public readonly float retreatingSpeed;

    private readonly float turnSnappyness;
    private readonly float moveSnappyness;

    private readonly DashSettings dashSettings;

    private readonly float maxAttackRealignmentDeg;

    [SerializeField, InspectorReadOnly] private Vector3LerpState positionState;
    [SerializeField, InspectorReadOnly] private QuaternionLerpState rotationState;
    public Vector3 CurrentTransformPos => positionState.Current;
    public Vector3 LastMoveDir { get; private set; }

    private ActionSequenceTimeline<FighterMovementState> sequenceTimeline;
    private FighterMovementState currentActionType;
    private bool isActionCanceled;

    private StateSequence<FighterMovementState> dashSequence;


    public PlayerMovementHandler(PlayerStateMachine stateMachine, PlayerInputHandler inputHandler, Transform transform, byte playerId)
    {
        this.stateMachine = stateMachine;
        this.inputHandler = inputHandler;
        this.transform = transform;
        this.playerId = playerId;

        stateMachine.ApplyPlayerKnockbackEvent += AddKnockBack;
        stateMachine.OnPlayerStunnedEvent += OnStunned;

        positionState = new Vector3LerpState(transform.position, transform.position);
        rotationState = new QuaternionLerpState(transform.rotation, transform.rotation);

        pushingSpeed = GameRules.CombatSettings.Fighter.PushingSpeed;
        retreatingSpeed = GameRules.CombatSettings.Fighter.RetreatingSpeed;

        moveSnappyness = GameRules.CombatSettings.Fighter.MoveSnappyness;
        turnSnappyness = GameRules.CombatSettings.Fighter.TurnSnappyness;

        dashSettings = GameRules.CombatSettings.Dash;

        sequenceTimeline = new ActionSequenceTimeline<FighterMovementState>(new((FighterMovementState.Idle, 0)));

        dashSequence = new StateSequence<FighterMovementState>(
            (FighterMovementState.DashingBack, dashSettings.Startup),
            (FighterMovementState.Recovery, dashSettings.Recovery),
            (FighterMovementState.Idle, 0));
    }
    private PlayerMovementHandler() { }


    #region Update Sequence Timeline (Dash/Sidestep)

    /// <summary>
    /// TickUpdate active movement sequence and send state changes to the <see cref="PlayerStateMachine"/>. Also updates player transform data based on the type of movement action (Sidestep/Dash).
    /// </summary>
    public void TickUpdateMoveSequence()
    {
        LastMoveDir = Vector3.zero;

        if (!sequenceTimeline.IsActive) return;

        UpdateActiveActionSequence();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void UpdateActiveActionSequence()
    {
        // Update sequence and check state change
        bool didStateChange = sequenceTimeline.TickUpdateState(
            out FighterMovementState newState,
            out int elapsedSequenceTicks);

        if (didStateChange)
        {
            stateMachine.SetMovementState(newState);

            if (!isActionCanceled && newState == FighterMovementState.Recovery)
            {
                stateMachine.SetCombatState(FighterCombatState.Idle);
            }
            return;
        }

        if (currentActionType == FighterMovementState.DashingBack ||
            currentActionType == FighterMovementState.DashingForward)
        {
            UpdateDashSequence(elapsedSequenceTicks);
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void UpdateDashSequence(int elapsedSequenceTicks)
    {
        // If sequence elapsedTicks are outside of the dash window, return.
        if (elapsedSequenceTicks > dashSettings.Duration) return;

        bool isDashForward = currentActionType == FighterMovementState.DashingForward;

        float t = (float)elapsedSequenceTicks / dashSettings.Duration;
        float tPrev = (float)(elapsedSequenceTicks - 1) / dashSettings.Duration;

        float dashForce = dashSettings.Curve.EvaluateDelta(tPrev, t);

        AddForwardForce(dashForce * (isDashForward ? dashSettings.ForwardDashPower : -dashSettings.BackDashPower));
    }

    #endregion


    #region Read and Apply new Input

    /// <summary>
    /// If the player is not in a move action, check for movement input in current tick buffer and resolve it
    /// </summary>
    public void TickUpdateMoveInput() => ReadAndApplyNewInput();

    /// <summary>
    /// Check if the input buffer holds input that correspond to a move action, if so start a move sequence. Otherwise calculaet movement and Move- and Stance-State from directional input.
    /// </summary>
    private void ReadAndApplyNewInput()
    {
        DirectionInput dirInput = inputHandler.GetCurrentDirection();

        // If fighter is in or recovering from a dash, they cant do any normal move input or actions but CAN do an dash cancel if the active dash is in recovery state
        if (sequenceTimeline.IsActive)
        {
            if (sequenceTimeline.CurrentState != FighterMovementState.Recovery ||
                (currentActionType != FighterMovementState.DashingBack && currentActionType != FighterMovementState.DashingForward)) return;

            switch (dirInput)
            {
                case DirectionInput.Down:
                {
                    stateMachine.SetStanceState(FighterStanceState.Crouching);
                    stateMachine.SetMovementState(FighterMovementState.Idle);
                    break;
                }
                case DirectionInput.Left or DirectionInput.Right:
                {
                    bool isMovingRight = dirInput == DirectionInput.Right;
                    GetMovementData(playerId, isMovingRight, out FighterMovementState moveDirState, out _);

                    if (moveDirState != FighterMovementState.Retreating) break;

                    stateMachine.SetStanceState(FighterStanceState.Standing);
                    stateMachine.SetMovementState(FighterMovementState.Idle);
                    break;
                }
                default: break;
            }
            return;
        }

        // If fighter dashes, set fighter in standing stance and dashing movement state
        if (inputHandler.TryReadDash(out bool isDashForward))
        {
            currentActionType = CameraManager.Instance.IsLeftPlayer(playerId) == isDashForward ?
                FighterMovementState.DashingForward :
                FighterMovementState.DashingBack;

            stateMachine.SetStanceState(FighterStanceState.Standing);
            stateMachine.SetMovementState(currentActionType);
            stateMachine.SetCombatState(FighterCombatState.ActionStartup);

            AnimData animData = currentActionType switch
            {
                FighterMovementState.DashingBack => GameRules.AnimHashes.Movement.Dash.Back,
                FighterMovementState.DashingForward => GameRules.AnimHashes.Movement.Dash.Forward,
                _ => GameRules.AnimHashes.Missing
            };
            stateMachine.PlayAnimation(animData);

            sequenceTimeline = new ActionSequenceTimeline<FighterMovementState>(dashSequence);
            isActionCanceled = false;

            RealignFighter();
            return;
        }

        // If fighter doesnt do a dash, check for normal movement input and resolve it
        switch (dirInput)
        {
            // Crouch Idle
            case DirectionInput.Down:
            {
                stateMachine.SetStanceState(FighterStanceState.Crouching);
                stateMachine.SetMovementState(FighterMovementState.Idle);
                break;
            }
            // Standing Moving
            case DirectionInput.Left or DirectionInput.Right:
            {
                bool isMovingRight = dirInput == DirectionInput.Right;
                GetMovementData(playerId, isMovingRight, out FighterMovementState moveDirState, out Vector3 moveDelta);

                stateMachine.SetStanceState(FighterStanceState.Standing);
                stateMachine.SetMovementState(moveDirState);

                MovePlayer(moveDelta);
                break;
            }
            // Standing Idle
            case DirectionInput.Neutral:
            {
                stateMachine.SetStanceState(FighterStanceState.Standing);
                stateMachine.SetMovementState(FighterMovementState.Idle);
                break;
            }
            default: break;
        }
    }

    /// <summary>
    /// Calculate MoveState and MoveDelta based on if target player is moving forward from his perspective.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void GetMovementData(byte playerId, bool isMovingRight, out FighterMovementState moveDir, out Vector3 moveDelta)
    {
        bool isLeftPlayer = CameraManager.Instance.IsLeftPlayer(playerId);

        moveDir = isLeftPlayer == isMovingRight ? FighterMovementState.Pushing : FighterMovementState.Retreating;

        float speed = isLeftPlayer ?
            (isMovingRight ? pushingSpeed : -retreatingSpeed) :
            (isMovingRight ? retreatingSpeed : -pushingSpeed);

        moveDelta = speed * GlobalGameData.TICK_TIME * CameraManager.Instance.GetForwardDir();
    }

    #endregion


    public void OnAttackStart()
    {
        if (!sequenceTimeline.IsActive) return;

        isActionCanceled = true;
    }
    private void OnStunned()
    {
        sequenceTimeline.Cancel();
        stateMachine.SetMovementState(FighterMovementState.Idle);
    }


    #region Knockback and MoveForces

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void AddKnockBack(float kb)
    {
        AddForwardForce(-kb);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AddForwardForce(float force)
    {
        MovePlayer(CameraManager.Instance.GetForwardDir() * (playerId == 0 ? force : -force));
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AddSidewardForce(float force)
    {
        MovePlayer(CameraManager.Instance.GetRightDir() * force);
    }

    #endregion


    /// <summary>
    /// Add movement to the fighters position, which will be lerped to over time in OnUpdate()
    /// </summary>
    public void MovePlayer(Vector3 addedMovement)
    {
        LastMoveDir = addedMovement.normalized;

        positionState.Target = CameraManager.Instance.ClampMovementToCameraBounds(positionState.Target, addedMovement, playerId);
    }

    /// <summary>Override transform data</summary>
    public void SetTransform(Vector3 pos, Quaternion rot)
    {
        positionState = new Vector3LerpState(pos);
        rotationState = new QuaternionLerpState(rot);

        transform.SetPositionAndRotation(pos, rot);
    }

    /// <summary>
    /// Set the fighters target rotation to be so its looking at the other fighter (slerped in OnUpdate).
    /// </summary>
    public void RealignFighter()
    {
        bool isLeftPlayer = CameraManager.Instance.IsLeftPlayer(playerId);

        rotationState.Target = Quaternion.LookRotation(isLeftPlayer ? CameraManager.Instance.GetForwardDir() : -CameraManager.Instance.GetForwardDir(), Vector3.up);
    }
    /// <summary>
    /// Set the fighters target rotation to the current fighter rotation (not target, current transform rotation) and rotate it so it faces other fighter by max of <see cref="CombatSettings.MaxAttackRealignmentDeg"/> degrees.
    /// </summary>
    public void DoAttackRealignment()
    {
        bool isLeftPlayer = CameraManager.Instance.IsLeftPlayer(playerId);

        Quaternion targetRot = Quaternion.LookRotation(isLeftPlayer ? CameraManager.Instance.GetForwardDir() : -CameraManager.Instance.GetForwardDir(), Vector3.up);
        targetRot = Quaternion.RotateTowards(transform.rotation, targetRot, maxAttackRealignmentDeg);
        rotationState.Target = targetRot;
    }

    /// <summary>
    /// Lerp currentTransformPos to targetTransformPos and update transform position
    /// </summary>
    public void ApplyMovement()
    {
        transform.SetPositionAndRotation(
            positionState.Lerp(moveSnappyness * GlobalGameData.TICK_TIME),
            rotationState.Slerp(turnSnappyness * GlobalGameData.TICK_TIME));
    }
}