using UnityEngine.InputSystem;
using UnityEngine;

public class TestController : MonoBehaviour
{
    //Limb Game Objects
    [SerializeField] GameObject shoulder;
    [SerializeField] GameObject wrist;
    //Limb Movement Components
    private MovingLimb shoulderMovement;
    private MovingLimb wristMovement;

    //Different Movement Types
    [SerializeField] CombinedMovementObj basicStance;
    [SerializeField] CombinedMovementObj offensiveStance;
    [SerializeField] CombinedMovementObj defensiveStance;

    //Input References
    public InputActionAsset actions;
    private InputAction moveWeapon;
    private InputAction defensive;
    private InputAction offensive;

    //Stance State Machine
    private enum Stances
    {
        basic, offensive, defensive
    }
    private Stances stance;

    /* AWAKE
     * 1 - Set the input references
     * 2 - Set the limb movement components
     */
    void Awake()
    {
        //1
        moveWeapon = actions.FindActionMap("Player").FindAction("MoveWeapon");
        offensive = actions.FindActionMap("Player").FindAction("Offensive");
        defensive = actions.FindActionMap("Player").FindAction("Defensive");
        //2
        shoulderMovement = shoulder.GetComponent<MovingLimb>();
        wristMovement = wrist.GetComponent<MovingLimb>();
    }

    /* UPDATE
     * 1 - Rotate the limbs
     * 2 - Set stance based on defensive and offensive being pressed or relased
     */
    void Update()
    {
        //1
        wristMovement.Rotate(moveWeapon.ReadValue<Vector2>(), transform.eulerAngles);
        shoulderMovement.Rotate(moveWeapon.ReadValue<Vector2>(), transform.eulerAngles);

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
            if ((defensive.WasReleasedThisFrame() && stance == Stances.defensive) || (offensive.WasReleasedThisFrame() && stance == Stances.offensive))
                SetStance(Stances.basic);
        }
        Debug.Log(stance);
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
        switch(stance)
        {
            case Stances.basic:
                shoulderMovement.ChangeMovement(basicStance.GetShoulderMovement());
                wristMovement.ChangeMovement(basicStance.GetWristMovement());
                break;
            case Stances.offensive:
                shoulderMovement.ChangeMovement(offensiveStance.GetShoulderMovement());
                wristMovement.ChangeMovement(offensiveStance.GetWristMovement());
                break;
            case Stances.defensive:
                shoulderMovement.ChangeMovement(defensiveStance.GetShoulderMovement());
                wristMovement.ChangeMovement(defensiveStance.GetWristMovement());
                break;
        //3
            default:
                Debug.LogError("No Stance");
                SetStance(Stances.basic);
                break;
        }
    }
}
