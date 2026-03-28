using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class SwordFightingController : MonoBehaviour
{
    //Limb Game Objects
    [SerializeField] GameObject shoulder;
    //[SerializeField] GameObject shoulderSocket;
    [SerializeField] GameObject elbow;
    [SerializeField] GameObject wrist;
    [SerializeField] GameObject body;
    private Rigidbody rb;

    //Limb Movement Components
    private MovingLimb shoulderMovement;
    private MovingLimb elbowMovement;
    private MovingLimb wristMovement;

    //Sword components
    [SerializeField] GameObject swordObj;
    private Sword sword;
    private float damageMod;
    public float GetDamageMod() { return damageMod; }
    Vector2 weaponInput;

    //Game mode
    [SerializeField] SwordMode gameMode;

    //UI components
    [SerializeField] GameObject healthUI;
    [SerializeField] GameObject staminaUI;
    [SerializeField] GameObject headUI;
    [SerializeField] GameObject bodyUI;
    [SerializeField] GameObject leftBracerUI;
    [SerializeField] GameObject leftShoulderUI;
    [SerializeField] GameObject rightBracerUI;
    [SerializeField] GameObject rightShoulderUI;
    [SerializeField] GameObject winUI;
    [SerializeField] GameObject loseUI;

    //Other character objects
    [SerializeField] GameObject enemy;
    [SerializeField] GameObject king;

    //The focus of the camera
    Transform lookTarget;
    [SerializeField] Transform currentLook;
    [SerializeField] float lookSpeed = 1.5f;

    //Stamina variables
    [SerializeField] float maxStmina;
    [SerializeField] float stepCost;
    [SerializeField] float swingCost;
    [SerializeField] float swingThreshold;
    [SerializeField] float staminaThreshold;
    [SerializeField] float staminaRecovery;
    //[SerializeField] float tiredMod;
    [SerializeField] float maxStaminaTimer;
    private float staminaTimer;
    private float stamina;

    //Health variables
    [SerializeField] float maxHealth;
    float health;

    //Hit components
    [SerializeField] HitLimb headHit;
    [SerializeField] HitLimb bodyHit;
    [SerializeField] HitLimb leftUp;
    [SerializeField] HitLimb leftFor;
    [SerializeField] HitLimb rightUp;
    [SerializeField] HitLimb rightFor;

    //Different Movement Types
    [SerializeField] SwordFightingMovement basicStance;
    [SerializeField] SwordFightingMovement offensiveStance;
    [SerializeField] SwordFightingMovement defensiveStance;
    [SerializeField] SwordFightingMovement topLeftStance;
    [SerializeField] SwordFightingMovement topRightStance;
    [SerializeField] SwordFightingMovement bottomLeftStance;
    [SerializeField] SwordFightingMovement bottomRightStance;
    [SerializeField] SwordFightingMovement tiredStance;

    //Input References
    public InputActionAsset actions;
    private InputAction moveBody;
    private InputAction moveWeapon;
    private InputAction recharge;
    private InputAction unload;
    private InputAction defensive;
    private InputAction offensive;
    private InputAction topRight;
    private InputAction topLeft;
    private InputAction bottomRight;
    private InputAction bottomLeft;

    //Bounce variables
    [SerializeField] float maxBounceTimer = 0.02f;
    private bool bounce = false;
    private float bounceTimer = 0;

    //Stance State Machine
    private enum Stances
    {
        basic, offensive, defensive, topLeft, topRight, bottomLeft, bottomRight, tired
    }
    private Stances stance;

    //UI state machine
    public enum Screens
    {
        game, none, win, lose
    }

    //Movement variables
    [SerializeField] float movementSpeed = 1.5f;
    [SerializeField] float stepDistance = 1.5f;
    Vector2 movement;
    Vector3 targetPosition;

    //Control
    private bool control = true;
    public void StopControl() { control = false; }
    public void StartControl() { control = true; }

    /* AWAKE
     * 1 - Set the input references
     * 2 - Set the limb components
     * 3 - Set initial variables
     * 4 - Set stance to basic
     */
    void Awake()
    {
        //1
        moveBody = actions.FindActionMap("Player").FindAction("MoveBody");
        moveWeapon = actions.FindActionMap("Player").FindAction("MoveWeapon");
        recharge = actions.FindActionMap("Player").FindAction("Recharge");
        unload = actions.FindActionMap("Player").FindAction("Unload");
        defensive = actions.FindActionMap("Player").FindAction("Defensive");
        offensive = actions.FindActionMap("Player").FindAction("Offensive");
        topRight = actions.FindActionMap("Player").FindAction("TopRight");
        topLeft = actions.FindActionMap("Player").FindAction("TopLeft");
        bottomRight = actions.FindActionMap("Player").FindAction("BottomRight");
        bottomLeft = actions.FindActionMap("Player").FindAction("BottomLeft");

        //2
        shoulderMovement = shoulder.GetComponent<MovingLimb>();
        elbowMovement = elbow.GetComponent<MovingLimb>();
        wristMovement = wrist.GetComponent<MovingLimb>();
        rb = body.GetComponent<Rigidbody>();

        //3
        targetPosition = transform.position;
        stamina = maxStmina;
        health = maxHealth;
        sword = swordObj.GetComponent<Sword>();
        lookTarget = enemy.transform;
        currentLook.position = lookTarget.position;
        
        //4
        SetStance(Stances.basic);
    }

    /* UPDATE
     * 1 - Move Body
     * 2 - Update UI
     * 3 - Stop if not in control
     * 4 - Bounce if Bouncing else update weaponInput
     * 5 - Modify Stamina
     * 6 - Rotate Limbs
     * 7 - Update Stance
     * 8 - Start Moving if pressed
     */
    void Update()
    {
        //1
        MoveBody();
        //2
        UpdateUI();

        //6
        RotateLimbs();
        //3
        if (!control) { return; }
        //4
        if (!bounce)
            weaponInput = moveWeapon.ReadValue<Vector2>();
        else
            Bounce();
        //5
        ModifyStamina();
        //7
        UpdateStance();
        //8
        if (moveBody.WasPressedThisFrame())
        {
            movement = moveBody.ReadValue<Vector2>();
            targetPosition = targetPosition + transform.forward * movement.y * stepDistance + transform.right * movement.x * stepDistance;
        }
    }

    /* MODIFY STAMINA
     * 1 - If swinging faster than swing threshold lose stamina
     * 2 - If regain stamina is ready then regain stamina
     * 3 - Limit stamina
     */
    void ModifyStamina()
    {
        if (bounce) return;
        //1
        if (weaponInput.magnitude > swingThreshold && weaponInput.magnitude < 5.1)
        {
            stamina -= weaponInput.magnitude * Time.deltaTime * swingCost;
            staminaTimer = maxStaminaTimer;
        }
        else
            staminaTimer -= Time.deltaTime;
        //2
        if(staminaTimer < 0)
            stamina += Time.deltaTime * staminaRecovery;
        //3
        stamina = Mathf.Clamp(stamina, 0, maxStmina);
    }

    /* ROTATE LIMBS
     * 1 - Modify the force direction of the sword
     * 2 - Rotate the wirst, elbow and shoulder
     */
    void RotateLimbs()
    {
        //1
        if (weaponInput.x < 0) sword.forceDirection = Vector3.right * -1;
        else sword.forceDirection = Vector3.right;
        //2
        wristMovement.Rotate(weaponInput, elbow.transform.eulerAngles);
        elbowMovement.Rotate(weaponInput, shoulder.transform.eulerAngles);
        shoulderMovement.Rotate(weaponInput, transform.eulerAngles);
    }

    // Update each UI slider
    void UpdateUI()
    {
        staminaUI.GetComponent<Slider>().value = stamina * 100 / maxStmina;
        healthUI.GetComponent<Slider>().value = health * 100 / maxHealth;
        headUI.GetComponent<Slider>().value = headHit.armour * 100 / headHit.maxArmour;
        bodyUI.GetComponent<Slider>().value = bodyHit.armour * 100 / bodyHit.maxArmour;
        leftBracerUI.GetComponent<Slider>().value = 100;
        leftShoulderUI.GetComponent<Slider>().value = 100;
        rightBracerUI.GetComponent<Slider>().value = rightFor.armour * 100 / rightFor.maxArmour;
        rightShoulderUI.GetComponent<Slider>().value = rightUp.armour * 100 / rightUp.maxArmour;
    }

    /* UPDATE STANCE
     * 1 - If low on stamina then set stance to tired and return
     * 2 - If in basic stance and a new stance is pressed, change stance
     * 3 - else if a stance was released then set stance to basic
     */
    void UpdateStance()
    {
        //1
        if (stamina < staminaThreshold)
        {
            SetStance(Stances.tired);
            return;
        }
        //2
        if (stance == Stances.basic || stance == Stances.topLeft || stance == Stances.topRight || stance == Stances.bottomLeft || stance == Stances.bottomRight)
        {
            if (defensive.WasPressedThisFrame())
                SetStance(Stances.defensive);
            if (offensive.WasPressedThisFrame())
                SetStance(Stances.offensive);

            if (topLeft.WasPressedThisFrame())
                SetStance(Stances.topLeft);
            if (topRight.WasPressedThisFrame())
                SetStance(Stances.topRight);
            if (bottomLeft.WasPressedThisFrame())
                SetStance(Stances.bottomLeft);
            if (bottomRight.WasPressedThisFrame())
                SetStance(Stances.bottomRight);
        }
        //3
        if (stance != Stances.basic && (defensive.WasReleasedThisFrame() || offensive.WasReleasedThisFrame() || topRight.WasReleasedThisFrame() || topLeft.WasReleasedThisFrame() || bottomLeft.WasReleasedThisFrame() || bottomRight.WasReleasedThisFrame()) || (stance == Stances.tired && stamina > 2 * staminaThreshold))
            SetStance(Stances.basic);
    }

    /* SET UI
     * 1 - Remove all UI
     * 2 - Depending on the new screen enable UI screen(s)
     */
    public void SetUI(Screens newScreen)
    {
        //1
        healthUI.SetActive(false);
        staminaUI.SetActive(false);
        headUI.SetActive(false);
        bodyUI.SetActive(false);
        leftBracerUI.SetActive(false);
        leftShoulderUI.SetActive(false);
        rightBracerUI.SetActive(false);
        rightShoulderUI.SetActive(false);
        winUI.SetActive(false);
        loseUI.SetActive(false);

        //2
        switch (newScreen)
        {
            case Screens.win:
                winUI.SetActive(true);
                break;
            case Screens.lose:
                loseUI.SetActive(true);
                break;
            case Screens.game:
                healthUI.SetActive(true);
                staminaUI.SetActive(true);
                headUI.SetActive(true);
                bodyUI.SetActive(true);
                leftBracerUI.SetActive(true);
                leftShoulderUI.SetActive(true);
                rightBracerUI.SetActive(true);
                rightShoulderUI.SetActive(true);
                break;
            default:
                break;
        }
    }

    /* SET STANCE
     * 1 - Update the stance SM
     * 2 - Change the movement of the limbs to match the stance
     * 3 - If the stance is not one of the cases, log error and set to basic
     */
    void SetStance(Stances newStance)
    {
        //1
        stance = newStance;
        //2
        switch (stance)
        {
            case Stances.basic:
                ChangeStance(basicStance);
                break;
            case Stances.offensive:
                ChangeStance(offensiveStance);
                break;
            case Stances.defensive:
                ChangeStance(defensiveStance);
                break;
            case Stances.topLeft:
                ChangeStance(topLeftStance);
                break;
            case Stances.topRight:
                ChangeStance(topRightStance);
                break;
            case Stances.bottomLeft:
                ChangeStance(bottomLeftStance);
                break;
            case Stances.bottomRight:
                ChangeStance(bottomRightStance);
                break;
            case Stances.tired:
                ChangeStance(tiredStance);
                break;
            //3
            default:
                Debug.LogError("No Stance");
                SetStance(Stances.basic);
                break;
        }
    }
    /* CHANGE STANCE
     * 1 - Change the movement of the limbs
     * 2 - update the damage mod
     */
    void ChangeStance(SwordFightingMovement mov)
    {
        //1
        shoulderMovement.ChangeMovement(mov.GetShoulderMovement());
        elbowMovement.ChangeMovement(mov.GetElbowMovement());
        wristMovement.ChangeMovement(mov.GetWristMovement());
        //2
        damageMod = mov.GetDamageMod();
    }

    /* MOVE BODY
     * 1 - Move camera focus towards the target foucs and look at the it
     * 2 - Move the player towards the target position
     */
    void MoveBody()
    {
        //1
        if((currentLook.position - lookTarget.position).magnitude > 0.1f)
            currentLook.position = Vector3.Slerp(currentLook.position, lookTarget.position, lookSpeed * Time.deltaTime);
        transform.LookAt(currentLook);
        //2
        if ((transform.position - targetPosition).magnitude > 0.1f)
        {
            transform.position = Vector3.Lerp(transform.position, targetPosition, movementSpeed * Time.deltaTime);
            stamina -= stepCost * Time.deltaTime * stepDistance;
            staminaTimer = maxStaminaTimer;
        }
    }

    /* RECOIL
     * 1 - Change the weapon input
     * 2 - Set bounce timer to max and bounce to true
     */
    public void Recoil(Vector3 recoil)
    {
        //1
        weaponInput *= recoil;
        
        //2
        bounceTimer = maxBounceTimer;
        bounce = true;
    }

    /* BOUNCE
     * 1 - Reduce bounce timer
     * 2 - If bounce timer below 0 set bounce to falce
     */
    void Bounce()
    {
        //1
        bounceTimer -= Time.deltaTime;
        //2
        if (bounceTimer < 0)
            bounce = false;
    }

    /* TAKE DAMAGE
     * 1 - Reduce health by damage
     * 2 - If health below 0 End Game with the enemy as the winner
     */
    public void TakeDamage(float damage)
    {
        //1
        health -= damage;
        //2
        if (health < 0)
            gameMode.EndGame(enemy.GetComponent<SwordFightingController>());
    }

    public void End(bool win)
    {
        if (win)
        {
            lookTarget = king.transform;
            //lookTarget = king.transform;
            SetStance(Stances.bottomLeft);
        }
        else
            rb.constraints = RigidbodyConstraints.None;
    }
}
