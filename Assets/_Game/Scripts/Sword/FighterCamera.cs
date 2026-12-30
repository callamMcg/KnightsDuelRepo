using UnityEngine;

//Shakes the view of a fighter when they are hit
public class FighterCamera
{
    const float shakeTime = 0.15f;
    const float minShakeSize = 0.05f;
    //Added to the size of the shake as the fighter loses health
    const float extraShakeSize = 0.1f;

    private readonly Transform eyes;
    private readonly Vector3 restPosition;
    private bool shaking;
    private float shakeTimer;
    private float shakeSize;

    public FighterCamera(Transform fighterEyes)
    {
        eyes = fighterEyes;
        restPosition = eyes.localPosition;
    }

    public void StartShake(float healthPercent)
    {
        shaking = true;
        shakeTimer = 0;
        shakeSize = minShakeSize + extraShakeSize * (1 - healthPercent / 100);
    }

    public void Shake()
    {
        if (!shaking) return;

        eyes.position += Random.insideUnitSphere * shakeSize;
        shakeTimer += Time.deltaTime;
        if (shakeTimer > shakeTime)
        {
            shaking = false;
            eyes.localPosition = restPosition;
        }
    }
}
