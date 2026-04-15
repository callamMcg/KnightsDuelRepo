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

    public void Step()
    {
        int ran = Random.Range(0, steps.Length -1);
        feet.clip = steps[ran];
        //feet.Play();
    }

    public void Pain()
    {
        if (screaming) return;
        int ran = Random.Range(0, pain.Length - 1);
        mouth.clip = pain[ran];
        mouth.volume = 0.8f;
        mouth.Play();
    }

    public void Scream()
    {
        if(!screaming) return;
        int ran = Random.Range(0, scream.Length - 1);
        mouth.clip = scream[ran];
        mouth.volume = 1f;
        screaming = true;
        mouth.Play();
    }

    public void MyArm()
    {
        int ran = Random.Range(0, myArm.Length - 1);
        mouth.clip = myArm[ran];
        mouth.volume = 1f;
        screaming = true;
        mouth.Play();
    }

    public void Ting()
    {
        int ran = Random.Range(0, ting.Length - 1);
        armour.clip = ting[ran];
        armour.Play();
    }

    public void Clud()
    {
        int ran = Random.Range(0, clud.Length - 1);
        armour.clip = clud[ran];
        armour.Play();
    }

    public float Win()
    {
        int ran = Random.Range(0, win.Length - 1);
        mouth.clip = win[ran];
        mouth.volume = 1f;
        screaming = true;
        //mouth.Play();
        return win[ran].length;
    }

    public void DrawWeapon()
    {
        int ran = Random.Range(0, drawWeapon.Length - 1);
        sword.clip = drawWeapon[ran];
        sword.Play();
    }
}
