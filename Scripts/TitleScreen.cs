using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class TitleScreen : MonoBehaviour
{
    [Header("--- Scenario Transition ---")]
    public SceneFader fader; 
    public string mainSceneName = "SampleScene"; 

    [Header("--- Story speech ---")]
    [TextArea(2, 3)]
    public string[] storyLines; 
    public TextMeshProUGUI storyText; 
    public CanvasGroup textCanvasGroup; 
    
    public float lineFadeDuration = 1.2f; 
    public float delayBetweenLines = 0.8f; 
    public float readTimeAfterAll = 3.0f; 

    [Header("--- Skip function ---")]
    public GameObject skipButton; 

    private bool isStarting = false;
    private bool isSkipping = false;
    private AsyncOperation asyncLoad;
    private Coroutine introCoroutine;

    [Header("--- special effects control ---")]
    public ParticleSystem sakuraParticles; 

    void Start()
    {
        Application.targetFrameRate = 60;
    QualitySettings.vSyncCount = 1; // Enable Vertical Sync
    
        Debug.Log("<color=yellow>🚀 [TitleScreen] Initialise Start...</color>");
        Time.timeScale = 1f;

        if (storyText != null) storyText.text = "";
        if (textCanvasGroup != null) textCanvasGroup.alpha = 1f;
        if (skipButton != null) skipButton.SetActive(false);

        if (fader != null) 
        {
            StartCoroutine(fader.FadeOut());
        }
        else
        {
            Debug.LogWarning("⚠️ [TitleScreen] Fader Slot empty！Check Inspector References！");
        }
    }

    public void StartGame()
    {
        Debug.Log("<color=cyan>🔘 [TitleScreen] Roger that StartGame() Click Command！</color>");

        if (isStarting)
        {
            Debug.LogWarning("⚠️ [TitleScreen] isStarting Already true，Denunciation of repetition trigger。");
            return;
        }
        isStarting = true;

        introCoroutine = StartCoroutine(TransitionToMainScene());
    }

    public void SkipIntro()
    {
        Debug.Log("<color=orange>⏭️ [TitleScreen] Implementation SkipIntro() Skipping the show</color>");
        if (isSkipping) return;
        isSkipping = true;

        if (introCoroutine != null) StopCoroutine(introCoroutine);
        if (skipButton != null) skipButton.SetActive(false);

        StartCoroutine(SkipTransition());
    }

    private IEnumerator SkipTransition()
    {
        if (textCanvasGroup != null)
        {
            float elapsed = 0f;
            float currentAlpha = textCanvasGroup.alpha;
            while (elapsed < 0.5f)
            {
                elapsed += Time.unscaledDeltaTime;
                textCanvasGroup.alpha = Mathf.Lerp(currentAlpha, 0f, elapsed / 0.5f);
                yield return null;
            }
            textCanvasGroup.alpha = 0f;
        }

        if (asyncLoad != null)
        {
            while (asyncLoad.progress < 0.9f)
            {
                yield return null;
            }
            asyncLoad.allowSceneActivation = true;
        }
    }

    private IEnumerator TransitionToMainScene()
    {
        Debug.Log("<color=green>▶️ [Conclude Process Launch] TransitionToMainScene Start implementation...</color>");

        if (sakuraParticles != null) sakuraParticles.Stop();

        // 1. Blackscreen faded
        if (fader != null)
        {
            Debug.Log("⏳ Waiting for blackscreen to fade (FadeIn)...");
            yield return StartCoroutine(fader.FadeIn());
            Debug.Log("✔ Blackscreen fade complete！");
        }

        // 2. Step on load scene
        Debug.Log($"⏳ Start a walk-through view：【{mainSceneName}】...");
        asyncLoad = SceneManager.LoadSceneAsync(mainSceneName);
        
        if (asyncLoad == null)
        {
            Debug.LogError($"❌ scene【{mainSceneName}】Loading failed！Please check the filename spelling，Or confirm that the scene has been joined Build Settings List！");
            yield break;
        }

        asyncLoad.allowSceneActivation = false;

        // 3. Waiting for resource preloading
        while (asyncLoad.progress < 0.9f)
        {
            Debug.Log($"⏳ Site Reading Progress：{asyncLoad.progress * 100}%");
            yield return null;
        }
        Debug.Log("✔ The scene is preloaded (0.9)");

        // 4. Show subtitles and skip buttons
        if (skipButton != null) skipButton.SetActive(true);

        string revealedText = "";
        foreach (string line in storyLines)
        {
            float elapsed = 0f;
            while (elapsed < lineFadeDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                byte alpha = (byte)Mathf.Lerp(0, 255, elapsed / lineFadeDuration);
                string alphaHex = alpha.ToString("X2");
                
                if (storyText != null) storyText.text = revealedText + $"<alpha=#{alphaHex}>{line}";
                yield return null;
            }
            revealedText += line + "\n";
            if (storyText != null) storyText.text = revealedText;
            
            yield return new WaitForSecondsRealtime(delayBetweenLines);
        }

        yield return new WaitForSecondsRealtime(readTimeAfterAll);

        if (textCanvasGroup != null)
        {
            float elapsed = 0f;
            while (elapsed < 1.5f)
            {
                elapsed += Time.unscaledDeltaTime;
                textCanvasGroup.alpha = Mathf.Lerp(1f, 0f, elapsed / 1.5f);
                yield return null;
            }
        }
        
        if (skipButton != null) skipButton.SetActive(false);

        Debug.Log("<color=green>🎉 The show's over，Release allowed to switch scenes！</color>");
        asyncLoad.allowSceneActivation = true;
    }
}