using UnityEngine;
using System.Collections;

public class ExitBtn : ButtonBehaviour
{

    public override void Clicked()
    {
#if UNITY_EDITOR
UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit()
            #endif
    }
}
