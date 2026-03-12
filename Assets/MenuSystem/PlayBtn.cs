using UnityEngine;

public class PlayBtn : ButtonBehaviour
{
    [SerializeField] GateMovement gate;
    [SerializeField] MenuController controller;

    public override void Clicked() 
    {
        ChangeState(BtnStates.clicked);
        gate.MoveUp();
        controller.ChangeMenu(MenuController.Menus.events);
    }
}
