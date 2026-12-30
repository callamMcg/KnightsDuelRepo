using UnityEngine;
using System.Collections;

public class Armour : HitBox
{
    [SerializeField] BodyPart body;
    [SerializeField] int UIIndex;
    private ArmourHealth armour;
    private Rigidbody rb;

    public void Setup(ArmourStats armourStats)
    {
        armour = new ArmourHealth(armourStats);
    }

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    public override void HandleHit(Sword sword)
    {
        float damage = armour.TakeDamage(sword.GetDamage());
        controller.Push(sword.GetForceDirection());
        controller.SignalHit(UIIndex);

        if (armour.IsBroken)
        {
            Detach();
            transform.parent = null;
            rb.constraints = RigidbodyConstraints.None;
            body.Expose();
        }
        if (armour.IsFatal)
            StartCoroutine(Die());

        if (damage > 0)
            controller.TakeDamage(damage);
    }

    public float GetArmourPercent()
    {
        return armour.Percent;
    }

    IEnumerator Die()
    {
        yield return new WaitForSeconds(2);
        controller.SetState(SwordController.States.dead);
        yield return new WaitForSeconds(5);
    }
}
