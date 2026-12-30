using UnityEngine;
using System.Collections;

public class Armour : HitBox
{
    [SerializeField] BodyPart body;
    [SerializeField] int UIIndex;
    private ArmourStats stats;
    private float armour;
    private Rigidbody rb;

    public void Setup(ArmourStats armourStats)
    {
        stats = armourStats;
        armour = stats.max;
    }

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    public override void HandleHit(Sword sword)
    {
        float dmg = sword.GetDamage() / stats.strength;
        armour -= sword.GetDamage() / stats.strength;
        controller.Push(sword.GetForceDirection());

        //Unbreakable armour can be beaten past 0, down to the point where the blows kill
        float minArmour = stats.breakable ? 0 : -stats.max / 2;
        armour = Mathf.Clamp(armour, minArmour, stats.max);
        controller.SignalHit(UIIndex);

        if (armour <= 0 && stats.breakable)
        {
            transform.parent = null;
            rb.constraints = RigidbodyConstraints.None;
            body.Expose();
        }
        if (armour <= minArmour && !stats.breakable)
            StartCoroutine(Die());

        float armourLeft = GetArmourPercent() / 100;
        if (armourLeft < 0.5f)
            controller.TakeDamage(dmg * (1 - armourLeft));
    }

    public float GetArmourPercent()
    {
        return Mathf.Max(armour, 0) * 100 / stats.max;
    }

    IEnumerator Die()
    {
        yield return new WaitForSeconds(2);
        controller.SetState(SwordController.States.dead);
        yield return new WaitForSeconds(5);
    }
}
