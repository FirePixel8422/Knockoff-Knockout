using System;

[Serializable]
public struct AnimHashes
{
    public AnimData Missing;

    public MovementData Movement;
    public BlockData Block;
    public HurtData Hurt;
    public WakeupData Wakeup;

    public void RegenerateAllHashes()
    {
        Missing.RegenerateHash();

        Movement.RegenerateAllHashes();
        Block.RegenerateAllHashes();
        Hurt.RegenerateAllHashes();
        Wakeup.RegenerateAllHashes();
    }
}

[Serializable]
public struct MovementData
{
    public AnimData Crouching;
    public AnimData Idle;
    public AnimData Retreat;
    public AnimData Push;

    public DashData Dash;

    public void RegenerateAllHashes()
    {
        Crouching.RegenerateHash();
        Idle.RegenerateHash();
        Retreat.RegenerateHash();
        Push.RegenerateHash();

        Dash.RegenerateAllHashes();
    }

    [Serializable]
    public struct DashData
    {
        public AnimData Forward;
        public AnimData Back;

        public void RegenerateAllHashes()
        {
            Forward.RegenerateHash();
            Back.RegenerateHash();
        }
    }
}

[Serializable]
public struct BlockData
{
    public AnimData Standing;
    public AnimData Crouching;

    public void RegenerateAllHashes()
    {
        Standing.RegenerateHash();
        Crouching.RegenerateHash();
    }
}

[Serializable]
public struct HurtData
{
    public LowMidHighData Standing;
    public LowMidHighData Crouching;
    public KnockdownHurtData Knockdown;

    public AnimData Death;

    public void RegenerateAllHashes()
    {
        Standing.RegenerateAllHashes();
        Crouching.RegenerateAllHashes();
        Knockdown.RegenerateAllHashes();

        Death.RegenerateHash();
    }

    [Serializable]
    public struct LowMidHighData
    {
        public AnimData Low;
        public AnimData Mid;
        public AnimData High;
        public readonly AnimData GetFromAttackLevel(AttackLevel level)
        {
            return level switch
            {
                AttackLevel.Low => Low,
                AttackLevel.Mid => Mid,
                AttackLevel.Overhead => High,
                _ => GameRules.AnimHashes.Missing,
            };
        }

        public void RegenerateAllHashes()
        {
            Low.RegenerateHash();
            Mid.RegenerateHash();
            High.RegenerateHash();
        }
    }

    [Serializable]
    public struct KnockdownHurtData
    {
        public AnimData Back;
        public AnimData Stomach;
        public AnimData WakeUp;
        public readonly AnimData GetFromKnockdownType(KnockDownType type)
        {
            return type switch
            {
                KnockDownType.Back => Back,
                KnockDownType.Stomach => Stomach,
                _ => GameRules.AnimHashes.Missing,
            };
        }

        public void RegenerateAllHashes()
        {
            Back.RegenerateHash();
            Stomach.RegenerateHash();
            WakeUp.RegenerateHash();
        }
    }
}

[Serializable]
public struct WakeupData
{
    public AnimData Back;
    public AnimData Stomach;

    public int Duration;
    public readonly AnimData GetFromKnockdownType(KnockDownType type)
    {
        return type switch
        {
            KnockDownType.Back => Back,
            KnockDownType.Stomach => Stomach,
            _ => GameRules.AnimHashes.Missing,
        };
    }

    public void RegenerateAllHashes()
    {
        Back.RegenerateHash();
        Stomach.RegenerateHash();
    }
}