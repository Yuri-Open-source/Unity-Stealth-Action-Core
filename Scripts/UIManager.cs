using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.DualShock; // I have to add this PS5 Touchboard
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("--- We need to fight each other UI Panel ---")]
    public GameObject shopPanel;      
    public GameObject backpackPanel;  
    public GameObject savePanel;      
    public GameObject questPanel;     
    
    // 🌟 Add：Put the wheel under global management
    public RadialMenuController radialMenu; 

    [Header("--- Settings/Pause Menu Manager ---")]
    public SettingsUIManager settingsManager; 

    // 🌟 Core Add：All in-situs that need to be hidden while opening the menu UI Drag into this array
    [Header("--- Stays to hide dynamically UI ---")]
    public GameObject[] persistentUIs;

    // 🌟 Record the previous frame status of the settings page，To awaken virtual mouse
    private bool lastSettingsState = false;

    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {
        // 🌟 Core intercept determination：Find out if the player is doing it right now H Actions？
        PlayerController pc = FindObjectOfType<PlayerController>();
        bool canOpenNormalUI = (pc == null || !pc.isDoingH); // If it is H，I'm not allowed to open normal UI

        // =======================================================
        // 🌟 Monitor switches for settings in real time，Sync to Virtual Mouse！
        // =======================================================
        if (settingsManager != null && settingsManager.escMenuRoot != null)
        {
            bool currentSettingsState = settingsManager.escMenuRoot.activeSelf;
            if (currentSettingsState != lastSettingsState)
            {
                UpdatePlayerControlState(); 
                lastSettingsState = currentSettingsState;
            }
        }

        // 🎮 The backpack：Press B or Hand handle triangle (🌟 Add canOpenNormalUI Intercept)
        bool backpackPressed = Input.GetKeyDown(KeyCode.B) || (Gamepad.current != null && Gamepad.current.triangleButton.wasPressedThisFrame);
        if (backpackPressed && canOpenNormalUI) TogglePanel(backpackPanel);

        // 🎮 Archive：Press Tab or PS5Press the touchboard (🌟 Add canOpenNormalUI Intercept)
        bool savePressed = Input.GetKeyDown(KeyCode.Tab)
                || (UnityEngine.InputSystem.Gamepad.current != null && UnityEngine.InputSystem.Gamepad.current.selectButton.wasPressedThisFrame)
                || (UnityEngine.InputSystem.DualShock.DualShockGamepad.current != null && UnityEngine.InputSystem.DualShock.DualShockGamepad.current.touchpadButton.wasPressedThisFrame);
        if (savePressed && canOpenNormalUI) TogglePanel(savePanel);

        // 🎮 Keyboard ESC：Universal returns / Breakout Settings on Blank (ESCNotHStatus limit，Anytime)
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            HandleEscapePress(true); 
        }

        // 🎮 The handle Circle Key：Pure return/Close Panel
        if (Gamepad.current != null && Gamepad.current.circleButton.wasPressedThisFrame)
        {
            HandleEscapePress(false); 
        }

        // 🎮 The handle Menu Key(Start)：Purely out/Close Settings Page
        if (Gamepad.current != null && Gamepad.current.startButton.wasPressedThisFrame)
        {
            if (settingsManager != null) settingsManager.ToggleEscMenu();
        }
    }

    // 🌟 Core rehabilitation 2：Separation ESC and Circle Key The Logic
    private void HandleEscapePress(bool canOpenSettings)
    {
        // 【First priority】：If there's an ordinary game panel,，Turn them off！
        if (IsAnyPanelOpen())
        {
            CloseAllPanels();
            return; 
        }

        // 【Second priority】：If Settings/The pause menu is on，Responsible for returning or closing it
        if (settingsManager != null && settingsManager.escMenuRoot != null && settingsManager.escMenuRoot.activeSelf)
        {
            if (settingsManager.settingsDetailPanel != null && settingsManager.settingsDetailPanel.activeSelf)
            {
                settingsManager.BackToMainPause();
            }
            else
            {
                settingsManager.ToggleEscMenu();
            }
            return;
        }

        // 【Third priority】：There's nothing on the screen UI。
        // If it's a keyboard ESC (canOpenSettings=true)，Out of Settings；If it's a circle key (false)，It's not working！
        if (canOpenSettings && settingsManager != null)
        {
            settingsManager.ToggleEscMenu();
        }
    }

    private void HandleEscapePress()
    {
        // 【First priority】：If there's an ordinary game panel（Include the wheel！）Open it，Press ESC Just turn them off！
        if (IsAnyPanelOpen())
        {
            CloseAllPanels();
            return; // Interception successful，Never page out settings menu
        }

        // 【Second priority】：If Settings/The pause menu is on
        if (settingsManager != null && settingsManager.escMenuRoot != null && settingsManager.escMenuRoot.activeSelf)
        {
            if (settingsManager.settingsDetailPanel != null && settingsManager.settingsDetailPanel.activeSelf)
            {
                settingsManager.BackToMainPause();
            }
            else
            {
                settingsManager.ToggleEscMenu();
            }
            return;
        }

        // 【Third priority】：If there's nothing on the screen UI，Press ESC Out of Settings/Pause Menu
        if (settingsManager != null)
        {
            settingsManager.ToggleEscMenu();
        }
    }

    public void TogglePanel(GameObject panelToToggle)
    {
        if (panelToToggle == null) return;

        bool isOpening = !panelToToggle.activeSelf;

        CloseAllPanels();

        if (isOpening)
        {
            panelToToggle.SetActive(true);
        }

        UpdatePlayerControlState();
    }

    public void ShowPanel(GameObject panelToOpen) 
    {
        CloseAllPanels();
        if (panelToOpen != null) panelToOpen.SetActive(true);
        UpdatePlayerControlState();
    }

    public void CloseAllPanels()
    {
        if (shopPanel != null) shopPanel.SetActive(false);
        if (backpackPanel != null) backpackPanel.SetActive(false);
        if (savePanel != null) savePanel.SetActive(false);
        if (questPanel != null) questPanel.SetActive(false);

        // 🌟 Add：Global ESC When Trigger，Elegably call the wheel's own closure logic，Restore Time and Mouse！
        if (radialMenu != null && radialMenu.gameObject.activeSelf)
        {
            radialMenu.CloseMenu();
        }

        if (settingsManager != null && settingsManager.escMenuRoot != null && settingsManager.escMenuRoot.activeSelf)
        {
            settingsManager.ToggleEscMenu();
        }

        UpdatePlayerControlState();
    }

    private bool IsAnyPanelOpen()
    {
        // 🌟 Add：Add a wheel in the verdict。Just keep the wheel on，Just go back true，We'll intercept them ESC！
        return (shopPanel != null && shopPanel.activeSelf) ||
               (backpackPanel != null && backpackPanel.activeSelf) ||
               (savePanel != null && savePanel.activeSelf) ||
               (questPanel != null && questPanel.activeSelf) ||
               (radialMenu != null && radialMenu.gameObject.activeSelf); 
    }

    private void UpdatePlayerControlState()
    {
        PlayerController pc = FindObjectOfType<PlayerController>();
        
        bool isSettingsOpen = (settingsManager != null && settingsManager.escMenuRoot != null && settingsManager.escMenuRoot.activeSelf);
        bool isAnyUIOpen = IsAnyPanelOpen() || isSettingsOpen;

        if (pc != null)
        {
            pc.SetUIMode(isAnyUIOpen); 
        }

        if (settingsManager != null && settingsManager.pauseBlurVolume != null)
        {
            settingsManager.pauseBlurVolume.weight = isAnyUIOpen ? 1f : 0f;
        }

        bool isFullScreenMenuOpen = (shopPanel != null && shopPanel.activeSelf) ||
                                    (backpackPanel != null && backpackPanel.activeSelf) ||
                                    (savePanel != null && savePanel.activeSelf) ||
                                    (questPanel != null && questPanel.activeSelf) ||
                                    isSettingsOpen;

        // =======================================================
        // 1. Process static drag-in permanent UI 
        // =======================================================
        if (persistentUIs != null)
        {
            foreach (GameObject ui in persistentUIs)
            {
                if (ui != null)
                {
                    CanvasGroup cg = ui.GetComponent<CanvasGroup>();
                    if (cg == null) cg = ui.AddComponent<CanvasGroup>();

                    if (isFullScreenMenuOpen)
                    {
                        cg.alpha = 0f;               
                        cg.interactable = false;     
                        cg.blocksRaycasts = false;   
                    }
                    else
                    {
                        cg.alpha = 1f;               
                        cg.interactable = true;
                        cg.blocksRaycasts = true;
                    }
                }
            }
        }

        // =======================================================
        // 🌟 2. Core Patch：The capture scene is active H Prefabricated UI (Solve ESC Cover the problem)
        // =======================================================
        SimpleBattle[] activeBattles = FindObjectsOfType<SimpleBattle>();
        foreach (var battle in activeBattles)
        {
            // Maybe it's a punishment model winSlider，So it's a double-insurance grab
            Slider targetSlider = battle.winSlider != null ? battle.winSlider : battle.riskSlider;
            
            if (targetSlider != null)
            {
                // Squirrel，Found up on this progress bar Canvas Painter
                Canvas hCanvas = targetSlider.GetComponentInParent<Canvas>();
                if (hCanvas != null)
                {
                    CanvasGroup hCg = hCanvas.GetComponent<CanvasGroup>();
                    if (hCg == null) hCg = hCanvas.gameObject.AddComponent<CanvasGroup>();

                    if (isFullScreenMenuOpen)
                    {
                        hCg.alpha = 0f;
                        hCg.interactable = false;
                        hCg.blocksRaycasts = false;
                    }
                    else
                    {
                        hCg.alpha = 1f;
                        hCg.interactable = true;
                        hCg.blocksRaycasts = true;
                    }
                }
            }
        }
    }
}