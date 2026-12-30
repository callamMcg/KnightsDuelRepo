using System;
using UnityEngine;

//Everything that makes one fighter different from another. Add a fighter by making a new one of these
[CreateAssetMenu(fileName = "Fighter", menuName = "Scriptable Objects/Fighter")]
public class FighterDefinition : ScriptableObject
{
    //A stance that lasts for as long as its button is held
    [Serializable]
    public class HeldStance
    {
        //Name of the button's action in the input actions, for example Offensive
        public string action;
        public SwordStance stance;
    }

    //The look of the fighter
    [SerializeField] SwordController prefab;
    [SerializeField] SwordFighterStats stats;
    [SerializeField] FighterSounds sounds;

    //Stances that the fighter takes on their own
    [SerializeField] SwordStance basicStance;
    [SerializeField] SwordStance tiredStance;
    [SerializeField] SwordStance readyStance;
    [SerializeField] SwordStance victoryStance;
    //Stances that the player chooses
    [SerializeField] HeldStance[] heldStances;

    //Armour
    [SerializeField] ArmourStats helm;
    [SerializeField] ArmourStats brestPlate;
    [SerializeField] ArmourStats rShoulderPlate;
    [SerializeField] ArmourStats rBracer;
    [SerializeField] ArmourStats lShoulderPlate;
    [SerializeField] ArmourStats lBracer;

    //Get functions
    public SwordController GetPrefab() { return prefab; }
    public SwordFighterStats GetStats() { return stats; }
    public FighterSounds GetSounds() { return sounds; }
    public SwordStance GetBasicStance() { return basicStance; }
    public SwordStance GetTiredStance() { return tiredStance; }
    public SwordStance GetReadyStance() { return readyStance; }
    public SwordStance GetVictoryStance() { return victoryStance; }
    public ArmourStats GetHelm() { return helm; }
    public ArmourStats GetBrestPlate() { return brestPlate; }
    public ArmourStats GetRShoulderPlate() { return rShoulderPlate; }
    public ArmourStats GetRBracer() { return rBracer; }
    public ArmourStats GetLShoulderPlate() { return lShoulderPlate; }
    public ArmourStats GetLBracer() { return lBracer; }

    //The stance that belongs to a button, or null if this fighter doesn't have one for it
    public SwordStance GetHeldStance(string action)
    {
        foreach (HeldStance held in heldStances)
            if (held.action == action)
                return held.stance;
        return null;
    }
}
