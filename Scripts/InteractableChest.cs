using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;

public class InteractableChest : MonoBehaviour
{
    [Header("--- 📦 Box Model Settings ---")]
    public Transform topLod;         // Box Cover Model
    public float openAngleX = -90f;  // Open angle
    public float openSpeed = 3f;     // Open/Turnback Speed

    [Header("--- 💰 Awards ---")]
    public int rewardGold = 2000;    // Number of gold coins obtained in open boxes

    [Header("--- ⏳ Refresh Mechanism ---")]
    public float respawnTimeMinutes = 30f; // Reset Box（min）

    [Header("--- ⚙️ Interactive Settings ---")]
    public float interactDistance = 2.5f; // Allowed Distance
    
    private bool isOpen = false;
    private Transform playerTrans;
    
    // 🌟 To remember the rotation angle when the box was not opened at the beginning
    private Quaternion originalClosedRotation; 

    void Start()
    {
        // The game begins with an automatic search for the main character in the scene
        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null)
        {
            playerTrans = player.transform;
        }

        // 🌟 Record the initial shutdown status of the box
        if (topLod != null)
        {
            originalClosedRotation = topLod.localRotation;
        }
    }

    void Update()
    {
        // If the case has been opened,，Or no player found，Don't do anything
        if (isOpen || playerTrans == null) return;

        // Calculating the distance between the player and the box
        float distance = Vector3.Distance(transform.position, playerTrans.position);

        // If the player enters interactive distance
        if (distance <= interactDistance)
        {
            // 🎮 Match handles：Block Key (Square)
            bool interactPressed = Input.GetKeyDown(KeyCode.F) || (Gamepad.current != null && Gamepad.current.squareButton.wasPressedThisFrame);

            if (interactPressed)
            {
                OpenChest();
            }
        }
    }

    private void OpenChest()
    {
        isOpen = true; // Lock Status，To prevent repeated and unlimited brushing of money while waiting to be refreshed

        // Plus！
        PlayerController.totalGold += rewardGold; 
        Debug.Log($"<color=yellow>💰 Successfully opened the treasure chest！Access {rewardGold} Gold！</color>");

        if (topLod != null)
        {
            // Start full stream：Open -> Wait -> Guangai Recovery
            StartCoroutine(ChestLifecycleRoutine());
        }
        else
        {
            Debug.LogWarning("⚠️ Caps (Top_Lod) Unbound！");
        }
    }

    // 🌟 Core Upgrade：There's an auto-closing and reset logic
    private IEnumerator ChestLifecycleRoutine()
    {
        // ===================================
        // Phase I：Smoothly open the box
        // ===================================
        Quaternion startRot = topLod.localRotation;
        Quaternion targetOpenRot = originalClosedRotation * Quaternion.Euler(openAngleX, 0f, 0f);
        
        float progress = 0f;
        while (progress < 1f)
        {
            progress += Time.deltaTime * openSpeed;
            topLod.localRotation = Quaternion.Slerp(startRot, targetOpenRot, progress);
            yield return null; 
        }
        topLod.localRotation = targetOpenRot; // Make sure it's fully open

        // ===================================
        // Phase II：Long wait (Minutes and seconds)
        // ===================================
        Debug.Log($"<color=blue>⏳ The chest goes into cooling，Yes {respawnTimeMinutes} Reset in minutes。</color>");
        yield return new WaitForSeconds(respawnTimeMinutes * 60f);

        // ===================================
        // Phase III：Smoothly close the case
        // ===================================
        progress = 0f;
        startRot = topLod.localRotation; // The starting point is..“Opened”
        while (progress < 1f)
        {
            progress += Time.deltaTime * openSpeed;
            // Target point is the original closing angle we started recording. degrees
            topLod.localRotation = Quaternion.Slerp(startRot, originalClosedRotation, progress);
            yield return null;
        }
        topLod.localRotation = originalClosedRotation; // Make sure it closes

        // ===================================
        // Phase IV：Reset completely，Allow interaction again
        // ===================================
        isOpen = false;
        Debug.Log("<color=green>📦 The treasure box has been reset，Player can open again！</color>");
    }
}