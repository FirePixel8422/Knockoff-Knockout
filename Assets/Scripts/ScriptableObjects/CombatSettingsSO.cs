using UnityEngine;



[CreateAssetMenu(fileName = "Combat Settings", menuName = "ScriptableObjects/Combat/CombatSettings", order = -1003)]
public class CombatSettingsSO : ScriptableObject
{
    [field: SerializeField] public CombatSettings Value { get; private set; }
}