using Unity.Mathematics;
using Unity.Burst;
using Unity.Collections;

/// <summary>
/// Static class with utility methods to check intersections (collision) between generated AABBs from the custom <see cref="FastHitBox"/> class
/// </summary>
[BurstCompile]
public static class CollisionUtils
{
    /// <summary>
    /// Called through attacker <see cref="PlayerController"/> every tick (60fps) while any hurtbox is still active
    /// </summary>
    /// <returns>True if ANY collision between any collider of <paramref name="groupA"/> with <paramref name="groupB"/> was found</returns>
    [BurstCompile]
    public static bool CheckIntersection(in NativeArray<HitBoxAABB2D> hitboxes, in NativeArray<HurtBoxAABB2D> hurtboxes)
    {
        int hitBoxCount = hitboxes.Length;
        int hurtBoxCount = hurtboxes.Length;

        for (int i = 0; i < hitBoxCount; i++)
        {
            HitBoxAABB2D a = hitboxes[i];

            for (int j = 0; j < hurtBoxCount; j++)
            {
                HurtBoxAABB2D b = hurtboxes[j];

                if (!b.IsActive) continue;

                if (TestAABB(in a, in b)) return true;
            }
        }
        return false;
    }

    [BurstCompile]
    public static bool TestAABB(in HitBoxAABB2D a, in HurtBoxAABB2D b)
    {
        return
            math.distance(a.Center.x, b.Center.x) <= a.Extents.x + b.Extents.x &&
            math.distance(a.Center.y, b.Center.y) <= a.Extents.y + b.Extents.y;
    }
}