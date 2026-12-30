using UnityEngine;
using UnityEngine.InputSystem;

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

    //Change to a stance while its button is held. Every stance button uses this, and the fighter's definition says which stance it is
    public void OnHoldStance(InputAction.CallbackContext action)
    {
        SwordStance stance = fighter.Definition.GetHeldStance(action.action.name);
        if (stance == null) return;

        fighter.ChangeStance(action.canceled ? fighter.Definition.GetBasicStance() : stance);
    }

    //Restart Game
    public void OnBottomLeft(InputAction.CallbackContext action) { if (action.performed) fighter.ReturnToMenu(); }
}
