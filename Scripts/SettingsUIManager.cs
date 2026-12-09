using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using UnityEngine.Rendering.PostProcessing; // 🌟 Change to this built-in post-processing naming space！

public class SettingsUIManager : MonoBehaviour
{
    [Header("--- Menu Level Panel ---")]
    public GameObject escMenuRoot;         // The total nodes out（Include background and all submenus）
    public GameObject mainPausePanel;      // Level I Menu（Settings、Exit）
    public GameObject settingsDetailPanel; // Secondary Menu（Specific slider, etc）
    public GameObject controlsPanel;       // Operations Note Level 2 Menu

    [Header("--- Others that need to be closed UI ---")]
    public GameObject[] otherPanelsToClose;

    [Header("--- General Settings Component ---")]
    public TMP_Dropdown resolutionDropdown;
    public TMP_Dropdown screenModeDropdown;
    public Slider volumeSlider;            
    public Slider brightnessSlider;        
    public Image brightnessOverlay;

    [Header("--- 🌳 Environment Settings ---")]
    public UnityEngine.UI.Toggle treeWindToggle; // Drag into your leaf shake-check box UI

    [Header("--- Menu Navigation Button ---")]
    public Button openSettingsBtn;         // Level I Menu：Click to enter settings details
    public Button backToMainBtn;           // Secondary Menu：Click to return the first menu
    public Button exitGameBtn;             // Level I Menu：Click Exit Game
    public Button openControlsBtn;         // 🌟 Add：Enter the action note button
    public Button backFromControlsBtn;     // 🌟 Add：Button Returned From Operation Description

    [Header("--- Reprocessing Fuzzy Volume ---")]
    public PostProcessVolume pauseBlurVolume;

    private List<GameObject> panelsToRestore = new List<GameObject>();

    private Resolution[] resolutions;
    private bool isPaused = false;

    void Start()
    {
        InitResolutions();
        InitScreenModes();
        InitDefaultSettings();

        // Tie button event
        if (openSettingsBtn != null) openSettingsBtn.onClick.AddListener(OpenSettingsDetail);
        if (backToMainBtn != null) backToMainBtn.onClick.AddListener(BackToMainPause);
        if (exitGameBtn != null) exitGameBtn.onClick.AddListener(ExitGame);
        if (openControlsBtn != null) openControlsBtn.onClick.AddListener(OpenControlsDetail);
        if (backFromControlsBtn != null) backFromControlsBtn.onClick.AddListener(BackFromControlsToMain);

        if (exitGameBtn != null) exitGameBtn.onClick.AddListener(ExitGame);

        // Initialize：Default Full Hide
        if (escMenuRoot != null) escMenuRoot.SetActive(false);

        // 🌟 Initialise foliage switch
        if (treeWindToggle != null)
        {
            // Suppose the default is open，So can you PlayerPrefs Save the player's preferences
            treeWindToggle.isOn = true; 
            treeWindToggle.onValueChanged.AddListener(ToggleTreeWind);
        }
    }

    void Update()
    {
    }

    // 🌟 Core：ESC General Control Logic
    // 🌟 Core：ESC General Control Logic
    public void ToggleEscMenu()
    {
        isPaused = !isPaused;

        if (isPaused)
        {
            // 【Pause Game】：Record and“Invisibility”Displaying UI
            panelsToRestore.Clear(); // Let's clear the last round of memories
            
            if (otherPanelsToClose != null)
            {
                foreach (GameObject panel in otherPanelsToClose)
                {
                    // If this panel is currently open,
                    if (panel != null && panel.activeSelf) 
                    {
                        panelsToRestore.Add(panel); // It's in the book
                        
                        // 🌟 Core rehabilitation：Use CanvasGroup Invisibility，Never SetActive(false) Kill Concord！
                        CanvasGroup cg = panel.GetComponent<CanvasGroup>();
                        if (cg == null) cg = panel.AddComponent<CanvasGroup>();
                        cg.alpha = 0f;
                        cg.interactable = false;
                        cg.blocksRaycasts = false;
                    }
                }
            }
        }
        else
        {
            // 【Resume Game】：Recover the little book UI Display
            foreach (GameObject panel in panelsToRestore)
            {
                if (panel != null)
                {
                    // 🌟 Core rehabilitation：Restore CanvasGroup Display
                    CanvasGroup cg = panel.GetComponent<CanvasGroup>();
                    if (cg != null)
                    {
                        cg.alpha = 1f;
                        cg.interactable = true;
                        cg.blocksRaycasts = true;
                    }
                }
            }
            panelsToRestore.Clear(); // Recovery complete，Empty the book
        }

        // 🌟 Deepness Control
        if (pauseBlurVolume != null)
        {
            pauseBlurVolume.weight = isPaused ? 1f : 0f;
        }

        if (escMenuRoot != null)
        {
            escMenuRoot.SetActive(isPaused);
        }

        if (isPaused)
        {
            if (mainPausePanel != null) mainPausePanel.SetActive(true);
            if (settingsDetailPanel != null) settingsDetailPanel.SetActive(false);
            if (controlsPanel != null) controlsPanel.SetActive(false);
        }

        // Freeze/Restore Time and Mouse State
        Time.timeScale = isPaused ? 0f : 1f;
        Cursor.lockState = isPaused ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = isPaused;
    }

    public void ToggleTreeWind(bool isOn)
    {
        // 1. Get everything on the map with it BroccoTreeController_1_2_5 Script trees
        Broccoli.Controller.BroccoTreeController_1_2_5[] allTrees = FindObjectsOfType<Broccoli.Controller.BroccoTreeController_1_2_5>();

        int count = 0;
        foreach (var tree in allTrees)
        {
            if (tree != null)
            {
                // 2. If it opens,，I'll be back Better；If off，As None
                tree.windQuality = isOn 
                    ? Broccoli.Controller.BroccoTreeController_1_2_5.WindQuality.Better 
                    : Broccoli.Controller.BroccoTreeController_1_2_5.WindQuality.None;

                // 3. Force to notify the tree to update the wind calculation！
                tree.UpdateWind(); 
                count++;
            }
        }

        Debug.Log($"<color=green>[Paint Mass Settings] Global {count} The swing of a tree toggle to: {(isOn ? "Better" : "None")}</color>");
    }

    // 🌟 Navigation：Enter settings details from the first menu
    public void OpenSettingsDetail()
    {
        if (mainPausePanel != null) mainPausePanel.SetActive(false);
        if (settingsDetailPanel != null) settingsDetailPanel.SetActive(true);
    }

    // 🌟 Navigation：Back to Level 1 menu from setting details
    public void BackToMainPause()
    {
        if (settingsDetailPanel != null) settingsDetailPanel.SetActive(false);
        if (mainPausePanel != null) mainPausePanel.SetActive(true);
    }

    // 🌟 Navigation：Enter the instructions from the first menu
    public void OpenControlsDetail()
    {
        if (mainPausePanel != null) mainPausePanel.SetActive(false);
        if (controlsPanel != null) controlsPanel.SetActive(true);
    }

    // 🌟 Navigation：Return one menu from the instructions
    public void BackFromControlsToMain()
    {
        if (controlsPanel != null) controlsPanel.SetActive(false);
        if (mainPausePanel != null) mainPausePanel.SetActive(true);
    }

    #region 1. Resolution and Screen Mode (It's all automatic)
    void InitResolutions()
    {
        if (resolutionDropdown == null) return;

        // 1. Get all primary resolutions currently supported by the player monitor
        resolutions = Screen.resolutions;
        resolutionDropdown.ClearOptions();

        List<string> options = new List<string>();
        int currentResolutionIndex = 0;

        // 2. Walk through resolution supported by hardware，Dynamic Filling Down Frame
        for (int i = 0; i < resolutions.Length; i++)
        {
            string option = resolutions[i].width + " x " + resolutions[i].height;
            options.Add(option);

            // 3. Automatic recognition：If it's consistent with the current screen resolution，Record it
            if (resolutions[i].width == Screen.currentResolution.width &&
                resolutions[i].height == Screen.currentResolution.height)
            {
                currentResolutionIndex = i;
            }
        }

        resolutionDropdown.AddOptions(options);

        // 4. Default selection of the current most appropriate primary resolution
        resolutionDropdown.value = currentResolutionIndex;
        resolutionDropdown.RefreshShownValue();

        resolutionDropdown.onValueChanged.AddListener(SetResolution);
    }

    public void SetResolution(int index)
    {
        if (resolutions == null || index < 0 || index >= resolutions.Length) return;
        
        Resolution res = resolutions[index];
        // Apply New Resolution，Keep the current screen mode
        Screen.SetResolution(res.width, res.height, Screen.fullScreenMode);
        
        Debug.Log($"<color=green>[System] Resolution Switched to：{res.width} x {res.height}</color>");
    }

    void InitScreenModes()
    {
        if (screenModeDropdown == null) return;

        // 🌟 Force the default start state to be“No Border Full Screen (Borderless)”
        // This line ensures that as soon as the game opens, it's a borderless full screen
        Screen.fullScreenMode = FullScreenMode.FullScreenWindow;

        screenModeDropdown.ClearOptions();
        screenModeDropdown.AddOptions(new List<string> { "Exclusive", "Windowed", "Borderless" });

        // Drawd UI Synchronisation status as "Borderless" (Index to 2)
        screenModeDropdown.value = 2;
        screenModeDropdown.RefreshShownValue();

        screenModeDropdown.onValueChanged.AddListener(SetScreenMode);
    }

    public void SetScreenMode(int index)
    {
        switch (index)
        {
            case 0: Screen.fullScreenMode = FullScreenMode.ExclusiveFullScreen; break; // Single Full Screen
            case 1: Screen.fullScreenMode = FullScreenMode.Windowed; break;            // Windowization
            case 2: Screen.fullScreenMode = FullScreenMode.FullScreenWindow; break;    // No Border Full Screen
        }
    }
    #endregion

    #region 2. Volume & Brightness (No change)
    void InitDefaultSettings()
    {
        if (volumeSlider != null)
        {
            volumeSlider.value = AudioListener.volume;
            volumeSlider.onValueChanged.AddListener(SetVolume);
        }

        if (brightnessSlider != null)
        {
            brightnessSlider.value = 1f; 
            brightnessSlider.onValueChanged.AddListener(SetBrightness);
        }
    }

    public void SetVolume(float value)
    {
        AudioListener.volume = value; 
    }

    public void SetBrightness(float value)
    {
        if (brightnessOverlay != null)
        {
            Color c = brightnessOverlay.color;
            c.a = (1f - value) * 0.75f;
            brightnessOverlay.color = c;
        }
    }
    #endregion

    #region 4. Exit Game
    public void ExitGame()
    {
        Debug.Log("<color=red>[System] Exit Game</color>");
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
    #endregion
}