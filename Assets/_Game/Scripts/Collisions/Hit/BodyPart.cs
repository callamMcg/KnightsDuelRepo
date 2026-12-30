using UnityEngine;
using System.Collections;
using UnityEngine.VFX;

public class BodyPart : Hit2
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

    public override void HandleHit(Sword2 sword)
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
            StartCoroutine(Die());
            if (!head)
                controller.SeverLimb();
        }
    }

    IEnumerator Die()
    {
        blood.SetBool("Start", true);
        if(!head) controller.MyArm();
        yield return new WaitForSeconds(2);
        controller.SetState(SwordController.States.dead);
        yield return new WaitForSeconds(5);
        blood.SetBool("Start", false);
    }
}
