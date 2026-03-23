using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class SwordFightingController : MonoBehaviour
{
    //Limb Game Objects
    [SerializeField] GameObject shoulder;
    [SerializeField] GameObject elbow;
    [SerializeField] GameObject wrist;
    [SerializeField] GameObject swordObj;

    private Sword sword;

    [SerializeField] GameObject healthUI;
    [SerializeField] GameObject staminaUI;
    [SerializeField] GameObject armourUI;

    [SerializeField] GameObject enemy;

    [SerializeField] float maxStmina;
    [SerializeField] float stepCost;
    [SerializeField] float swingCost;
    [SerializeField] float swingThreshold;
    [SerializeField] float staminaThreshold;
    [SerializeField] float staminaRecovery;
    [SerializeField] float tiredMod;
    private float stamina;

    //Limb Movement Components
    private MovingLimb shoulderMovement;
    private MovingLimb elbowMovement;
    private MovingLimb wristMovement;

    //Different Movement Types
    [SerializeField] SwordFightingMovement basicStance;
    [SerializeField] SwordFightingMovement offensiveStance;
    [SerializeField] SwordFightingMovement defensiveStance;
    [SerializeField] SwordFightingMovement leftStance;
    [SerializeField] SwordFightingMovement rightStance;

    //Input References
    public InputActionAsset actions;
    private InputAction moveBody;
    private InputAction moveWeapon;
    private InputAction moveToLeft;
    private InputAction moveToRight;
    private InputAction defensive;
    private InputAction offensive;
    private InputAction checkHealth;
    private InputAction checkStamina;
    private InputAction checkArmour;
    private InputAction yeild;
    private InputAction pause;

    private bool bounce = false;
    private float bounceTimer = 0;

    //Stance State Machine
    private enum Stances
    {
        basic, offensive, defensive, left, right
    }
    private Stances stance;

    private enum Screens
    {
        health, stamina, armour, none
    }


    Vector2 input;
    [SerializeField] float movementSpeed = 1.5f;
    [SerializeField] float stepDistance = 1.5f;
    Vector2 movement;
    Vector3 targetPosition;

    /* AWAKE
     * 1 - Set the input references
     * 2 - Set the limb movement components
     */
    void Awake()
    {
        //1
        moveBody = actions.FindActionMap("Player").FindAction("MoveBody");
        moveWeapon = actions.FindActionMap("Player").FindAction("MoveWeapon");
        moveToLeft = actions.FindActionMap("Player").FindAction("MoveToLeft");
        moveToRight = actions.FindActionMap("Player").FindAction("MoveToRight");
        defensive = actions.FindActionMap("Player").FindAction("Defensive");
        offensive = actions.FindActionMap("Player").FindAction("Offensive");
        checkHealth = actions.FindActionMap("Player").FindAction("CheckHealth");
        checkStamina = actions.FindActionMap("Player").FindAction("CheckStamina");
        checkArmour = actions.FindActionMap("Player").FindAction("CheckArmour");
        yeild = actions.FindActionMap("Player").FindAction("Yeild");
        pause = actions.FindActionMap("Player").FindAction("Pause");
        //2
        shoulderMovement = shoulder.GetComponent<MovingLimb>();
        elbowMovement = elbow.GetComponent<MovingLimb>();
        wristMovement = wrist.GetComponent<MovingLimb>();

        targetPosition = transform.position;
        stamina = maxStmina;

        SetStance(Stances.basic);

        sword = swordObj.GetComponent<Sword>();
    }

    /* UPDATE
     * 1 - Rotate the limbs
     * 2 - Set stance based on defensive and offensive being pressed or relased
     */
    void Update()
    {
        //1
        if (!bounce)
            input = moveWeapon.ReadValue<Vector2>();
        else
        {
            bounceTimer -= Time.deltaTime;
            if (bounceTimer < 0)
                bounce = false;
        }

        sword.damageModifier = input.magnitude;
        if (input.x < 0) sword.forceDirection = Vector3.right * -1;
        else sword.forceDirection = Vector3.right;

        //Temporary
        if (stamina < staminaThreshold)
        {
            input /= tiredMod;
        }
        //End

        wristMovement.Rotate(input, elbow.transform.eulerAngles);
        elbowMovement.Rotate(input, shoulder.transform.eulerAngles);
        shoulderMovement.Rotate(input, transform.eulerAngles);

        if (input.magnitude > swingThreshold)
            stamina -= input.magnitude * Time.deltaTime * swingCost;
        else
            stamina += Time.deltaTime * staminaRecovery;

        stamina = Mathf.Clamp(stamina, 0, maxStmina);

        //2
        if (stance == Stances.basic)
        {
            if (defensive.WasPressedThisFrame())
                SetStance(Stances.defensive);
            if (offensive.WasPressedThisFrame())
                SetStance(Stances.offensive);
        }
        else
        {
            if ((defensive.WasReleasedThisFrame() && stance == Stances.defensive) || (offensive.WasReleasedThisFrame() && stance == Stances.offensive) || (moveToLeft.WasReleasedThisFrame() && stance == Stances.left) || (moveToRight.WasReleasedThisFrame() && stance == Stances.right))
                SetStance(Stances.basic);
        }

        if (moveToLeft.WasPressedThisFrame())
            SetStance(Stances.left);

        if (moveToRight.WasPressedThisFrame())
            SetStance(Stances.right);

        if (moveBody.WasPressedThisFrame())
            MoveBody(moveBody.ReadValue<Vector2>());

        if((transform.position - targetPosition).magnitude > 0.1f)
            transform.position = Vector3.Lerp(transform.position, targetPosition, movementSpeed * Time.deltaTime);

        if (checkHealth.WasPressedThisFrame())
            SetUI(Screens.health);
        if(checkHealth.WasReleasedThisFrame())
            SetUI(Screens.none);

        if (checkStamina.WasPressedThisFrame())
            SetUI(Screens.stamina);
        if (checkStamina.WasReleasedThisFrame())
            SetUI(Screens.none);

        if (checkArmour.WasPressedThisFrame())
            SetUI(Screens.armour);
        if (checkArmour.WasReleasedThisFrame())
            SetUI(Screens.none);

        transform.LookAt(enemy.transform);

        staminaUI.GetComponent<Slider>().value = stamina * 100 / maxStmina;
    }

    void SetUI(Screens newScreen)
    {
        healthUI.SetActive(false);
        staminaUI.SetActive(false);
        armourUI.SetActive(false);

        switch (newScreen)
        {
            case Screens.health:
                healthUI.SetActive(true);
                break;
            case Screens.stamina:
                staminaUI.SetActive(true);
                break;
            case Screens.armour:
                armourUI.SetActive(true);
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
            case Stances.left:
                ChangeStance(leftStance);
                if(shoulder.transform.localPosition.x > 0)
                    shoulder.transform.position += shoulder.transform.localPosition.x * transform.right * -2;
                break;
            case Stances.right:
                ChangeStance(rightStance);
                if (shoulder.transform.localPosition.x < 0)
                    shoulder.transform.position += shoulder.transform.localPosition.x * transform.right * -2;
                break;
            //3
            default:
                Debug.LogError("No Stance");
                SetStance(Stances.basic);
                break;
        }
    }



    void ChangeStance(SwordFightingMovement mov)
    {
        shoulderMovement.changeMovement(mov.GetShoulderMovement());
        elbowMovement.changeMovement(mov.GetElbowMovement());
        wristMovement.changeMovement(mov.GetWristMovement());
    }

    void MoveBody(Vector2 movement)
    {
        targetPosition = targetPosition + transform.forward * movement.y * stepDistance + transform.right * movement.x * stepDistance;

        stamina -= stepCost;
    }

    public void Bounce(float magnitude)
    {
        input *= -magnitude;
        bounceTimer = 0.5f;
        bounce = true;
    }
}
