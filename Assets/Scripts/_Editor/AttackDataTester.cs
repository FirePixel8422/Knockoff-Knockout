#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Editor utility MB to quickly visualize what hurtBoxes are assigned in AttackData.HurtBoxIds.
/// </summary>
public class AttackDataTester : MonoBehaviour
{
    [SerializeField] private bool drawGizmos;

    [SerializeField] private Transform targetPlayer;
    [SerializeField, InlineSO] private AttackSO targetData;


    private void OnDrawGizmos()
    {
        if (!drawGizmos || targetPlayer == null || targetData == null || targetData.Value.HurtBoxIds.IsNullOrEmpty())
            return;

        HashSet<int> ids = new HashSet<int>(targetData.Value.HurtBoxIds);

        FastHurtBox[] hurtBoxes = targetPlayer.GetComponentsInChildren<FastHurtBox>(true);
        List<FastHurtBox> filtered = new List<FastHurtBox>(hurtBoxes.Length);

        for (int i = 0; i < hurtBoxes.Length; i++)
        {
            FastHurtBox box = hurtBoxes[i];

            if (ids.Contains(box.Id))
            {
                filtered.Add(box);
                box.SkipNextGizmoDraw = true;
            }
        }

        hurtBoxes = filtered.ToArray();
        EditorUtility.SetDirty(targetData);

        float t = Mathf.PingPong((float)EditorApplication.timeSinceStartup, 1f);
        Gizmos.color = Color.Lerp(Color.purple, Color.blue, t);

        for (int i = 0; i < hurtBoxes.Length; i++)
        {
            FastHurtBox box = hurtBoxes[i];

            Vector3 pos = new Vector3(box.transform.position.x, box.transform.position.y, 0);
            Vector3 scale = new Vector3(box.Extents.x * 2, box.Extents.y * 2, 0.0001f);

            Gizmos.DrawWireMesh(GlobalMeshes.Cube, pos, Quaternion.identity, scale);
            Gizmos.DrawWireMesh(GlobalMeshes.Cube, pos, Quaternion.identity, scale * 1.025f);
        }
    }
}
#endif