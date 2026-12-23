using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;


/// <summary>
/// Sub Player system handler class that is responsible for tracking all player collider hit and hurt boxes.
/// </summary>
[System.Serializable]
public class PlayerColliderHandler
{
    private readonly FastHitBox[] hitBoxes;
    private readonly FastHurtBox[] hurtBoxes;
    private readonly int hitBoxCount;
    private readonly int hurtBoxCount;

    private NativeArray<HitBoxAABB2D> hitBoxOBBs;
    private NativeArray<HurtBoxAABB2D> hurtBoxOBBs;
    public NativeArray<HitBoxAABB2D> HitBoxOBBs => hitBoxOBBs;
    public NativeArray<HurtBoxAABB2D> HurtBoxOBBs => hurtBoxOBBs;

    private readonly HashSet<int> activeHurtBoxIds = new HashSet<int>();


    public PlayerColliderHandler(Transform playerRoot)
    {
        hitBoxes = playerRoot.GetComponentsInChildren<FastHitBox>(true);
        hurtBoxes = playerRoot.GetComponentsInChildren<FastHurtBox>(true);

        hitBoxCount = hitBoxes.Length;
        hurtBoxCount = hurtBoxes.Length;

        hitBoxOBBs = new NativeArray<HitBoxAABB2D>(hitBoxCount, Allocator.Persistent);
        hurtBoxOBBs = new NativeArray<HurtBoxAABB2D>(hurtBoxCount, Allocator.Persistent);

        DisableAllHurtBoxes();
    }
    private PlayerColliderHandler() { }

    ~PlayerColliderHandler()
    {
        hitBoxOBBs.Dispose();
        hurtBoxOBBs.Dispose();
    }

    /// <summary>
    /// Set HurtBox OBBs active states. (Does not recalculate internal collider struct array)
    /// </summary>
    public void EnableTargetHurtBoxes(int[] ids)
    {
        int idCount = ids.Length;
        activeHurtBoxIds.Clear();

        for (int i = 0; i < idCount; i++)
        {
            activeHurtBoxIds.Add(ids[i]);
        }
        for (int i = 0; i < hurtBoxCount; i++)
        {
            hurtBoxes[i].enabled = activeHurtBoxIds.Contains(hurtBoxes[i].Id);
        }
    }
    public void DisableAllHurtBoxes()
    {
        for (int i = 0; i < hurtBoxCount; i++)
        {
            hurtBoxes[i].enabled = false;
        }
    }

    /// <summary>
    /// Recalculate active Hurtbox OBBs from collider transforms.
    /// </summary>
    public void RecalculateActiveHurtBoxes()
    {
        for (int i = 0; i < hurtBoxCount; i++)
        {
            hurtBoxOBBs[i] = hurtBoxes[i].GetHurtBoxAABB();
        }
    }
    /// <summary>
    /// Recalculate Hitbox OBBs from collider transforms and active states.
    /// </summary>
    public void RecalculateHitBoxes()
    {
        for (int i = 0; i < hitBoxCount; i++)
        {
            hitBoxOBBs[i] = hitBoxes[i].GetHitBoxAABB();
        }
    }
}