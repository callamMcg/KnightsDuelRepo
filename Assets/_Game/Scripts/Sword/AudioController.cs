using UnityEngine;

public class AudioController : MonoBehaviour
{
    [SerializeField] AudioSource mouth;
    [SerializeField] AudioSource feet;
    [SerializeField] AudioSource sword;
    [SerializeField] AudioSource armour;

    private bool screaming = false;
    private SwordController controller;
    private FighterSounds sounds;

    //Make a sound whenever something happens to the fighter
    void Start()
    {
        controller = GetComponent<SwordController>();
        sounds = controller.Definition.GetSounds();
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
        feet.clip = sounds.GetStep();
        feet.Play();
    }

    void Pain()
    {
        if (screaming || controller.Beheaded) return;
        mouth.clip = sounds.GetPain();
        mouth.volume = 0.8f;
        mouth.Play();
    }

    void Scream()
    {
        if (screaming) return;
        mouth.clip = sounds.GetScream();
        mouth.volume = 1f;
        screaming = true;
        mouth.Play();
    }

    void MyArm()
    {
        mouth.clip = sounds.GetMyArm();
        mouth.volume = 1f;
        screaming = true;
        mouth.Play();
    }

    void Ting()
    {
        armour.clip = sounds.GetTing();
        armour.Play();
    }

    void Clud()
    {
        armour.clip = sounds.GetClud();
        armour.Play();
    }

    public float Win()
    {
        mouth.clip = sounds.GetWin();
        mouth.volume = 1f;
        screaming = true;
        //mouth.Play();
        return mouth.clip.length;
    }

    void DrawWeapon()
    {
        sword.clip = sounds.GetDrawWeapon();
        sword.Play();
    }
}
