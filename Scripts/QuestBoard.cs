using UnityEngine;
using UnityEngine.InputSystem;

public class QuestCounter : MonoBehaviour
{
    [Header("--- Related tasksUIPanel ---")]
    public GameObject questPanel; // Put your whole.. ShopPanel Drag here

    private bool isPlayerInZone = false; //[cite: 16]

    void OnTriggerEnter(Collider other)
    {
        // When a player walks into the counter area[cite: 16]
        if (other.CompareTag("Player")) //[cite: 16]
        {
            isPlayerInZone = true; //[cite: 16]
            Debug.Log("[Hint] Entered task counter，Press F Key to browse tasks。"); //[cite: 16]
        }
    }

    void OnTriggerExit(Collider other)
    {
        // When the player leaves the counter area[cite: 16]
        if (other.CompareTag("Player")) //[cite: 16]
        {
            isPlayerInZone = false; //[cite: 16]
            
            // Don't be silly：If the player hadn't left the mission, he would have gone away，Call UIManager Global Close，Autorecycle mouse by the way[cite: 16]
            if (questPanel != null && questPanel.activeSelf) //[cite: 16]
            {
                UIManager.Instance.CloseAllPanels();
            }
        }
    }

    void Update()
    {
        bool interactPressed = Input.GetKeyDown(KeyCode.F) || (Gamepad.current != null && Gamepad.current.squareButton.wasPressedThisFrame);
        
        // 🌟 Core rehabilitation 1：Get Player Status
        PlayerController pc = FindObjectOfType<PlayerController>();
        bool canInteract = (pc != null && !pc.isInteracting);

        // Only the player is not at all UI Time in Interface，The counter is allowed F/Block Key Trigger！
        if (isPlayerInZone && interactPressed && canInteract)
        {
            if (questPanel != null) 
            {
                UIManager.Instance.TogglePanel(questPanel);
            }
        }
    }
}