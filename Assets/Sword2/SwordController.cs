using UnityEngine;
using UnityEngine.InputSystem;

public class SwordController : MonoBehaviour
{
    //Stats Object
    [SerializeField] SwordFighterStats stats;
    
    //Game World References
    [SerializeField] SwordMode gameMode;
    [SerializeField] SwordController enemy;

    //Tracking Variables
    private float staminaTimer;
    private float stamina;
    private float health;
    private Vector2 stepMovement;
    private Vector2 swordMovement;
    private Vector3 targetPosition;

    //Hit Limbs
    [SerializeField] HitLimb helm;
    [SerializeField] HitLimb brestPlate;
    [SerializeField] HitLimb lShoulderPlate;
    [SerializeField] HitLimb lBracer;
    [SerializeField] HitLimb rShoulderPlate;
    [SerializeField] HitLimb rBracer;

    //Moving Limbs
    [SerializeField] MovingLimb rShoulder;
    [SerializeField] MovingLimb rElbow;
    [SerializeField] MovingLimb rWrist;
    [SerializeField] MovingLimb lShoulder;
    [SerializeField] MovingLimb lElbow;
    [SerializeField] MovingLimb lWrist;

    //Movements
    [SerializeField] SwordFightingMovement basicStance;
    [SerializeField] SwordFightingMovement offensiveStance;
    [SerializeField] SwordFightingMovement defensiveStance;
    [SerializeField] SwordFightingMovement topLeftStance;
    [SerializeField] SwordFightingMovement topRightStance;
    [SerializeField] SwordFightingMovement bottomLeftStance;
    [SerializeField] SwordFightingMovement bottomRightStance;
    [SerializeField] SwordFightingMovement tiredStance;

    //Sword
    [SerializeField] Sword sword;

    //Body
    [SerializeField] GameObject body;
    private Rigidbody rb;

    //Control logic variables
    private bool controlling;
    private bool stepping;
    private bool recoiling;

    //Get Functions
    public float GetStamina() { return 100 * stamina / stats.GetMaxStamina(); }
    public float GetHealth() { return 100 * health / stats.GetMaxHealth(); }
    public float GetHelm() { return 100 * helm.armour / helm.maxArmour; }
    public float GetBrest() { return 100 * brestPlate.armour / brestPlate.maxArmour; }
    public float GetLeftShoulder() { return 100 * lShoulderPlate.armour / lShoulderPlate.maxArmour; }
    public float GetLeftBracer() { return 100 * lBracer.armour / lBracer.maxArmour; }
    public float GetRightShoulder() { return 100 * rShoulderPlate.armour / rShoulderPlate.maxArmour; }
    public float GetRightBracer() { return 100 * rBracer.armour / rBracer.maxArmour; }

    //Set Functions
    public void SetControl(bool inControl = true) { controlling = inControl; }

    //State Machines 
    private enum Stances { basic, offensive, defensive, topLeft, topRight, bottomLeft, bottomRight, tired }
    private enum State { ready, fighting, tired, dead, won }

}
