using Unity.Mathematics;
using UnityEngine;

public class FastHurtBox : FastHitBox
{
    [field: SerializeField] public int Id { get; private set; } = -1;
    public override ColliderType Type => ColliderType.Hurtbox;


    /// <returns>Lightweight converted collider as <see cref="HurtBoxAABB2D"/> with enabled state</returns>
    public HurtBoxAABB2D GetHurtBoxAABB()
    {
        Vector3 pos = cachedTransform.position;

        return isActiveAndEnabled ?
            new HurtBoxAABB2D(true, new float2(pos.x, pos.y), halfSize) :
            HurtBoxAABB2D.Null;
    }
}

[System.Serializable]
public struct HurtBoxAABB2D
{
    private readonly byte activeFlag;
    public readonly bool IsActive => activeFlag != 0;
    public float2 Center;
    public float2 Extents;

    public HurtBoxAABB2D(bool active, float2 center, float2 extents)
    {
        activeFlag = (byte)(active ? 1 : 0);
        Center = center;
        Extents = extents;
    }
    public static HurtBoxAABB2D Null => new HurtBoxAABB2D();
}