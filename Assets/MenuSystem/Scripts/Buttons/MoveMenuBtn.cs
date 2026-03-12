using UnityEngine;

public class MoveMenuBtn : ButtonBehaviour
{
    [SerializeField] MenuController controller;
    [SerializeField] MenuController.Menus menu;

    public override void Clicked()
    {
        ChangeState(BtnStates.clicked);
        controller.ChangeMenu(menu);
    }
}
