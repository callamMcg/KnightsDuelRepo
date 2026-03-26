using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class SwordFightingController : MonoBehaviour
{
    //Limb Game Objects
    [SerializeField] GameObject shoulder;
    [SerializeField] GameObject shoulderSocket;
    [SerializeField] GameObject elbow;
    [SerializeField] GameObject wrist;
    [SerializeField] GameObject swordObj;

    private Sword sword;
    private Rigidbody rb;
    [SerializeField] SwordMode gameMode;

    [SerializeField] GameObject healthUI;
    [SerializeField] GameObject staminaUI;
    [SerializeField] GameObject headUI;
    [SerializeField] GameObject bodyUI;
    [SerializeField] GameObject leftUI;
    [SerializeField] GameObject rightUI;
    [SerializeField] GameObject winUI;
    [SerializeField] GameObject loseUI;

    [SerializeField] GameObject enemy;
    [SerializeField] GameObject king;
    Transform lookTarget;
    [SerializeField] Transform currentLook;
    [SerializeField] GameObject body;

    [SerializeField] float maxStmina;
    [SerializeField] float stepCost;
    [SerializeField] float swingCost;
    [SerializeField] float swingThreshold;
    [SerializeField] float staminaThreshold;
    [SerializeField] float staminaRecovery;
    [SerializeField] float tiredMod;
    private float stamina;

    [SerializeField] float maxHealth;
    float health;

    //Limb Movement Components
    private MovingLimb shoulderMovement;
    private MovingLimb elbowMovement;
    private MovingLimb wristMovement;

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

    public enum Screens
    {
        game, none, win, lose
    }


    Vector2 input;
    [SerializeField] float movementSpeed = 1.5f;
    [SerializeField] float stepDistance = 1.5f;
    Vector2 movement;
    Vector3 targetPosition;
    [SerializeField] float lookSpeed = 1.5f;


    private bool control = true;

    public void StopControl() { control = false; }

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
        rb = body.GetComponent<Rigidbody>();
        targetPosition = transform.position;
        stamina = maxStmina;

        SetStance(Stances.basic);

        health = maxHealth;
        sword = swordObj.GetComponent<Sword>();
        lookTarget = enemy.transform;
        currentLook.position = lookTarget.position;
    }

    /* UPDATE
     * 1 - Rotate the limbs
     * 2 - Set stance based on defensive and offensive being pressed or relased
     */
    void Update()
    {
        currentLook.position = Vector3.Slerp(currentLook.position, lookTarget.position, lookSpeed * Time.deltaTime);
        transform.LookAt(currentLook);

        if (!control) { return; }
        if (health < 0) { gameMode.EndGame(enemy.GetComponent<SwordFightingController>()); }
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

        if (input.magnitude > swingThreshold && !bounce)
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

        //if (checkHealth.WasPressedThisFrame())
        //    SetUI(Screens.health);
        //if(checkHealth.WasReleasedThisFrame())
        //    SetUI(Screens.none);

        //if (checkStamina.WasPressedThisFrame())
        //    SetUI(Screens.stamina);
        //if (checkStamina.WasReleasedThisFrame())
        //    SetUI(Screens.none);

        //if (checkArmour.WasPressedThisFrame())
        //    SetUI(Screens.armour);
        //if (checkArmour.WasReleasedThisFrame())
        //    SetUI(Screens.none);
        staminaUI.GetComponent<Slider>().value = stamina * 100 / maxStmina;
        healthUI.GetComponent<Slider>().value = health * 100 / maxHealth;
        headUI.GetComponent<Slider>().value = headHit.armour * 100 / headHit.maxArmour;
        bodyUI.GetComponent<Slider>().value = bodyHit.armour * 100 / bodyHit.maxArmour;
        leftUI.GetComponent<Slider>().value = (leftUp.armour + leftFor.armour) * 100 / (leftUp.maxArmour + leftFor.maxArmour);
        rightUI.GetComponent<Slider>().value = (rightUp.armour + rightFor.armour) * 100 / (rightUp.maxArmour + rightFor.maxArmour);

    }

    public void SetUI(Screens newScreen)
    {
        healthUI.SetActive(false);
        staminaUI.SetActive(false);
        headUI.SetActive(false);
        bodyUI.SetActive(false);
        leftUI.SetActive(false);
        rightUI.SetActive(false);

        switch (newScreen)
        {
            case Screens.win:
                winUI.SetActive(true);
                lookTarget = king.transform;
                break;
            case Screens.lose:
                loseUI.SetActive(true);
                rb.constraints = RigidbodyConstraints.None;
                break;
            case Screens.game:
                healthUI.SetActive(true);
                staminaUI.SetActive(true);
                headUI.SetActive(true);
                bodyUI.SetActive(true);
                leftUI.SetActive(true);
                rightUI.SetActive(true);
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
                if (shoulder.transform.localPosition.x > 0)
                {
                    shoulder.transform.position += shoulder.transform.localPosition.x * transform.right * -2;
                    shoulderSocket.transform.position += shoulderSocket.transform.localPosition.x * transform.right * -2;
                    shoulderSocket.transform.Rotate(Vector3.right * 180);
                }
                break;
            case Stances.right:
                ChangeStance(rightStance);
                if (shoulder.transform.localPosition.x < 0)
                {
                    shoulder.transform.position += shoulder.transform.localPosition.x * transform.right * -2;
                    shoulderSocket.transform.position += shoulderSocket.transform.localPosition.x * transform.right * -2;
                    shoulderSocket.transform.Rotate(Vector3.right * 180);

                }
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

    public void Bounce(Vector3 recoil)
    {
        input *= recoil;
        bounceTimer = 0.02f;
        bounce = true;
    }

    public float GetDamageMod()
    {
        switch (stance)
        {
            case Stances.basic:
                return 0.5f;
                break;
            case Stances.offensive:
                return 2;
                break;
            default:
                return 0;
                break;
        }
    }

    public void TakeDamage(float damage)
    {
        health -= damage;
        if (health < 0)
            gameMode.EndGame(enemy.GetComponent<SwordFightingController>());

    }
}
