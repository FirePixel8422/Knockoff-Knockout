using UnityEngine;

/// <summary>
/// MB class that is the core of the player controller. Holds subcomponents and handles input.
/// </summary>
public class PlayerController : MonoBehaviour
{
    [field: SerializeField] public PlayerController Opponent { get; private set; }
    [field: SerializeField] public bool IsLeftPlayer { get; private set; }

    [field: SerializeField] public PlayerStateMachine StateMachine { get; private set; }
    [field: SerializeField] public PlayerInputHandler InputHandler { get; private set; }

    [field: SerializeField] public PlayerColliderHandler ColliderHandler { get; private set; }
    [field: SerializeField] public PlayerHealthHandler HealthHandler { get; private set; }

    [field: SerializeField] public PlayerMovementHandler MovementHandler { get; private set; }
    [field: SerializeField] public PlayerAttackHandler AttackHandler { get; private set; }

    [field: SerializeField] public PlayerParticleHandler ParticleHandler { get; private set; }

    [field: SerializeField, InspectorReadOnly] public PlayerInputRouter InputRouter { get; private set; }
    [field: SerializeField, InspectorReadOnly] public PlayerInputOverrider InputOverrider { get; private set; }


#if UNITY_EDITOR
    [SerializeField] private bool drawHitBoxGizmos;
    [SerializeField] private bool drawHurtBoxGizmos;

    private void OnValidate()
    {
        FastHitBox[] playerHitBoxes = GetComponentsInChildren<FastHitBox>(true);

        int hitBoxCount = playerHitBoxes.Length;
        for (int i = 0; i < hitBoxCount; i++)
        {
            FastHitBox hitBox = playerHitBoxes[i];
            if (hitBox is FastHurtBox hurtBox)
            {
                hurtBox.DrawGizmos = drawHurtBoxGizmos;
            }
            else
            {
                hitBox.DrawGizmos = drawHitBoxGizmos;
            }
        }
    }
#endif

    public void Init(AttackData[] moveSet, AttackData[] stringSet)
    {
        StateMachine = new PlayerStateMachine(transform, IsLeftPlayer);
        InputHandler = new PlayerInputHandler(moveSet, stringSet, IsLeftPlayer);

        ColliderHandler = new PlayerColliderHandler(transform);
        HealthHandler = new PlayerHealthHandler(ref StateMachine.OnDamageTaken, IsLeftPlayer);

        MovementHandler = new PlayerMovementHandler(StateMachine, InputHandler, transform, IsLeftPlayer);
        AttackHandler = new PlayerAttackHandler(StateMachine, InputHandler, ColliderHandler, MovementHandler);

        ParticleHandler.Init(ref StateMachine.OnAttackConnected);

        InputRouter = GetComponent<PlayerInputRouter>();
        InputOverrider = GetComponent<PlayerInputOverrider>();

        InputRouter.Init(InputHandler, InputOverrider);
    }

    public void Dispose()
    {
        StateMachine.Dispose();
        HealthHandler.Dispose();
    }

    public void OnUpdate(float deltaTime)
    {
        MovementHandler.OnUpdate(deltaTime);
    }

    public void PreTickUpdate()
    {
        StateMachine.TickUpdateStuns();

        // Push all collected inputs into tick buffer.
        InputOverrider.CollectInputs();
        InputHandler.CollectInputs();

        ColliderHandler.RecalculateHitBoxes();

        AttackHandler.TickUpdateAttackSequence();
        MovementHandler.TickUpdateMoveSequence();

        // TickUpdate attack (updating a seq or reading the input buffer for a new attack)
        AttackHandler.TickUpdateAttackInput(StateMachine.IsInCombatLock);

        bool wasInActionRecovery = StateMachine.State.CombatState == CombatState.Recovering;

        // TickUpdate any active movement action and read movement input IF player wont be actionlocked next frame
        // If IsActionLocked, return
        if (wasInActionRecovery || StateMachine.IsInCombatLock) return;

        MovementHandler.TickUpdateMoveInput();
    }

    public void TickUpdate(out bool activeAttackConnected)
    {
        activeAttackConnected = false;

        // If player is not in the attack active state, return
        if (!StateMachine.IsAttackActive) return;

        // Check if a possible active attack hit the opponent. (attackers perspective)
        activeAttackConnected = AttackHandler.CheckAttackIntersection(Opponent);
    }

    public void PostTickUpdate(bool activeAttackConnected)
    {
        if (activeAttackConnected)
        {
            AttackData activeAttack = AttackHandler.ActiveAttack;
            AttackResult attackResult = Opponent.AttackHandler.GetInboundAttackResult(activeAttack.Level, activeAttack.KnockDown != AttackKnockDown.None);

            AttackHandler.OnActiveAttackConnected();

            StateMachine.ResolveAttack(activeAttack, attackResult, false);
            Opponent.StateMachine.ResolveAttack(activeAttack, attackResult, true);
        }

        // Tick down stuns and recovery
        StateMachine.TickUpdateAnimator();
    }
}