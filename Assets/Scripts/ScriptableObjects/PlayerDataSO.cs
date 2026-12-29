using Fire_Pixel.Utility;
using System;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerData", menuName = "ScriptableObjects/Combat/PlayerData", order = -1003)]
public class PlayerDataSO : ScriptableObject
{
    [field: SerializeField] public byte PlayerId { get; private set; }
    [field: SerializeField, InspectorReadOnly] public float Health { get; private set; }
    [field: SerializeField, InspectorReadOnly] public bool IsInvulnerable { get; private set; }
    public bool IsDead => Health <= 0;

    public event Action<float> OnHealthChanged;
    public event Action<float> OnDamageTaken;
    public event Action<byte> OnFighterDied;


    public void SetHealth(float newHealth)
    {
        Health = newHealth;
        OnHealthChanged?.Invoke(Health);
    }
    public bool TakeDamage(float amount)
    {
        Health -= amount;
        OnHealthChanged?.Invoke(Health);
        OnDamageTaken?.Invoke(Health);

        if (IsDead)
        {
            IsInvulnerable = true;
            ScheduleManager.Schedule(RemoveInvulnerability, I_FRAME_DURATION);
            OnFighterDied?.Invoke(PlayerId);
            return true;
        }
        return false;
    }

    public const float I_FRAME_DURATION = 2;
    private void RemoveInvulnerability()
    {
        SetHealth(GameRules.CombatSettings.Fighter.StartHealth);
        IsInvulnerable = false;
    }
}