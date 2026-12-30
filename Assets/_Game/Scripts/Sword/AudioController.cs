using UnityEngine;

public class AudioController : MonoBehaviour
{
    [SerializeField] AudioSource mouth;
    [SerializeField] AudioSource feet;
    [SerializeField] AudioSource sword;
    [SerializeField] AudioSource armour;

    [SerializeField] AudioClip[] steps;
    [SerializeField] AudioClip[] drawWeapon;
    [SerializeField] AudioClip[] pain;
    [SerializeField] AudioClip[] myArm;
    [SerializeField] AudioClip[] scream;
    [SerializeField] AudioClip[] ting;
    [SerializeField] AudioClip[] clud;
    [SerializeField] AudioClip[] win;

    private bool screaming = false;
    private SwordController controller;

    //Make a sound whenever something happens to the fighter
    void Start()
    {
        controller = GetComponent<SwordController>();
        controller.Health.Damaged += Pain;
        controller.StateChanged += OnStateChanged;
        controller.WeaponDrawn += DrawWeapon;
        controller.Stepped += Step;
        controller.LimbSevered += MyArm;
        controller.SwordHit += OnSwordHit;
    }

    void OnStateChanged(SwordController.States state)
    {
        if (state == SwordController.States.dead && !controller.Beheaded)
            Scream();
    }

    void OnSwordHit(CollisionManager.collisionTypes target)
    {
        switch (target)
        {
            case CollisionManager.collisionTypes.sword:
                Ting();
                break;
            case CollisionManager.collisionTypes.shield:
            case CollisionManager.collisionTypes.armour:
                Clud();
                break;
        }
    }

    void Step()
    {
        int ran = Random.Range(0, steps.Length);
        feet.clip = steps[ran];
        feet.Play();
    }

    void Pain()
    {
        if (screaming || controller.Beheaded) return;
        int ran = Random.Range(0, pain.Length);
        mouth.clip = pain[ran];
        mouth.volume = 0.8f;
        mouth.Play();
    }

    void Scream()
    {
        if (screaming) return;
        int ran = Random.Range(0, scream.Length);
        mouth.clip = scream[ran];
        mouth.volume = 1f;
        screaming = true;
        mouth.Play();
    }

    void MyArm()
    {
        int ran = Random.Range(0, myArm.Length);
        mouth.clip = myArm[ran];
        mouth.volume = 1f;
        screaming = true;
        mouth.Play();
    }

    void Ting()
    {
        int ran = Random.Range(0, ting.Length);
        armour.clip = ting[ran];
        armour.Play();
    }

    void Clud()
    {
        int ran = Random.Range(0, clud.Length);
        armour.clip = clud[ran];
        armour.Play();
    }

    public float Win()
    {
        int ran = Random.Range(0, win.Length);
        mouth.clip = win[ran];
        mouth.volume = 1f;
        screaming = true;
        //mouth.Play();
        return win[ran].length;
    }

    void DrawWeapon()
    {
        int ran = Random.Range(0, drawWeapon.Length);
        sword.clip = drawWeapon[ran];
        sword.Play();
    }
}
