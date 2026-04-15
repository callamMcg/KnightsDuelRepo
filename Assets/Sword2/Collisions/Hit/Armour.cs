using UnityEngine;
using System.Collections;

public class Armour : Hit2
{
    [SerializeField] float maxArmour;
    [SerializeField] float armourStrength;
    [SerializeField] BodyPart body;
    [SerializeField] bool breakable = true;
    [SerializeField] int UIIndex;
    private float armour;
    private Rigidbody rb;


    void Start()
    {
        armour = maxArmour;
        rb = GetComponent<Rigidbody>();
    }

    public override void HandleHit(Sword2 sword)
    {
        float dmg = sword.GetDamage() / armourStrength;
        armour -= sword.GetDamage() / armourStrength;
        controller.Push(sword.GetForceDirection());

        armour = Mathf.Clamp(armour, 0, maxArmour);
        controller.SignalHit(UIIndex);

        if (armour <= 0 && breakable)
        {
            transform.parent = null;
            rb.constraints = RigidbodyConstraints.None;
            body.Expose();
        }
        if(armour < -maxArmour / 2 && !breakable)
            StartCoroutine(Die());

        if (armour / maxArmour < 0.5f)
            controller.TakeDamage(dmg * (1 - armour / maxArmour));
    }

    public float GetArmourPercent()
    {
        return armour * 100 / maxArmour;
    }

    IEnumerator Die()
    {
        yield return new WaitForSeconds(2);
        controller.SetState(SwordController.States.dead);
        yield return new WaitForSeconds(5);
    }
}
