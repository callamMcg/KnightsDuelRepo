using UnityEngine;

public class PlayBtn : ButtonBehaviour
{
    //Reference to the castle gate
    [SerializeField] GateMovement gate;
    //Reference to the controller
    [SerializeField] MenuController controller;

    //Move the gate up and change the menu 
    public override void Clicked()
    {
        gate.MoveUp();
        controller.ChangeMenu(MenuController.Menus.events);
    }
}
