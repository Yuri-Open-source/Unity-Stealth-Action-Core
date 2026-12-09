using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class TitleGamepadCursor : MonoBehaviour
{
    [Header("--- Duplicate PlayerController Parameters ---")]
    public float virtualMouseSpeed = 1200f; // Virtual Mouse Move Speed
    private float lastSquareClickTime = 0f; // Record the time of a block click

    void Start()
    {
        // 🌟 Core：Must be like the main game UIManager Unlock the mouse like that，Otherwise.. WarpCursorPosition The system will be locked！
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Update()
    {
        // Game does not load handles or mouse directly skip
        if (Gamepad.current == null || Mouse.current == null) return;

        // ==========================================
        // 1. Full copy PlayerController Left click to move physical mouse logic
        // ==========================================
        Vector2 leftStick = Gamepad.current.leftStick.ReadValue();
        if (leftStick.sqrMagnitude > 0.01f)
{
    Vector2 currentMousePos = Mouse.current.position.ReadValue();
    // Target location
    Vector2 targetMousePos = currentMousePos + leftStick * virtualMouseSpeed * Time.unscaledDeltaTime;
    
    // 🌟 Introduction Vector2.Lerp A smooth transition，Erase the mechanical beat
    Vector2 smoothedMousePos = Vector2.Lerp(currentMousePos, targetMousePos, 0.5f);
    
    Mouse.current.WarpCursorPosition(smoothedMousePos);
}

        // ==========================================
        // 2. Duplicate PlayerController diamonds (Square) / South (Akey) Trigger Click
        // ==========================================
        bool confirmPressed = Gamepad.current.squareButton.wasPressedThisFrame || Gamepad.current.buttonSouth.wasPressedThisFrame;
        if (confirmPressed)
        {
            SimulateUIClick();
        }
    }

    // ==========================================
    // 3. It's perfect PlayerController Yes SimulateUIClick Core approach
    // ==========================================
    private void SimulateUIClick()
    {
        try 
        {
            if (EventSystem.current == null || Mouse.current == null) return;

            PointerEventData pointerData = new PointerEventData(EventSystem.current)
            {
                position = Mouse.current.position.ReadValue()
            };

            // Double-click determination
            if (Time.unscaledTime - lastSquareClickTime < 0.3f)
            {
                pointerData.clickCount = 2; 
            }
            else
            {
                pointerData.clickCount = 1; 
            }
            lastSquareClickTime = Time.unscaledTime;

            // Fire the penetrating rays
            List<RaycastResult> results = new List<RaycastResult>();
            EventSystem.current.RaycastAll(pointerData, results);

            if (results == null || results.Count == 0) return;

            GameObject target = results[0].gameObject;
            if (target == null) return;

            GameObject clickHandler = ExecuteEvents.GetEventHandler<IPointerClickHandler>(target);
            
            if (clickHandler != null)
            {
                ExecuteEvents.Execute(clickHandler, pointerData, ExecuteEvents.pointerClickHandler);
                Debug.Log($"<color=cyan>✨ [Same handle click] Successful trigger button：{clickHandler.name}</color>");
            }
        }
        catch (System.Exception e)
        {
            Debug.LogWarning($"Hand handle click intercept abnormal: {e.Message}");
        }
    }
}