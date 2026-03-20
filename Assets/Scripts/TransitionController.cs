using System.Collections;
using UnityEngine;

/// <summary>
/// TransitionController
/// Controls a CanvasGroup's alpha to create fade transitions.
///
/// TransitionON  → alpha goes from 1 to 0 (element disappears / fades out)
/// TransitionOFF → alpha goes from 0 to 1 (element appears  / fades in)
///
/// Attach this to any GameObject that also has (or references) a CanvasGroup.
/// Other scripts call it via TransitionController.instance.TransitionON() etc.
/// </summary>
[RequireComponent(typeof(CanvasGroup))]
public class TransitionController : MonoBehaviour
{
    public static TransitionController instance;

    [Header("Settings")]
    [Tooltip("Duration in seconds for each fade.")]
    public float transitionDuration = 0.5f;

    private CanvasGroup canvasGroup;
    private Coroutine currentCoroutine;

    // ─────────────────────────────────────────────────────────────────────────
    private void Awake()
    {
        instance     = this;
        canvasGroup  = GetComponent<CanvasGroup>();
    }

    // ─────────────────────────────────────────────────────────────────────────
    /// <summary>
    /// TransitionON: fades alpha from 1 → 0 (element disappears).
    /// </summary>
    public void TransitionON()
    {
        if (currentCoroutine != null) StopCoroutine(currentCoroutine);
        currentCoroutine = StartCoroutine(FadeRoutine(canvasGroup.alpha, 0f));
    }

    /// <summary>
    /// TransitionON with a custom duration override (seconds).
    /// </summary>
    public void TransitionON(float duration)
    {
        if (currentCoroutine != null) StopCoroutine(currentCoroutine);
        currentCoroutine = StartCoroutine(FadeRoutine(canvasGroup.alpha, 0f, duration));
    }

    // ─────────────────────────────────────────────────────────────────────────
    /// <summary>
    /// TransitionOFF: fades alpha from 0 → 1 (element appears).
    /// </summary>
    public void TransitionOFF()
    {
        if (currentCoroutine != null) StopCoroutine(currentCoroutine);
        currentCoroutine = StartCoroutine(FadeRoutine(canvasGroup.alpha, 1f));
    }

    /// <summary>
    /// TransitionOFF with a custom duration override (seconds).
    /// </summary>
    public void TransitionOFF(float duration)
    {
        if (currentCoroutine != null) StopCoroutine(currentCoroutine);
        currentCoroutine = StartCoroutine(FadeRoutine(canvasGroup.alpha, 1f, duration));
    }

    // ─────────────────────────────────────────────────────────────────────────
    /// <summary>
    /// Sets alpha immediately without a tween.
    /// </summary>
    public void SetAlpha(float alpha)
    {
        if (currentCoroutine != null) StopCoroutine(currentCoroutine);
        canvasGroup.alpha = Mathf.Clamp01(alpha);
    }

    // ─────────────────────────────────────────────────────────────────────────
    private IEnumerator FadeRoutine(float fromAlpha, float toAlpha, float duration = -1f)
    {
        float dur = (duration > 0f) ? duration : transitionDuration;
        float elapsed = 0f;

        while (elapsed < dur)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / dur);
            // Smooth-step easing
            t = t * t * (3f - 2f * t);
            canvasGroup.alpha = Mathf.Lerp(fromAlpha, toAlpha, t);
            yield return null;
        }

        canvasGroup.alpha = toAlpha;
        currentCoroutine  = null;
    }
}
