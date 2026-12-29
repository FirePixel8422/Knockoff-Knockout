using UnityEngine;

[System.Serializable]
[InspectorButtonCompatibility]
public struct AttackData
{
#if UNITY_EDITOR
    [SerializeField] private EditorAnimData animData;
    [SerializeField] private EditorAnimData overrideHurtAnimData;
#endif

    public FrameInput Input;
    public FighterStanceState Stance;
    public AttackLevel Level;
    public KnockDownType KnockDown;

    [Header("Damage for hitting the move, hit/block knockback")]
    public float Damage;
    public float HitKb, BlockKb;

    public FrameData FrameData;
    public LungeData Lunge;
    public int[] HurtBoxIds;

    public EditorStringTransition[] StringTransitions;

    [field: SerializeField, InspectorReadOnly] public int AttackId { get; private set; }
    public void SetAttackId(int id) => AttackId = id;

    [field:Header(">>>Baked Data<<<")]
    [field: SerializeField, InspectorReadOnly] public StringTransition[] BakedStringTransitions { get; private set; }
    [field: SerializeField, InspectorReadOnly] public AnimData AnimData { get; private set; }
    [field: SerializeField, InspectorReadOnly] public AnimData OverrideHurtAnimData { get; private set; }
    public bool HasOverrideHurtAnimation => OverrideHurtAnimData.Hash != 0;


#if UNITY_EDITOR
    [Header("Attack On-Hit/Block/Whiff Info:")]
    [SerializeField, InspectorReadOnly] private AdvantageInfoContainer normalAdvantages;

    public void BakeData()
    {
        int stringMoveCount = StringTransitions == null ? 0 : StringTransitions.Length;
        BakedStringTransitions = new StringTransition[stringMoveCount];

        for (int i = 0; i < stringMoveCount; i++)
        {
            AttackSO targetMove = StringTransitions[i].TargetMove;

            if (targetMove == null) continue;

            StringTransitions[i].BakeData(FrameData);

            BakedStringTransitions[i] = new StringTransition(targetMove.Value.AttackId);
        }

        AnimData = new AnimData(animData.name, true, animData.blendOut, animData.blendOut);
        OverrideHurtAnimData = string.IsNullOrEmpty(overrideHurtAnimData.name) ? 
            GameRules.AnimHashes.Missing : 
            new AnimData(overrideHurtAnimData.name, true, overrideHurtAnimData.blendIn, overrideHurtAnimData.blendOut);

        normalAdvantages.AttackDuration = (FrameData.Startup + FrameData.Active + FrameData.Recovery).ToString();
        normalAdvantages.OnHit = (FrameData.HitStun - FrameData.Recovery).ToString("+0;-0;0");
        normalAdvantages.OnBlock = (FrameData.BlockStun - FrameData.Recovery).ToString("+0;-0;0");
        normalAdvantages.OnCounter = (FrameData.CounterStun - FrameData.Recovery).ToString("+0;-0;0");
        normalAdvantages.OnWhiff = (-FrameData.Recovery).ToString("+0;-0;0");
    }
#endif
}