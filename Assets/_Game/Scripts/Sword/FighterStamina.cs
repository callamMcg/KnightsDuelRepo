using System;
using UnityEngine;

//The stamina of a fighter. It recharges once nothing has been spent for as long as the cooldown
public class FighterStamina
{
    private readonly SwordFighterStats stats;
    private float current;
    private float cooldownTimer;

    public event Action Changed;

    public FighterStamina(SwordFighterStats fighterStats)
    {
        stats = fighterStats;
        current = stats.GetMaxStamina();
    }

    public float Percent { get { return 100 * current / stats.GetMaxStamina(); } }
    //Is there too little stamina to keep fighting
    public bool IsLow { get { return current < stats.GetMinStamina(); } }

    public void Spend(float cost, float cooldown)
    {
        cooldownTimer = cooldown;
        Set(current - cost);
    }

    public void Recharge(float deltaTime)
    {
        if (cooldownTimer < 0) Set(current + stats.GetStaminaRechargeRate() * deltaTime);
        else cooldownTimer -= deltaTime;
    }

    private void Set(float stamina)
    {
        stamina = Mathf.Clamp(stamina, 0, stats.GetMaxStamina());
        if (stamina == current) return;

        current = stamina;
        Changed?.Invoke();
    }
}
