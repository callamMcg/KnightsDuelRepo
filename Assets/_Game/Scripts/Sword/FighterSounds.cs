using UnityEngine;

//The sounds of a fighter. One is picked at random from a list each time
[CreateAssetMenu(fileName = "FighterSounds", menuName = "Scriptable Objects/FighterSounds")]
public class FighterSounds : ScriptableObject
{
    [SerializeField] AudioClip[] steps;
    [SerializeField] AudioClip[] drawWeapon;
    [SerializeField] AudioClip[] pain;
    [SerializeField] AudioClip[] myArm;
    [SerializeField] AudioClip[] scream;
    [SerializeField] AudioClip[] ting;
    [SerializeField] AudioClip[] clud;
    [SerializeField] AudioClip[] win;

    public AudioClip GetStep() { return Pick(steps); }
    public AudioClip GetDrawWeapon() { return Pick(drawWeapon); }
    public AudioClip GetPain() { return Pick(pain); }
    public AudioClip GetMyArm() { return Pick(myArm); }
    public AudioClip GetScream() { return Pick(scream); }
    public AudioClip GetTing() { return Pick(ting); }
    public AudioClip GetClud() { return Pick(clud); }
    public AudioClip GetWin() { return Pick(win); }

    static AudioClip Pick(AudioClip[] clips) { return clips[Random.Range(0, clips.Length)]; }
}
