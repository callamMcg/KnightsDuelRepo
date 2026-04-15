using UnityEngine;

public class SwordGameMode : MonoBehaviour
{
    [SerializeField] CameraManager replayCam;
    [SerializeField] GameObject replayView;
    [SerializeField] CameraManager cameraManager;
    [SerializeField] AudioSource KingsMouth;

    [SerializeField] AudioClip[] armLines;
    [SerializeField] AudioClip[] headLines;
    [SerializeField] AudioClip[] normalLines;


    public bool arm = false;
    public bool head = false;

    public void EndGame()
    {
        replayView.SetActive(true);
        replayCam.StopRecording();
        replayCam.StartPlayback();
        if(arm)
        {
            int ran = Random.Range(0, armLines.Length - 1);
            KingsMouth.clip = armLines[ran];
        }
        else if(head)
        {
            int ran = Random.Range(0, headLines.Length - 1);
            KingsMouth.clip = headLines[ran];
        }
        else
        {
            int ran = Random.Range(0, normalLines.Length - 1);
            KingsMouth.clip = normalLines[ran];
        }
        KingsMouth.Play();

    }

    public void StartRecording()
    {
        if (!cameraManager.isRecording)
        {
            cameraManager.StartRecording();
        }
    }
}
