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


    //Awake so that the armour is ready when the UI first shows it
    void Awake()
    {
        armour = maxArmour;
        rb = GetComponent<Rigidbody>();
    }

    public override void HandleHit(Sword2 sword)
    {
        float dmg = sword.GetDamage() / armourStrength;
        armour -= sword.GetDamage() / armourStrength;
        controller.Push(sword.GetForceDirection());

        //Unbreakable armour can be beaten past 0, down to the point where the blows kill
        float minArmour = breakable ? 0 : -maxArmour / 2;
        armour = Mathf.Clamp(armour, minArmour, maxArmour);
        controller.SignalHit(UIIndex);

        if (armour <= 0 && breakable)
        {
            transform.parent = null;
            rb.constraints = RigidbodyConstraints.None;
            body.Expose();
        }
        if (armour <= minArmour && !breakable)
            StartCoroutine(Die());

        float armourLeft = GetArmourPercent() / 100;
        if (armourLeft < 0.5f)
            controller.TakeDamage(dmg * (1 - armourLeft));
    }

    public float GetArmourPercent()
    {
        return Mathf.Max(armour, 0) * 100 / maxArmour;
    }

    IEnumerator Die()
    {
        yield return new WaitForSeconds(2);
        controller.SetState(SwordController.States.dead);
        yield return new WaitForSeconds(5);
    }
}
