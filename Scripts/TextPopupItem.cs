using UnityEngine;
using TMPro;
using System.Collections;

public class TextPopupItem : MonoBehaviour
{
    public TextMeshProUGUI textComp;
    public CanvasGroup canvasGroup;

    private void Awake()
    {
        if (textComp == null) textComp = GetComponent<TextMeshProUGUI>();
        if (canvasGroup == null) canvasGroup = GetComponent<CanvasGroup>();
    }

    public void Init(string message, float duration = 2.0f)
    {
        if (textComp != null) textComp.text = message;
        StartCoroutine(FadeAndDestroyRealtime(duration));
    }

    IEnumerator FadeAndDestroyRealtime(float duration)
    {
        // 🌟 Use WaitForSecondsRealtime：Even if the game is suspended（Time.timeScale = 0），Real physical time still goes！
        yield return new WaitForSecondsRealtime(duration * 0.5f);

        // 🌟 Use Time.unscaledDeltaTime：Make sure it's smooth in the still image
        float elapsed = 0f;
        float fadeTime = duration * 0.5f;
        while (elapsed < fadeTime)
        {
            elapsed += Time.unscaledDeltaTime;
            if (canvasGroup != null)
            {
                canvasGroup.alpha = Mathf.Lerp(1f, 0f, elapsed / fadeTime);
            }
            yield return null;
        }

        // 3. Animation's over，Automatic Destruction
        Destroy(gameObject);
    }
}