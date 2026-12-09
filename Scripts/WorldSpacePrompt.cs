using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class WorldSpacePrompt : MonoBehaviour
{
    [Header("--- Distance and Target ---")]
    public Transform player; 
    public float showDistance = 2.5f; 

    [Header("--- UI References ---")]
    public TextMeshProUGUI textComponent;
    public CanvasGroup canvasGroup; 

    [Header("--- Tip Content Settings ---")]
    public string kbKey = "F";
    public string gpKey = "□";

    private Camera mainCam;
    private PlayerController playerCtrl; // 🌟 Add：The status of the lead

    void Start()
    {
        mainCam = Camera.main;

        // Autosee Players
        if (player == null)
        {
            GameObject pObj = GameObject.FindGameObjectWithTag("Player");
            if (pObj != null) player = pObj.transform;
        }
        
        // 🌟 Get it on the player at the start of the process PlayerController Script
        if (player != null)
        {
            playerCtrl = player.GetComponent<PlayerController>();
        }

        if (canvasGroup != null) canvasGroup.alpha = 0f;
    }

void Update()
    {
        if (player == null || mainCam == null || canvasGroup == null) return;

        // 1. Dynamic Refresh Key
        string currentKey = (Gamepad.current != null) ? gpKey : kbKey;
        
        // 🌟 That's what's missing！Update calculated keys in real time to UI Text
        if (textComponent != null)
        {
            textComponent.text = $"{currentKey}";
        }

        // 2. Core interdiction mechanism：Ask the lead if he's busy right now？
        bool isPlayerBusy = false;
        if (playerCtrl != null)
        {
            // If in the interactive menu，Or in the process H Actions，Adjudged“Busy”
            isPlayerBusy = playerCtrl.isInteracting || playerCtrl.isDoingH; 
        }

        // 3. Distance and state double
        float dist = Vector3.Distance(transform.position, player.position);
        
        // Only“Close enough” and “Player Not Busy” Cases，Show only hints (Alpha = 1)
        float targetAlpha = (dist <= showDistance && !isPlayerBusy) ? 1f : 0f;
        
        canvasGroup.alpha = Mathf.Lerp(canvasGroup.alpha, targetAlpha, Time.deltaTime * 8f);

        // 4. The billboards are facing the camera
        if (canvasGroup.alpha > 0.01f) 
        {
            transform.rotation = mainCam.transform.rotation;
        }
    }
}