using UnityEngine;
using UnityEngine.InputSystem;

public class ImmersiveUIToggle : MonoBehaviour
{
    [Header("--- Something to hide UI The canvas ---")]
    [Tooltip("Put what needs to be hidden UI Containers（I have to CanvasGroup Component）Drag here")]
    public CanvasGroup[] uiGroupsToHide;

    private bool isImmersiveMode = false;

    void Update()
    {
        // Listen \ key (Backslash)
        bool togglePressed = Input.GetKeyDown(KeyCode.Backslash) || (Gamepad.current != null && Gamepad.current.dpad.down.wasPressedThisFrame);
        if (togglePressed)
        {
            isImmersiveMode = !isImmersiveMode;
            
            foreach (CanvasGroup cg in uiGroupsToHide)
            {
                if (cg != null)
                {
                    // Core principles：Transparent only，Do not close object，Guaranteed all UI Backstage logic continues！
                    cg.alpha = isImmersiveMode ? 0f : 1f;
                    
                    // Close the ray detection while hiding，Invisible invisible buttons to prevent mouse points
                    cg.interactable = !isImmersiveMode;
                    cg.blocksRaycasts = !isImmersiveMode;
                }
            }

            if (isImmersiveMode)
                Debug.Log("<color=blue>👁️ The immersion mode is on：Permanent UI Hidden</color>");
            else
                Debug.Log("<color=blue>👁️ Insinuation mode closed：Permanent UI Restored</color>");
        }
    }
}