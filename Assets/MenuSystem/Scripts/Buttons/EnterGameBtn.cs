using UnityEngine;

public class EnterGameBtn : ButtonBehaviour
{
    [SerializeField] string level;
    [SerializeField] MenuController controller;
    [SerializeField] MenuController.Menus menu;

    public override void Clicked()
    {
        ChangeState(BtnStates.clicked);
        controller.SetLevel(level);
        controller.ChangeMenu(menu);
    }
}
