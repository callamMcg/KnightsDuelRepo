using UnityEngine;
using System.Collections;
using UnityEngine.VFX;

public class BodyPart : HitBox
{
    [SerializeField] float maxHealth;
    [SerializeField] VisualEffect blood;
    [SerializeField] GameObject joint;
    [SerializeField] bool head;
    [SerializeField] int UIIndex;
    private float health;
    private bool exposed;
    private bool severed;
    private Rigidbody rb;

    private void Start()
    {
        rb = joint.GetComponent<Rigidbody>();
        health = maxHealth;
        blood.SetBool("Start", false);
    }
    public void Expose() 
    { 
        exposed = true;
    }
    public bool IsExposed() { return exposed; }

    public override void HandleHit(Sword sword)
    {
        if(!exposed || severed) return;
        
        health -= sword.GetDamage();
        //Before the damage is dealt, so that a killing blow to the neck doesn't scream
        if (health < 0 && head)
            controller.Decapitate();
        controller.TakeDamage(sword.GetDamage());
        controller.Push(sword.GetForceDirection());
        controller.SignalHit(UIIndex);
        if (health < 0)
        {
            if(rb != null)
            {
                rb.constraints = RigidbodyConstraints.None;
                rb.AddForce(sword.GetForceDirection() * sword.GetDamage());
            }
            joint.transform.parent = null;
            //Everything on the severed limb stops counting as part of the body
            foreach (BodyPart part in joint.GetComponentsInChildren<BodyPart>())
                part.severed = true;
            StartCoroutine(Die());
            if (!head)
                controller.SeverLimb();
        }
    }

    IEnumerator Die()
    {
        blood.SetBool("Start", true);
        yield return new WaitForSeconds(2);
        controller.SetState(SwordController.States.dead);
        yield return new WaitForSeconds(5);
        blood.SetBool("Start", false);
    }
}
