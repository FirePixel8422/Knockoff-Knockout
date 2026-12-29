using UnityEngine;

[System.Serializable]
public struct AnimData
{
#if UNITY_EDITOR
    [field: SerializeField] public string Name { get; private set; }
#endif

    [field: SerializeField, DisplayName("Generated Hash")]
    [field: InspectorReadOnly] public int Hash { get; private set; }

    [field: SerializeField] public bool AllowSelfInterrupt { get; private set; }

    [field: SerializeField] public int BlendIn { get; private set; }
    [field: SerializeField] public int BlendOut { get; private set; }


    public AnimData(string animName, bool allowSelfInterrupt, int blendIn, int blendOut)
    {
        Hash = Animator.StringToHash(animName);
        AllowSelfInterrupt = allowSelfInterrupt;
        BlendIn = blendIn;
        BlendOut = blendOut;

#if UNITY_EDITOR
        Name = animName;
#endif
    }
    public static bool operator ==(AnimData a, AnimData b) => a.Hash == b.Hash;
    public static bool operator !=(AnimData a, AnimData b) => a.Hash != b.Hash;

    public override readonly bool Equals(object obj) => obj is AnimData other && this == other;
    public override readonly int GetHashCode() => Hash;

#if UNITY_EDITOR
    public void RegenerateHash()
    {
        Hash = Animator.StringToHash(Name);
    }
#endif
}