using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class JoustingController : MonoBehaviour
{
    //Limb Game Objects
    [SerializeField] GameObject shoulder;
    [SerializeField] GameObject elbow;
    [SerializeField] GameObject wrist;

    [SerializeField] GameObject horse;
    [SerializeField] GameObject rider;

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
    private bool start = false;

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
        Camera.main.transform.LookAt(enemy.transform);

        targetEulerRot = rider.transform.rotation.eulerAngles;
        horseEulerRot = horse.transform.rotation.eulerAngles;
    }

    /* UPDATE
     * 1 - Rotate the limbs
     * 2 - Set stance based on defensive and offensive being pressed or relased
     */
    void Update()
    {
        //1
        Vector2 input = moveWeapon.ReadValue<Vector2>();

        if (stamina < staminaThreshold)
        {
            input /= tiredMod;
        }

        wristMovement.Rotate(input, elbow.transform.eulerAngles);
        elbowMovement.Rotate(input, shoulder.transform.eulerAngles);
        shoulderMovement.Rotate(input, transform.eulerAngles);

        if (input.magnitude > swingThreshold)
            stamina -= input.magnitude * Time.deltaTime * swingCost;
        else
            stamina += Time.deltaTime * staminaRecovery;

        stamina = Mathf.Clamp(stamina, 0, maxStmina);

        if (moveBody.WasPressedThisFrame() && !start)
        {
            targetXRotation = horse.transform.rotation.eulerAngles.x;
            start = true;
        }
        Vector2 lean = moveBody.ReadValue<Vector2>();
        if (start)
            MoveBody(lean);

        if (checkHealth.WasPressedThisFrame())
            SetUI(Screens.health);
        if (checkHealth.WasReleasedThisFrame())
            SetUI(Screens.none);

        if (checkStamina.WasPressedThisFrame())
            SetUI(Screens.stamina);
        if (checkStamina.WasReleasedThisFrame())
            SetUI(Screens.none);

        if (checkArmour.WasPressedThisFrame())
            SetUI(Screens.armour);
        if (checkArmour.WasReleasedThisFrame())
            SetUI(Screens.none);


        transform.position = Vector3.Slerp(transform.position, targetPosition, 0.5f);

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
                if (shoulder.transform.localPosition.x > 0)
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

    float targetXRotation;
    [SerializeField] float horseStepHeight;
    [SerializeField] float horseStepSpeed;
    Vector3 targetEulerRot;
    Vector3 horseEulerRot;
    float horseTimer = 0;


    void MoveBody(Vector2 input)
    {
        targetPosition = transform.position + transform.forward * movementSpeed * Time.deltaTime;

        Vector2 movement = new Vector2(input.x * 2, input.y * 2);
        targetEulerRot.x += movement.x;
        targetEulerRot.z += movement.y;

        targetEulerRot.x = Mathf.Clamp(targetEulerRot.x, -10, 10);
        targetEulerRot.z = Mathf.Clamp(targetEulerRot.z, -10, 10);

        Quaternion curRot = rider.transform.rotation;
        Quaternion targetRot = Quaternion.Euler(targetEulerRot);

        rider.transform.rotation = Quaternion.Slerp(curRot, targetRot, 0.025f);

        horseEulerRot.x += Mathf.Sin(horseTimer * horseStepSpeed) *horseStepHeight;
        //Debug.Log(horseEulerRot.x);
        //horseEulerRot.x = Mathf.Clamp(horseEulerRot.x, -10, -10);
        horseTimer += Time.deltaTime;

        Quaternion horseRot = horse.transform.rotation;
        Quaternion targetHorseRot = Quaternion.Euler(horseEulerRot);

        horse.transform.rotation = Quaternion.Slerp(horseRot, targetHorseRot, 0.05f);

        //public void Rotate(Vector2 input, Vector3 forwardEuler)
        //{
        //    //1
        //    Vector2 movement = new Vector2(input.x * movementObj.GetAngularV().x, input.y * movementObj.GetAngularV().y);
        //    //2
        //    targetEulerRot.x += movement.y;
        //    targetEulerRot.y += movement.x;
        //    if (movement.x != 0 && movement.y != 0)
        //        targetEulerRot.z = -Mathf.Atan(movement.y / movement.x) * Mathf.Rad2Deg;
        //    //3
        //    targetEulerRot.x = Mathf.Clamp(targetEulerRot.x, movementObj.GetMin().x, movementObj.GetMax().x);
        //    targetEulerRot.y = Mathf.Clamp(targetEulerRot.y, forwardEuler.y + movementObj.GetMin().y, forwardEuler.y + movementObj.GetMax().y);
        //    targetEulerRot.z = Mathf.Clamp(targetEulerRot.z, movementObj.GetMin().z, movementObj.GetMax().z);
        //    //4
        //    Quaternion targetRot = Quaternion.Euler(targetEulerRot);
        //    Quaternion curRot = transform.rotation;
        //    //5
        //    transform.rotation = Quaternion.Slerp(curRot, targetRot, movementObj.GetSmoothness());
        //}

    }
}
