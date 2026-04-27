using UnityEngine.InputSystem;
using UnityEngine;

public class JoustingController : MonoBehaviour
{
    [SerializeField] SwordFighterStats stats;
    [SerializeField] JoustingController enemy;

    //Moving Limbs
    [SerializeField] MovingLimb rShoulder;
    [SerializeField] MovingLimb rElbow;
    [SerializeField] MovingLimb rWrist;
    [SerializeField] MovingLimb lShoulder;
    [SerializeField] MovingLimb lElbow;
    [SerializeField] MovingLimb lWrist;
    [SerializeField] MovingLimb horse;

    [SerializeField] float horseMaxSpeed;
    [SerializeField] float horseMinSpeed;
    [SerializeField] float horseAcc;
    [SerializeField] float horseDec;
    [SerializeField] float horseControl;
    [SerializeField] float horseKick;
    private float horseSpeed;
    private float horseTargetSpeed;
    private float horseRot;
    private float ridingTimer;

    private Vector3 startingPos;

    private Vector2 weaponInput;

    [SerializeField] SwordStance basicStance;

    [SerializeField] MovingLimbObj horseMovement;
    [SerializeField] MovingLimbObj horseStill;

    bool isRiding = false;

    private enum Stances
    {
        basic, offensive, defensive
    }
    private Stances stance;

    private enum States
    {
        ready, riding, hit, fallen, loss, won
    }
    private States state;

    //Rotate limbs using a 2D Vector
    void RotateRight(Vector2 rotation)
    {
        rWrist.Rotate(rotation, rElbow.transform.eulerAngles);
        rElbow.Rotate(rotation, rShoulder.transform.eulerAngles);
        rShoulder.Rotate(rotation, transform.eulerAngles);
    }
    void RotateLeft(Vector2 rotation)
    {
        lWrist.Rotate(rotation, lElbow.transform.eulerAngles);
        lElbow.Rotate(rotation, lShoulder.transform.eulerAngles);
        lShoulder.Rotate(rotation, transform.eulerAngles);
    }

    void RotateHorse()
    {
        ridingTimer += Time.deltaTime * (horseMaxSpeed + horseSpeed / 2);
        Vector2 rotation = Vector2.up * horseRot;
        horseRot = Mathf.Cos(ridingTimer);
        horse.Rotate(rotation, transform.eulerAngles);
    }

    //State Change Function
    private void SetStance(Stances newStance)
    {
        stance = newStance;

        switch (stance)
        {
            case Stances.basic:
                ManageLimbMovements(basicStance);
                break;
            default:
                Debug.Log(newStance);
                break;
        }
    }


    //State Change Function
    private void SetState(States newState)
    {
        state = newState;

        switch (state)
        {
            case States.ready:
                isRiding = false;
                horseSpeed = 0;
                horseTargetSpeed = 0;
                transform.position = startingPos;
                horse.ChangeMovement(horseStill);
                break;
            case States.riding:
                isRiding = true;
                horseTargetSpeed = horseMinSpeed;
                horseSpeed = horseMinSpeed;
                horse.ChangeMovement(horseMovement);
                break;
            default:
                Debug.Log(newState);
                break;
        }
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
    }

    void Ride()
    {
        horseSpeed = Mathf.Lerp(horseSpeed, horseTargetSpeed, horseAcc);
        transform.position = transform.position + transform.forward * Time.deltaTime * horseSpeed;
        horseTargetSpeed -= horseDec * Time.deltaTime;
        horseTargetSpeed = Mathf.Clamp(horseTargetSpeed, horseMinSpeed, horseMaxSpeed);
        if(enemy != null)
        {
            if((transform.rotation * (transform.position - enemy.gameObject.transform.position)).z < -4)
            {
                SetState(States.ready);
            }
        }
    }

    void KickHorse()
    {
        horseTargetSpeed += horseKick;
    }

    //-----------------------INPUT METHODS----------------------\\

    //Change the weapon input
    public void OnMoveWeapon(InputAction.CallbackContext action) { weaponInput = action.ReadValue<Vector2>(); }

    //When first pressed, step
    public void OnMoveBody(InputAction.CallbackContext action) { }

    //Change to the right stance
    public void OnOffensive(InputAction.CallbackContext action) 
    {
        if (state == States.ready)
            SetState(States.riding);
        else
            KickHorse();
    }
    public void OnDefensive(InputAction.CallbackContext action) 
    {
        isRiding = false;
    }

    //Restart Game
    public void OnBottomLeft(InputAction.CallbackContext action) {  }

    void Start()
    {
        startingPos = transform.position;
        SetStance(Stances.basic);
        SetState(States.ready);
    }

    void Update()
    { 
        RotateLeft(weaponInput);
        RotateRight(weaponInput);
        if (isRiding)
            Ride();

        RotateHorse();
    }
}
