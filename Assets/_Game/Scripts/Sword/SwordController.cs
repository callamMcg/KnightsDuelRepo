using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class SwordController : MonoBehaviour
{
    //-------------VARIABLES-------------\\

    //Stats Object
    [SerializeField] SwordFighterStats stats;

    //UI Assignment
    [SerializeField] Canvas UI;

    //Game World References
    [SerializeField] SwordGameMode gameMode;
    [SerializeField] SwordController enemy;
    [SerializeField] GameObject king;

    //Tracking Variables
    private float staminaTimer;
    private float staminaCooldown;
    private float stamina;
    private float health;
    private Vector3 targetPosition;
    private Vector2 swordMovement;

    //Hit Boxes
    [SerializeField] Armour helm;
    [SerializeField] Armour brestPlate;
    [SerializeField] Armour rShoulderPlate;
    [SerializeField] Armour rBracer;
    [SerializeField] Armour lShoulderPlate;
    [SerializeField] Armour lBracer;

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
    private float swingCost;
    private Vector2 weaponInput;
    private Vector2 reboundInput;
    private float reboundTimer;
    private bool rRebound;
    private bool lRebound;
    [SerializeField] float readyTimerMax;
    private float readyTimer = 0;
    private float swordSpeed;
    public bool sheathed = true;

    //Body
    [SerializeField] GameObject body;
    [SerializeField] float maxDistance;
    private Rigidbody rb;
    private Vector3 bodyAngle;

    //Camera
    [SerializeField] Camera eyes;
    private GameObject focus;
    private Vector3 look;
    private bool shaking = false;
    [SerializeField] float shakeSize = 0.05f;
    private float shakeTimer = 0;
    private Vector3 eyePos;

    //Control logic variables
    private bool controlling;
    private bool pushed;
    private bool stepping;
    private bool recoiling;

    //State Machines 
    public enum Stances { basic, offensive, defensive, topLeft, topRight, bottomLeft, bottomRight, tired }
    private Stances stance;
    public enum States { ready, fighting, rebounding, dead, won }
    public States state;

    //Audio
    AudioController audioController;
    [SerializeField] CameraManager kingCam;
    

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
    public void TakeDamage(float damage) 
    { 
        health -= damage;
        if (health < 0) SetState(States.dead);
        audioController.Pain();
    }
    public void LoseStamina(float loss) { stamina -= loss; staminaTimer = staminaCooldown; if (stamina < stats.GetMinStamina()) SetStance(Stances.tired); }

    //State Change Function
    private void SetStance(Stances newStance) 
    {
        stance = newStance;

        switch (stance)
        {
            case Stances.basic:
                ManageLimbMovements(basicStance);
                break;
            case Stances.offensive:
                ManageLimbMovements(offensiveStance);
                break;
            case Stances.defensive:
                ManageLimbMovements(defensiveStance);
                break;
            case Stances.topLeft:
                Debug.Log("TopLeft");
                ManageLimbMovements(topLeftStance);
                break;
            case Stances.topRight:
                ManageLimbMovements(topRightStance);
                break;
            case Stances.bottomLeft:
                ManageLimbMovements(bottomLeftStance);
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
        if (state == States.won || state == States.dead) return;

        state = newState;

        switch (state)
        {
            case States.ready:
                SetStance(Stances.bottomLeft);
                if (king != null)
                    SetFocus(king);
                break;
            case States.fighting:
                if (sheathed) sheathed = false;
                if (enemy != null)
                    SetFocus(enemy.gameObject);
                if (stance == Stances.bottomLeft) SetStance(Stances.basic); 
                break;
            case States.rebounding:
                break;
            case States.dead:
                health = 0;
                if(!gameMode.head)
                    audioController.Scream();
                StartCoroutine(Dying());
                if (bodyAngle == Vector3.zero) bodyAngle = transform.rotation.eulerAngles + Vector3.right * -90;
                enemy.SetState(States.won);
                break;
            case States.won:
                if (king != null)
                    StartCoroutine(Winning());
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
                if (readyTimer < 0) { SetState(States.fighting); SetStance(Stances.basic); audioController.DrawWeapon(); }
                else if (weaponInput.y > 0) readyTimer -= Time.deltaTime;
                else readyTimer += Time.deltaTime;
                readyTimer = Mathf.Clamp(readyTimer, -0.1f, readyTimerMax);
                RotateRight(weaponInput);
                RotateLeft(weaponInput);
                gameMode.StartRecording();
                break;
            
            case States.fighting:
                if (weaponInput.x < 0) sword.SetForceDirection(Vector3.right * -1);
                else sword.SetForceDirection(Vector3.right);
                RotateRight(weaponInput * swordSpeed);
                RotateLeft(weaponInput * swordSpeed);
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

            case States.won:
                RotateRight(Vector2.zero);
                RotateLeft(Vector2.zero);
                kingCam.ManagePlayback(weaponInput.x);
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
            LoseStamina(swingCost * Time.deltaTime);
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
        swingCost = newStance.GetSwingCost();
        staminaCooldown = newStance.GetStaminaCooldown();
        swordSpeed = newStance.GetSpeed();
    }

    //Set the target position to match the direction of the input at the size of the characters step distance relative to the player
    void Step(Vector2 movement) 
    { 
        audioController.Step();
        movement *= stats.GetStepDistance();  
        if((targetPosition- enemy.transform.position).magnitude < maxDistance)
            movement.y = Mathf.Clamp(movement.y, -stats.GetStepDistance(), 0);
        targetPosition = transform.position + transform.forward * movement.y + transform.right * movement.x;
        targetPosition.z = Mathf.Clamp(targetPosition.z, -4, 11);
        targetPosition.x = Mathf.Clamp(targetPosition.x, -20, 20);
        stepping = true;
        LoseStamina(stats.GetStepCost());
    }

    public void Push(Vector3 movement)
    {
        pushed = true;
        movement.y = 0;
        targetPosition = transform.position + movement;
        targetPosition.z = Mathf.Clamp(targetPosition.z, -4, 11);
        targetPosition.x = Mathf.Clamp(targetPosition.x, -20, 20);
    }

    //Smoothly move towards the target and, if near the target, stop stepping
    void MoveBody()
    {
            transform.position = Vector3.Lerp(transform.position, targetPosition, stats.GetStepSpeed() * Time.deltaTime);
            if ((transform.position - targetPosition).magnitude < 0.1f) { stepping = false; pushed = false; }
    }

    void DeadBody()
    {
        transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.Euler(bodyAngle), Time.deltaTime);
    }
    void MoveFocus()
    {
        look = Vector3.Lerp(look, focus.transform.position, stats.GetLookSpeed() * Time.deltaTime); ;
        look.y = transform.position.y;
        transform.LookAt(look);
    }

    //Stop limb rotation and rebound off of something
    public void Rebound(Vector3 normal, float coefficiency, float time, bool right, bool left)
    {
        SetState(States.rebounding);

        if (state != States.rebounding) return;
        SetControl(false);

        Vector3 relativeNormal = transform.TransformDirection(normal);
        reboundInput = new Vector2(relativeNormal.x, relativeNormal.y) * coefficiency;

        reboundTimer = time;
        lRebound = left;
        rRebound = right;
        if (stance == Stances.defensive) lRebound = false;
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

    public void StartShake()
    {
        shaking = true;
        shakeTimer = 0;
        shakeSize = 0.05f + (0.1f * (1 - GetHealth() / 100));
    }

    void Shake()
    {
        eyes.transform.position = eyes.transform.position + Random.insideUnitSphere * shakeSize;
        shakeTimer += Time.deltaTime;
        if(shakeTimer > 0.15f)
        {
            shaking = false;
            eyes.transform.position = transform.position + eyePos;
        }
    }

    public void SignalHit(int UIIndex)
    {
        StartCoroutine(GetComponent<SwordUI>().SignalHit(UIIndex));
    }

    public void Ting()
    {
        audioController.Ting();
    }
    public void Clud()
    {
        audioController.Clud();
    }
    public void MyArm()
    {
        audioController.MyArm();
    }

    IEnumerator Dying()
    {
        yield return new WaitForSeconds(6);
        //gameMode.EndGame();
    }

    IEnumerator Winning()
    {
        Debug.Log("Winning");
        SetStance(Stances.topRight);
        yield return new WaitForSeconds(2);
        SetFocus(king);
        float timeDelay = audioController.Win();
        yield return new WaitForSeconds(timeDelay);
        SetStance(Stances.bottomLeft);
        yield return new WaitForSeconds(timeDelay);
        gameMode.EndGame();

    }

    public void Decapitate()
    {
        gameMode.head = true;
    }
    public void SeverLimb()
    {
        gameMode.arm = true;
    }
    //-----------------------INPUT METHODS----------------------\\

    //Change the weapon input
    public void OnMoveWeapon(InputAction.CallbackContext action) { weaponInput = action.ReadValue<Vector2>(); }
    
    //When first pressed, step
    public void OnMoveBody(InputAction.CallbackContext action) { if(action.started) Step(action.ReadValue<Vector2>()); }

    //Change to the right stance
    public void OnOffensive(InputAction.CallbackContext action) { HandleStanceChange(action, Stances.offensive); }
    public void OnDefensive(InputAction.CallbackContext action) { HandleStanceChange(action, Stances.defensive); }

    //Restart Game
    public void OnBottomLeft(InputAction.CallbackContext action) { if ((state == States.dead || state == States.won) && action.performed) SceneManager.LoadScene("Menu"); }




    //-----------------------UNITY METHODS------------\\
    void Awake()
    {
        audioController = GetComponent<AudioController>();
        SetState(States.ready);
        health = stats.GetMaxHealth();
        stamina = stats.GetMaxStamina();
        readyTimer = readyTimerMax;
        eyePos = eyes.transform.position - transform.position;

        if (king != null)
            SetFocus(king);        
        else if (enemy != null)
            SetFocus(enemy.gameObject);
    }

    void Update()
    {
        if (state == States.dead)
        {
            DeadBody();
            return;
        }

        MoveFocus();
        RotateLimbs();

        if (state == States.won )
            return;

        if (readyTimer > 0 && state != States.ready)
            SetState(States.ready);
        if (stepping || pushed)
            MoveBody();
        if (shaking)
            Shake();

        RegainStamina();
    }
}
