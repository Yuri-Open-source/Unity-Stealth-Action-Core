using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems; 
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class RadialMenuController : MonoBehaviour
{
    public GameObject menuPanel;         
    public RectTransform highlight;      
    public List<GameObject> options;     // Drag 12 Icon objects 
    public PlayerController player;      

    private InteractableNPC targetNPC;   
    private int selectedIndex = -1;

    public void OpenMenu(InteractableNPC npc)
    {
        if (gameObject.activeSelf) return;
        
        targetNPC = npc;
        gameObject.SetActive(true); 

        // 🌟 Core rehabilitation 1：Call Player controller，Organisation
        // It'll make.. Time.timeScale = 0f，The camera and background will be completely dead，I'm never gonna follow the mouse again！
        if (player != null)
        {
            player.SetUIMode(true);
        }
    }

    void Update()
    {
        Vector2 localMousePos;
        int newIndex = -1; 

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            transform as RectTransform, 
            Input.mousePosition, 
            null, 
            out localMousePos))
        {
            if (localMousePos.sqrMagnitude > 1000) 
            {
                float angle = Mathf.Atan2(localMousePos.y, localMousePos.x) * Mathf.Rad2Deg;
                float normalizedAngle = angle;
                if (normalizedAngle < 0) normalizedAngle += 360;

                newIndex = Mathf.FloorToInt(normalizedAngle / 30f);
            }
        }

        // 🌟 Core rehabilitation 2：Fetch the cell to which the current mouse points，Did you unlock it or not?？
        bool isHoveringUnlocked = false;
        if (newIndex != -1 && player != null && newIndex < player.unlockedActionStatus.Count)
        {
            isHoveringUnlocked = player.unlockedActionStatus[newIndex];
        }

        // 🌟 Core rehabilitation 3：Dynamically control the display and hide of high-light rings
        if (newIndex != -1 && isHoveringUnlocked)
        {
            // If it's unlocked：Show High Light，And rotate it automatically
            highlight.gameObject.SetActive(true);
            float snappedAngle = (newIndex * 30f) + 15f; 
            highlight.localRotation = Quaternion.Euler(0, 0, snappedAngle + 105f);
        }
        else
        {
            // ⛔ If it's not unlocked,（Or the mouse is in the center blank）：Hide the light directly，And it's considered“No target selected”
            highlight.gameObject.SetActive(false);
            newIndex = -1;
        }

        // If the chosen target changes，Update UI（Icon Zoom In）
        if (newIndex != selectedIndex)
        {
            selectedIndex = newIndex;
            UpdateUIEffects();
        }

        // Left mouse click logic
        // 🎮 Match handles：Left Mouse or Handheld Block Key
        bool isClicked = Input.GetMouseButtonDown(0) || (Gamepad.current != null && Gamepad.current.squareButton.wasPressedThisFrame);

        if (isClicked)
        {
            if (EventSystem.current.IsPointerOverGameObject())
            {
                Debug.Log("[Close Directly] Mouse click to external background，Reset Status Now。");
                CloseMenu(); 
                return; 
            }

            if (selectedIndex != -1)
            {
                ConfirmSelection();
            }
        }
    }

    void UpdateUIEffects()
    {
        if (options == null || options.Count == 0 || player == null) return;

        for (int i = 0; i < options.Count; i++)
        {
            if (options[i] != null)
            {
                bool isUnlocked = (i < player.unlockedActionStatus.Count) ? player.unlockedActionStatus[i] : false;

                Image iconImage = options[i].GetComponent<Image>();
                if (iconImage != null)
                {
                    // Un unlocked dim，Unlocked to maintain original colour
                    iconImage.color = isUnlocked ? Color.white : new Color(0.2f, 0.2f, 0.2f, 1f); 
                }

                // 🌟 Core Changes：Get rid of that pile 1.2 Doubled judgement code
                // Force all grids to remain in place forever 1:1，Solve the problem of text distortion and ambiguity！
                options[i].transform.localScale = Vector3.one;
            }
        }
    }

    void ConfirmSelection()
    {
        if (targetNPC == null || selectedIndex == -1) return;

        bool isUnlocked = (selectedIndex < player.unlockedActionStatus.Count) ? player.unlockedActionStatus[selectedIndex] : false;
        
        if (!isUnlocked)
        {
            Debug.LogWarning($"<color=red>[Turnboard Lock] Action Index {selectedIndex} Not unlocked yet！Cannot execute！</color>");
            return;
        }

        Debug.Log($"[Turn drive confirmed] Indexing under implementation {selectedIndex} Actions...");

        if (player.RadialMenuActions != null && selectedIndex < player.RadialMenuActions.Count)
        {
            var action = player.RadialMenuActions[selectedIndex];
            player.StartInteraction(targetNPC, action.animationName, action.prefab);
        }
        else
        {
            Debug.LogError("Turnboard index error or wheelActions List Not Filled！");
        }

        CloseMenu();
    }

    public void CloseMenu()
    {
        Debug.Log("[Exit Command] Under implementation...");
        
        selectedIndex = -1; 
        gameObject.SetActive(false);
        targetNPC = null; 

        // 🌟 Release of control：Since it's.. UIManager Control，We close the panel and we use the housekeeper to restore the game time and perspective
        if (UIManager.Instance != null)
        {
            UIManager.Instance.CloseAllPanels();
        }
        else if (player != null)
        {
            player.SetUIMode(false);
        }
    }
}