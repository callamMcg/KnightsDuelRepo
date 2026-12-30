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
    //11 seconds of footage at 50 physics steps per second
    private const int maxFrames = 50 * 11;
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
        ClearFrames();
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
    }

    //Textures are not garbage collected, so they have to be destroyed by hand
    void ClearFrames()
    {
        foreach (Texture2D frame in frames)
            Destroy(frame);
        frames.Clear();
    }

    void OnDestroy()
    {
        ClearFrames();
    }

    //Once the recording is full, the oldest frame's texture is reused for the newest frame
    Texture2D CaptureFrame()
    {
        RenderTexture currentRT = RenderTexture.active;
        RenderTexture.active = cam.targetTexture;

        Texture2D frame;
        if (frames.Count >= maxFrames)
            frame = frames.Dequeue();
        else
            frame = new Texture2D(cam.targetTexture.width, cam.targetTexture.height, TextureFormat.RGBA32, false);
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
            frames.Enqueue(curFrame);
            DisplayFrame(curFrame);
            yield return new WaitForSeconds(delayBetweenFrames);
        }

        isPlaying = false;
        StartPlayback();
    }

    void FixedUpdate()
    {
        RecordFrame();
    }
}
