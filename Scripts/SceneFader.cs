using UnityEngine;
using System.Collections;

public class SceneFader : MonoBehaviour
{
    public CanvasGroup fadeGroup; 
    public float fadeSpeed = 1.5f;

    private Coroutine activeFadeRoutine; // 🌟 Tracks the fade animation currently running

    void Awake()
    {
        if (fadeGroup == null) fadeGroup = GetComponent<CanvasGroup>();
    }

    public IEnumerator FadeIn(float customSpeed = -1f)
    {
        if (fadeGroup == null) yield break;
        
        // 🌟 Interrupt any fade already in progress (for example, fading in) to prevent conflicting transitions
        if (activeFadeRoutine != null) StopCoroutine(activeFadeRoutine);
        
        // Start the new fade-to-black transition and wait until it completes
        activeFadeRoutine = StartCoroutine(FadeToAlpha(1f, customSpeed));
        while (activeFadeRoutine != null) yield return null;
    }

    public IEnumerator FadeOut(float customSpeed = -1f)
    {
        if (fadeGroup == null) yield break;
        
        // 🌟 Also interrupt any other fade currently in progress
        if (activeFadeRoutine != null) StopCoroutine(activeFadeRoutine);
        
        activeFadeRoutine = StartCoroutine(FadeToAlpha(0f, customSpeed));
        while (activeFadeRoutine != null) yield return null;
    }

    // 🌟 Core engine: MoveTowards provides safe, bounded fade calculations
    private IEnumerator FadeToAlpha(float targetAlpha, float customSpeed)
    {
        fadeGroup.gameObject.SetActive(true);
        fadeGroup.blocksRaycasts = true;

        float speed = (customSpeed > 0f) ? customSpeed : fadeSpeed;

        // Continue fading until Alpha reaches the target value
        while (Mathf.Abs(fadeGroup.alpha - targetAlpha) > 0.01f)
        {
            fadeGroup.alpha = Mathf.MoveTowards(fadeGroup.alpha, targetAlpha, Time.deltaTime * speed);
            yield return null;
        }

        // Snap exactly to the final value
        fadeGroup.alpha = targetAlpha;
        
        // Disable raycast interception only after fully fading out
        if (targetAlpha <= 0f) fadeGroup.blocksRaycasts = false;
        
        activeFadeRoutine = null; // Mark this fade transition as complete
    }
}