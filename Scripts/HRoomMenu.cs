using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using UnityEngine.InputSystem; 

public class HRoomMenu : MonoBehaviour
{
    public static HRoomMenu Instance;

    [Header("--- UI Association ---")]
    public GameObject menuPanel;         
    public Transform buttonContainer;    
    public GameObject actionButtonPrefab;

    [Header("--- Crust UI (Hide on Open) ---")]
    [Tooltip("Other Organiser UI Drag it in，Like gold、Semen、Bottom Left Progress Bar etc")]
    public GameObject[] uisToHide;

    private InteractableNPC currentTargetNPC;
    private PlayerController player;
    
    // Protect Timer，Prevent the same frame from being detected again F Key leads to instantaneous closure
    private float openTimer = 0f; 

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        player = FindObjectOfType<PlayerController>();
        if (menuPanel != null) menuPanel.SetActive(false);
    }

    public void OpenMenu(InteractableNPC npc)
    {
        // 🌟 Core intercept：Only allowed in HRoom Open in
        if (!CheatCodeManager.isInHRoom && UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "HRoom") return;

        currentTargetNPC = npc;
        if (menuPanel != null) menuPanel.SetActive(true);

        // 🌟 1. Automatically hides other permanent residences on the desktop UI
        if (uisToHide != null)
        {
            foreach (var ui in uisToHide)
            {
                if (ui != null) ui.SetActive(false);
            }
        }

        // Lock Player Move，Out of Mouse
        if (player != null) player.SetUIMode(true);
        
        // Give 0.2 Time for protection against error in seconds
        openTimer = 0.2f; 

        GenerateActionButtons();
    }

    // Merge 19 An active and passive position
    private void GenerateActionButtons()
    {
        // 1. Empty Old Buttons
        foreach (Transform child in buttonContainer)
        {
            if (child.gameObject.activeSelf) Destroy(child.gameObject);
        }

        if (player == null || player.hRoomActions == null) return;

        // 🌟 Core：Read-only HRoom Special Action List，Never triggers any wheel or passive battle logic！
        for (int i = 0; i < player.hRoomActions.Count; i++)
        {
            PlayerController.RandomAction action = player.hRoomActions[i];

            // Example button
            GameObject btnObj = Instantiate(actionButtonPrefab, buttonContainer);
            btnObj.SetActive(true);

            // Modify button text
            TextMeshProUGUI btnText = btnObj.GetComponentInChildren<TextMeshProUGUI>();
            if (btnText != null)
            {
                btnText.text = string.IsNullOrEmpty(action.animationName) ? $"Position #{i + 1}" : action.animationName;
            }

            // Bind Click Event
            Button btn = btnObj.GetComponent<Button>();
            if (btn != null)
            {
                btn.onClick.RemoveAllListeners();
                btn.onClick.AddListener(() => OnSelectAction(action));
            }
        }
    }

    private void OnSelectAction(PlayerController.RandomAction action)
    {
        CloseMenu();
        if (player != null && currentTargetNPC != null)
        {
            player.StartInteraction(currentTargetNPC, action.animationName, action.prefab);
        }
    }

    public void CloseMenu()
    {
        if (menuPanel != null) menuPanel.SetActive(false);
        
        // 🌟 2. Menu Close，Restore Show Other Permanent Missions UI
        if (uisToHide != null)
        {
            foreach (var ui in uisToHide)
            {
                if (ui != null) ui.SetActive(true);
            }
        }

        if (player != null) player.SetUIMode(false);
    }

    void Update()
    {
        if (menuPanel != null && menuPanel.activeSelf)
        {
            // Countdown protection，It has to be used unscaledDeltaTime，Because right now.. Time.timeScale = 0
            if (openTimer > 0)
            {
                openTimer -= Time.unscaledDeltaTime; 
                return;
            }

            // 🌟 3. Listen to off button
            // Use a circle button for handles(Circle) or Keyboard B key / ESC Key Back
            bool cancelPressed = Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.B) || 
                                (Gamepad.current != null && Gamepad.current.circleButton.wasPressedThisFrame);
                                
            // Keyboard Again F Key Switches
            bool fToggle = Input.GetKeyDown(KeyCode.F); 

            if (cancelPressed || fToggle)
            {
                CloseMenu();
            }
        }
    }
}