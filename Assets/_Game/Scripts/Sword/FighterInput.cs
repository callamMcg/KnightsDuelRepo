using UnityEngine;
using UnityEngine.InputSystem;
using Stances = StanceController.Stances;

//Turns the inputs of a player into commands for their fighter. An AI could give a fighter the same commands
public class FighterInput : MonoBehaviour
{
    SwordController fighter;

    void Awake()
    {
        fighter = GetComponent<SwordController>();
    }

    //Change the weapon input
    public void OnMoveWeapon(InputAction.CallbackContext action) { fighter.MoveWeapon(action.ReadValue<Vector2>()); }

    //When first pressed, step
    public void OnMoveBody(InputAction.CallbackContext action) { if (action.started) fighter.Step(action.ReadValue<Vector2>()); }

    //Change to the stance while the button is held
    public void OnOffensive(InputAction.CallbackContext action) { fighter.ChangeStance(action.canceled ? Stances.basic : Stances.offensive); }
    public void OnDefensive(InputAction.CallbackContext action) { fighter.ChangeStance(action.canceled ? Stances.basic : Stances.defensive); }

    //Restart Game
    public void OnBottomLeft(InputAction.CallbackContext action) { if (action.performed) fighter.ReturnToMenu(); }
}
