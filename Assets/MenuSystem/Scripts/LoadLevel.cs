using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadLevel : MonoBehaviour
{
    [SerializeField] MenuController controller;

    void OnEnable()
    {
        SceneManager.LoadScene(controller.GetLevel());
    }
}
