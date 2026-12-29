using UnityEngine;

/// <summary>
/// MB class responsible for loading SO data into GameRules, for quick static access to those rules from anywhere.
/// </summary>
public class DataInitializer : MonoBehaviour
{
    [SerializeField, InlineSO] private CombatSettingsSO combatSettingsSO;
    [SerializeField, InlineSO] private AnimHashesSO animHashesSO;


    private void Awake()
    {
        GameRules.SetGameRules(combatSettingsSO.Value, animHashesSO.Value);
    }
}