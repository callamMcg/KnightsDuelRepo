using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Collections;

public class CameraManager : MonoBehaviour
{
    Camera cam;
    public Transform focus;
    public float normalDelayBetweenFrames = 0.001f;
    private float delayBetweenFrames;
    private Queue<Texture2D> frames = new Queue<Texture2D>();
    public bool isRecording = false;
    private bool isPlaying = false;
    public RawImage display;
    private RawImage img;

    void Start()
    {
        cam = GetComponent<Camera>();
        delayBetweenFrames = normalDelayBetweenFrames;
    }

    public void ManagePlayback(float mod)
    {
        delayBetweenFrames -= mod / 1000;
        delayBetweenFrames = Mathf.Clamp(delayBetweenFrames, 0.00001f, 0.075f);
        if (mod == 0) delayBetweenFrames = normalDelayBetweenFrames;
    }

    public void StartRecording()
    {
        if (isRecording) return;
        frames.Clear();
        isRecording = true;
    }

    public void StopRecording()
    {
        isRecording = false;
    }

    void RecordFrame()
    {
        Vector3 look = focus.transform.position + Vector3.up;
        transform.LookAt(look);
        if (isRecording)
            frames.Enqueue(CaptureFrame());

        while (frames.Count > 50 * 11)
            frames.Dequeue();
    }

    Texture2D CaptureFrame()
    {
        RenderTexture currentRT = RenderTexture.active;
        RenderTexture.active = cam.targetTexture;

        Texture2D frame = new Texture2D(cam.targetTexture.width, cam.targetTexture.height);
        frame.ReadPixels(new Rect(0, 0, cam.targetTexture.width, cam.targetTexture.height), 0, 0);
        frame.Apply();

        RenderTexture.active = currentRT;
        return frame;
    }

    void DisplayFrame(Texture2D frame)
    {
        display.texture = frame;
    }

    public void StartPlayback()
    {
        if (isRecording) StopRecording();

        if (!isPlaying && frames.Count > 0)
            StartCoroutine(Playback());
    }

    IEnumerator Playback()
    {
        isPlaying = true;
        Texture2D curFrame;
        for (int i = 0; i < frames.Count; i++)
        {
            curFrame = frames.Dequeue();
            DisplayFrame(curFrame);
            yield return new WaitForSeconds(delayBetweenFrames);
            frames.Enqueue(curFrame);
        }

        isPlaying = false;
        StartPlayback();
    }

    void FixedUpdate()
    {
        RecordFrame();
    }
}
