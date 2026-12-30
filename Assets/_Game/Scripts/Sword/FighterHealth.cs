using System;
using UnityEngine;

//The health of a fighter, from the maximum down to 0
public class FighterHealth
{
    private readonly float max;
    private float current;

    public event Action Changed;
    public event Action Damaged;
    public event Action Died;

    public FighterHealth(float maxHealth)
    {
        max = maxHealth;
        current = maxHealth;
    }

    public float Percent { get { return 100 * current / max; } }
    public bool IsDead { get { return current <= 0; } }

    public void TakeDamage(float damage)
    {
        if (IsDead) return;

        current = Mathf.Max(current - damage, 0);
        Changed?.Invoke();
        Damaged?.Invoke();
        if (IsDead) Died?.Invoke();
    }

    //Die without taking damage, for example from losing a limb
    public void Kill()
    {
        if (IsDead) return;

        current = 0;
        Changed?.Invoke();
        Died?.Invoke();
    }
}
