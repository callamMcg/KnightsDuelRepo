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

    //Limits of where the fighters can stand
    [SerializeField] float arenaMinX = -20;
    [SerializeField] float arenaMaxX = 20;
    [SerializeField] float arenaMinZ = -4;
    [SerializeField] float arenaMaxZ = 11;

    public bool arm = false;
    public bool head = false;

    public void EndGame()
    {
        replayView.SetActive(true);
        replayCam.StopRecording();
        replayCam.StartPlayback();
        if(arm)
        {
            int ran = Random.Range(0, armLines.Length);
            KingsMouth.clip = armLines[ran];
        }
        else if(head)
        {
            int ran = Random.Range(0, headLines.Length);
            KingsMouth.clip = headLines[ran];
        }
        else
        {
            int ran = Random.Range(0, normalLines.Length);
            KingsMouth.clip = normalLines[ran];
        }
        KingsMouth.Play();

    }

    public Vector3 ClampToArena(Vector3 position)
    {
        position.x = Mathf.Clamp(position.x, arenaMinX, arenaMaxX);
        position.z = Mathf.Clamp(position.z, arenaMinZ, arenaMaxZ);
        return position;
    }

    public void StartRecording()
    {
        if (!cameraManager.isRecording)
        {
            cameraManager.StartRecording();
        }
    }
}
