using UnityEngine;
using UnityEngine.InputSystem;

public class SwordController : MonoBehaviour
{
    //-------------VARIABLES-------------\\

    //Stats Object
    [SerializeField] SwordFighterStats stats;
    
    //Game World References
    [SerializeField] SwordMode gameMode;
    [SerializeField] SwordController enemy;

    //Tracking Variables
    private float staminaTimer;
    private float stamina;
    private float health;
    private Vector3 targetPosition;
    private Vector2 swordMovement;

    //Hit Boxes
    [SerializeField] Head helm;
    [SerializeField] Body brestPlate;
    [SerializeField] Limb lShoulderPlate;
    [SerializeField] Limb lBracer;
    [SerializeField] Limb rShoulderPlate;
    [SerializeField] Limb rBracer;

    //Moving Limbs
    [SerializeField] MovingLimb rShoulder;
    [SerializeField] MovingLimb rElbow;
    [SerializeField] MovingLimb rWrist;
    [SerializeField] MovingLimb lShoulder;
    [SerializeField] MovingLimb lElbow;
    [SerializeField] MovingLimb lWrist;

    //Stances
    [SerializeField] SwordStance basicStance;
    [SerializeField] SwordStance offensiveStance;
    [SerializeField] SwordStance defensiveStance;
    [SerializeField] SwordStance topLeftStance;
    [SerializeField] SwordStance topRightStance;
    [SerializeField] SwordStance bottomLeftStance;
    [SerializeField] SwordStance bottomRightStance;
    [SerializeField] SwordStance tiredStance;

    //Sword
    [SerializeField] Sword2 sword;
    private Vector2 weaponInput;
    private Vector2 reboundInput;
    private float reboundTimer;
    private bool rRebound;
    private bool lRebound;
    [SerializeField] float readyTimerMax;
    private float readyTimer = 0;

    //Body
    [SerializeField] GameObject body;
    private Rigidbody rb;

    //Camera
    private Camera eyes;
    public GameObject focus;

    //Control logic variables
    private bool controlling;
    private bool stepping;
    private bool recoiling;

    //State Machines 
    public enum Stances { basic, offensive, defensive, topLeft, topRight, bottomLeft, bottomRight, tired }
    public Stances stance;
    public enum States { ready, fighting, rebounding, dead, won }
    private States state;




    //-------------FUNCTIONS------------\\

    //Get Function
    public float GetStamina() { return 100 * stamina / stats.GetMaxStamina(); }
    public float GetHealth() { return 100 * health / stats.GetMaxHealth(); }
    public float GetHelm() { return helm.GetArmourPercent(); }
    public float GetBrest() { return brestPlate.GetArmourPercent(); }
    public float GetLeftShoulder() { return lShoulderPlate.GetArmourPercent(); }
    public float GetLeftBracer() { return lBracer.GetArmourPercent(); }
    public float GetRightShoulder() { return rShoulderPlate.GetArmourPercent(); }
    public float GetRightBracer() { return rBracer.GetArmourPercent(); }

    //Set Function
    public void SetControl(bool inControl = true) { controlling = inControl; }
    public void SetFocus(GameObject newFocus) { focus = newFocus; }
    public void TakeDamage(float damage) { health -= damage; if (health < 0) SetState(States.dead); }
    public void LoseStamina(float loss) { stamina -= loss; staminaTimer = stats.GetStaminaRechargeBuffer(); if (stamina < stats.GetMinStamina()) SetStance(Stances.tired); }

    //State Change Function
    private void SetStance(Stances newStance) 
    {
        stance = newStance;

        switch (stance)
        {
            case Stances.basic:
                ManageLimbMovements(basicStance);
                Debug.Log("F");

                break;
            case Stances.offensive:
                ManageLimbMovements(offensiveStance);
                break;
            case Stances.defensive:
                ManageLimbMovements(defensiveStance);
                break;
            case Stances.topLeft:
                ManageLimbMovements(topLeftStance);
                break;
            case Stances.topRight:
                ManageLimbMovements(topRightStance);
                break;
            case Stances.bottomLeft:
                ManageLimbMovements(bottomLeftStance);
                Debug.Log("R");

                break;
            case Stances.bottomRight:
                ManageLimbMovements(bottomRightStance);
                break;
            case Stances.tired:
                ManageLimbMovements(tiredStance);
                break;
            default:
                Debug.LogError("Stance not recognised");
                SetStance(Stances.basic);
                break;
        }
    }
    public void SetState(States newState)
    {
        state = newState;

        switch (state)
        {
            case States.ready:
                SetStance(Stances.bottomLeft);
                break;
            case States.fighting:
                if (stance == Stances.bottomLeft) SetStance(Stances.basic);
                break;
            case States.rebounding:
                Debug.Log("Rebounding");
                break;
            case States.dead:
                Debug.Log("Die");
                break;
            case States.won:
                Debug.Log("Won");
                break;
        }
    }




    //-------------CUSTOM METHODS------------\\

    //Manage how the limbs are rotated depending on the control of the character
    void RotateLimbs()
    {
        switch (state)
        {
            case States.ready:
                //SetState(States.fighting);
                if (readyTimer < 0) { SetState(States.fighting); SetStance(Stances.basic); }
                else if (weaponInput.y > 0) readyTimer -= Time.deltaTime;
                else readyTimer += Time.deltaTime;
                readyTimer = Mathf.Clamp(readyTimer, -0.1f, readyTimerMax);
                RotateRight(weaponInput);
                RotateLeft(weaponInput);
                break;
            
            case States.fighting:
                if (weaponInput.x < 0) sword.SetForceDirection(Vector3.right * -1);
                else sword.SetForceDirection(Vector3.right);
                
                RotateRight(weaponInput);
                RotateLeft(weaponInput);
                break;
            
            case States.rebounding:
                reboundTimer -= Time.deltaTime;
                
                if (reboundTimer < 0)
                    SetState(States.fighting);
                
                if (rRebound)
                    RotateRight(reboundInput);
                else
                    RotateRight(weaponInput);
                
                if (lRebound)
                    RotateLeft(reboundInput);
                else
                    RotateLeft(weaponInput);
                break;

            default:
                break;
        }
    }

    //Rotate limbs using a 2D Vector
    void RotateRight(Vector2 rotation)
    {
        rWrist.Rotate(rotation, rElbow.transform.eulerAngles);
        rElbow.Rotate(rotation, rShoulder.transform.eulerAngles);
        rShoulder.Rotate(rotation, transform.eulerAngles);
        if(weaponInput.magnitude > stats.GetSwingThreshold())
            LoseStamina(stats.GetSwingCost() * Time.deltaTime);
    }
    void RotateLeft(Vector2 rotation)
    {
        lWrist.Rotate(rotation, lElbow.transform.eulerAngles);
        lElbow.Rotate(rotation, lShoulder.transform.eulerAngles);
        lShoulder.Rotate(rotation, transform.eulerAngles);
    }

    //If the stance was cancled set stance to basic, otherwise set stance to new stance
    void HandleStanceChange(InputAction.CallbackContext action, Stances newStance) 
    {
        if (stance == Stances.tired || state != States.fighting) return;
        if (action.canceled) SetStance(Stances.basic); 
        else SetStance(newStance); 
    }

    //Set the limits and the speed of the limbs using the new stance
    void ManageLimbMovements(SwordStance newStance)
    {
        rShoulder.ChangeMovement(newStance.GetRShoulderMovement());
        rElbow.ChangeMovement(newStance.GetRElbowMovement());
        rWrist.ChangeMovement(newStance.GetRWristMovement());
        lShoulder.ChangeMovement(newStance.GetLShoulderMovement());
        lElbow.ChangeMovement(newStance.GetLElbowMovement());
        lWrist.ChangeMovement(newStance.GetLWristMovement());
        sword.coefficiency = newStance.GetForce();
        sword.SetDamage(newStance.GetDamage());
    }

    //Set the target position to match the direction of the input at the size of the characters step distance relative to the player
    void Step(Vector2 movement) 
    { 
        movement *= stats.GetStepDistance();  
        targetPosition = transform.position + transform.forward * movement.y + transform.right * movement.x; 
        stepping = true;
        LoseStamina(stats.GetStepCost());
    }

    //Smoothly move towards the target and, if near the target, stop stepping
    void MoveBody() 
    {
        transform.position = Vector3.Lerp(transform.position, targetPosition, stats.GetStepSpeed() * Time.deltaTime); 
        if ((transform.position - targetPosition).magnitude < 0.1f) stepping = false;
        if (focus != null)
        {
            Vector3 look = focus.transform.position;
            look.y = transform.position.y;
            transform.LookAt(look);
        }
    }

    //Stop limb rotation and rebound off of something
    public void Rebound(Vector3 normal, float coefficiency, float time, bool right, bool left)
    {
        SetControl(false);

        SetState(States.rebounding);
        
        Vector3 relativeNormal = transform.TransformDirection(normal);
        reboundInput = new Vector2(relativeNormal.x, relativeNormal.y) * coefficiency;

        reboundTimer = time;
        rRebound = right;
        lRebound = left;
    }

    //Regain stamina if the buffer is over
    void RegainStamina()
    {
        if (staminaTimer < 0) stamina += stats.GetStaminaRechargeRate() * Time.deltaTime;
        else staminaTimer -= Time.deltaTime;
        stamina = Mathf.Clamp(stamina, 0, stats.GetMaxStamina());
        if(stamina > stats.GetMinStamina() && stance == Stances.tired)
            SetStance(Stances.basic);
    }



    //-------------INPUT METHODS------------\\
    
    //Change the weapon input
    public void OnMoveWeapon(InputAction.CallbackContext action) { weaponInput = action.ReadValue<Vector2>(); }
    
    //When first pressed, step
    public void OnMoveBody(InputAction.CallbackContext action) { if(action.started) Step(action.ReadValue<Vector2>()); }

    //Change to the right stance
    public void OnOffensive(InputAction.CallbackContext action) { HandleStanceChange(action, Stances.offensive); }
    public void OnDefensive(InputAction.CallbackContext action) { HandleStanceChange(action, Stances.defensive); }
    public void OnTopLeft(InputAction.CallbackContext action) { HandleStanceChange(action, Stances.topLeft); }
    public void OnTopRight(InputAction.CallbackContext action) { HandleStanceChange(action, Stances.topRight); }
    public void OnBottomLeft(InputAction.CallbackContext action) { HandleStanceChange(action, Stances.bottomLeft); }
    public void OnBottomRight(InputAction.CallbackContext action) { HandleStanceChange(action, Stances.bottomRight); }




    //-------------UNITY METHODS------------\\
    void Awake()
    {
        SetState(States.ready);
        health = stats.GetMaxHealth();
        stamina = stats.GetMaxStamina();
        readyTimer = readyTimerMax;
    }

    void Update()
    {
        RotateLimbs();

        if (readyTimer > 0)
        {
            Debug.Log(gameObject);
            SetState(States.ready);
        }
        if (stepping)
            MoveBody();

        RegainStamina();
    }
}
