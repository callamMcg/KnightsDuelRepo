using UnityEngine;
using System.Collections;
using UnityEngine.VFX;

public class BodyPart : Hit2
{
    [SerializeField] float maxHealth;
    [SerializeField] VisualEffect blood;
    [SerializeField] GameObject joint;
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

    public override void HandleHit(Sword2 sword)
    {
        if(!exposed || severed) return;
        
        health -= sword.GetDamage();
        Debug.Log(sword.GetDamage());
        controller.TakeDamage(sword.GetDamage());
        controller.Push(sword.GetForceDirection());
        if (health < 0)
        {
            if(rb != null)
                rb.constraints = RigidbodyConstraints.None;
            joint.transform.parent = null;
            StartCoroutine(Die());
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
