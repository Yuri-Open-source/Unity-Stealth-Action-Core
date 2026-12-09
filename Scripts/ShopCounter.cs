using UnityEngine;
using UnityEngine.InputSystem;

public class ShopCounter : MonoBehaviour
{
    [Header("--- Associated shopUIPanel ---")]
    public GameObject shopPanel; // Put your whole.. ShopPanel Drag here

    private bool isPlayerInZone = false; //[cite: 16]

    void OnTriggerEnter(Collider other)
    {
        // When a player walks into the counter area[cite: 16]
        if (other.CompareTag("Player")) //[cite: 16]
        {
            isPlayerInZone = true; //[cite: 16]
            Debug.Log("[Hint] Entered shop counter，Press F Keys to view goods。"); //[cite: 16]
        }
    }

    void OnTriggerExit(Collider other)
    {
        // When the player leaves the counter area[cite: 16]
        if (other.CompareTag("Player")) //[cite: 16]
        {
            isPlayerInZone = false; //[cite: 16]
            
            // Don't be silly：If the player doesn't close the store, just walk away，Call UIManager Global Close，Autorecycle mouse by the way[cite: 16]
            if (shopPanel != null && shopPanel.activeSelf) //[cite: 16]
            {
                UIManager.Instance.CloseAllPanels();
            }
        }
    }

    void Update()
    {
        // Press in the region F key[cite: 16]
        bool interactPressed = Input.GetKeyDown(KeyCode.F) || (Gamepad.current != null && Gamepad.current.squareButton.wasPressedThisFrame);
        {
            PlayerController pc = FindObjectOfType<PlayerController>();
        bool canInteract = (pc != null && !pc.isInteracting);
        {
            if (isPlayerInZone && interactPressed && canInteract)
        {
            if (shopPanel != null) 
            {
                UIManager.Instance.TogglePanel(shopPanel);
            }
        }
        }
        }
    }
}