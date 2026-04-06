using UnityEngine.InputSystem;
using UnityEngine;

public class JoustingController : MonoBehaviour
{
    [SerializeField] SwordFighterStats stats;

    //Moving Limbs
    [SerializeField] MovingLimb rShoulder;
    [SerializeField] MovingLimb rElbow;
    [SerializeField] MovingLimb rWrist;
    [SerializeField] MovingLimb lShoulder;
    [SerializeField] MovingLimb lElbow;
    [SerializeField] MovingLimb lWrist;

    private Vector2 weaponInput;

    [SerializeField] SwordStance basicStance;

    private enum Stances
    {
        basic, offensive, defensive
    }
    private Stances stance;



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

    //State Change Function
    private void SetStance(Stances newStance)
    {
        stance = newStance;

        switch (stance)
        {
            case Stances.basic:
                ManageLimbMovements(basicStance);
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

    //-----------------------INPUT METHODS----------------------\\

    //Change the weapon input
    public void OnMoveWeapon(InputAction.CallbackContext action) { weaponInput = action.ReadValue<Vector2>(); }

    //When first pressed, step
    public void OnMoveBody(InputAction.CallbackContext action) { }

    //Change to the right stance
    public void OnOffensive(InputAction.CallbackContext action) {  }
    public void OnDefensive(InputAction.CallbackContext action) {  }

    //Restart Game
    public void OnBottomLeft(InputAction.CallbackContext action) {  }

    void Start()
    {
        SetStance(Stances.basic);
    }
    void Update()
    { 
        RotateLeft(weaponInput);
        RotateRight(weaponInput);
    }
}
