using UnityEngine;

public class Armour : Hit2
{
    [SerializeField] float maxArmour;
    [SerializeField] float armourStrength;
    [SerializeField] BodyPart body;
    private float armour;
    private Rigidbody rb;

    void Start()
    {
        armour = maxArmour;
        rb = GetComponent<Rigidbody>();
    }

    public override void HandleHit(Sword2 sword)
    {
        armour -= sword.GetDamage() / armourStrength;
        if(armour < 0)
        {
            transform.parent = null;
            rb.constraints = RigidbodyConstraints.None;
            body.Expose();
        }
        if(armour / maxArmour < 0.5f)
            controller.TakeDamage(sword.GetDamage() / armourStrength);
    }

    public float GetArmourPercent()
    {
        return armour * 100 / maxArmour;
    }

}
