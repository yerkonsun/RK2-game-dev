using System.Collections;
using UnityEngine;

/// <summary>Brief screen feedback for player damage and lethal hits.</summary>
[DefaultExecutionOrder(1000)]
public class ImpactFeedback : MonoBehaviour
{
    public float shakeDuration = 0.16f;
    public float shakeStrength = 0.11f;
    public float hitStopDuration = 0.05f;
    public float hitStopScale = 0.08f;

    float shakeRemaining;
    public Vector3 ShakeOffset { get; private set; }
    float timeScaleBeforeHitStop = 1f;
    bool hitStopActive;
    Coroutine hitStopRoutine;

    public static void TriggerStrongHit()
    {
        if (Time.timeScale <= 0f) return;

        Camera camera = Camera.main;
        if (camera == null) return;

        ImpactFeedback feedback = camera.GetComponent<ImpactFeedback>();
        if (feedback == null) feedback = camera.gameObject.AddComponent<ImpactFeedback>();
        feedback.PlayStrongHit();
    }

    void PlayStrongHit()
    {
        shakeRemaining = shakeDuration;

        if (hitStopActive)
        {
            if (hitStopRoutine != null) StopCoroutine(hitStopRoutine);
        }
        else
        {
            timeScaleBeforeHitStop = Time.timeScale;
            hitStopActive = true;
        }

        Time.timeScale = hitStopScale;
        hitStopRoutine = StartCoroutine(RestoreTimeScale());
    }

    IEnumerator RestoreTimeScale()
    {
        yield return new WaitForSecondsRealtime(hitStopDuration);

        // Leave a pause or any other time-scale change made by another system alone.
        if (Mathf.Approximately(Time.timeScale, hitStopScale))
            Time.timeScale = timeScaleBeforeHitStop;

        hitStopActive = false;
        hitStopRoutine = null;
    }

    void LateUpdate()
    {
        if (shakeRemaining <= 0f)
        {
            ShakeOffset = Vector3.zero;
            return;
        }

        shakeRemaining -= Time.unscaledDeltaTime;
        float fade = Mathf.Clamp01(shakeRemaining / Mathf.Max(0.001f, shakeDuration));
        float noiseTime = Time.unscaledTime * 48f;
        Vector2 offset = new Vector2(
            Mathf.PerlinNoise(noiseTime, 0.37f) - 0.5f,
            Mathf.PerlinNoise(0.91f, noiseTime * 1.13f) - 0.5f) * (2f * shakeStrength * fade);
        ShakeOffset = new Vector3(offset.x, offset.y, 0f);
    }
}
