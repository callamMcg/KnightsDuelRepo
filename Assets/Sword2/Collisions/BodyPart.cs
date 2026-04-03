using UnityEngine;
using System.Collections;
using UnityEngine.VFX;

public class BodyPart : Hit2
{
    [SerializeField] float maxHealth;
    [SerializeField] VisualEffect blood;
    private float health;
    private bool exposed;
    private bool severed;
    private Rigidbody rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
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

        if (health < 0)
        {
            rb.constraints = RigidbodyConstraints.None;
            transform.parent = null;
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
