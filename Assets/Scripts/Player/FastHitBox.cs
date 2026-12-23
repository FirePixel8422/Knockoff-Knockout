using Unity.Mathematics;
using UnityEngine;

public class FastHitBox : MonoBehaviour
{
    [SerializeField] protected float2 halfSize = new float2(1);
    public float2 Extents => halfSize;

    [SerializeField, InspectorReadOnly] protected Transform cachedTransform;
    public virtual ColliderType Type => ColliderType.Hitbox;


    private void Awake()
    {
        cachedTransform = transform;
    }
    /// <returns>Lightweight converted collider as <see cref="HitBoxAABB2D"/></returns>
    public HitBoxAABB2D GetHitBoxAABB()
    {
        Vector3 pos = cachedTransform.position;
        return new HitBoxAABB2D(new float2(pos.x, pos.y), halfSize);
    }


#if UNITY_EDITOR

    [HideInInspector] public bool SkipNextGizmoDraw;
    public bool DrawGizmos;

    private static readonly Color INVALID_COLOR = new Color(0.6f, 0.2f, 1, 0.5f);
    private static readonly Color HITBOX_COLOR = new Color(0.25f, 0.85f, 0.5f, 0.15f);
    private static readonly Color HURTBOX_COLOR = new Color(1, 0.5f, 0, 0.5f);

    private void OnDrawGizmos()
    {
        if (!DrawGizmos) return;

        if (SkipNextGizmoDraw)
        {
            SkipNextGizmoDraw = false;
            return;
        }

        Gizmos.color = Type switch
        {
            ColliderType.Hitbox => HITBOX_COLOR,
            ColliderType.Hurtbox => HURTBOX_COLOR,
            ColliderType.None or _ => INVALID_COLOR,
        };
        Vector3 pos = new Vector3(transform.position.x, transform.position.y, 0);
        Gizmos.DrawWireMesh(GlobalMeshes.Cube, pos, Quaternion.identity, new Vector3(halfSize.x * 2, halfSize.y * 2, 0.0001f));
    }
#endif
}

public enum ColliderType : byte
{
    None,
    Hitbox,
    Hurtbox,
}
[System.Serializable]
public struct HitBoxAABB2D
{
    public float2 Center;
    public float2 Extents;

    public HitBoxAABB2D(float2 center, float2 extents)
    {
        Center = center;
        Extents = extents;
    }
}