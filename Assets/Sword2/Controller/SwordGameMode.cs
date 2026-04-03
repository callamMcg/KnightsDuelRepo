using UnityEngine;

public class SwordGameMode : MonoBehaviour
{
    [SerializeField] CameraManager replayCam;
    [SerializeField] GameObject replayView;
    [SerializeField] CameraManager cameraManager;

    public void EndGame()
    {
        replayView.SetActive(true);
        replayCam.StopRecording();
        replayCam.StartPlayback();
    }

    public void StartRecording()
    {
        if (!cameraManager.isRecording)
        {
            Debug.Log("recording");
            cameraManager.StartRecording();
        }
    }
}
