using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections.Generic;

public class TitleClickDetector : MonoBehaviour
{
    void Update()
    {
        // Trigger diagnosis every time you click the left mouse button
        if (Input.GetMouseButtonDown(0))
        {
            Debug.Log($"<color=white>================ 🖱️ Click Diagnosis Start ================</color>");
            Debug.Log($"⏱️ Current Time.timeScale = {Time.timeScale}");

            // 1. Check if there's a scene EventSystem
            if (EventSystem.current == null)
            {
                Debug.LogError("❌ [Major error] The scene is missing EventSystem Object！All UI Buttons can't respond to clicks！Please Hierarchy Right -> UI -> Event System Create。");
                return;
            }

            // 2. Launching rays to detect which mouse has been clicked UI Object
            PointerEventData pointerData = new PointerEventData(EventSystem.current)
            {
                position = Input.mousePosition
            };

            List<RaycastResult> results = new List<RaycastResult>();
            EventSystem.current.RaycastAll(pointerData, results);

            if (results.Count > 0)
            {
                GameObject topObject = results[0].gameObject;
                Debug.Log($"<color=green>🎯 The bottom of the mouse actually hits UI Yes：【{topObject.name}】</color>");

                // If it wasn't, StartGame button，Tip Shape
                Button btn = topObject.GetComponentInParent<Button>();
                if (btn != null)
                {
                    Debug.Log($"<color=cyan>✅ A button component was inserted in the success point：【{btn.gameObject.name}】</color>");
                }
                else
                {
                    Debug.LogWarning($"⚠️ [Hide Warning] in mouse point【{topObject.name}】Nothing Button Component！If it's a transparent picture，Please Inspector It's off the hook 【Raycast Target】！");
                }
            }
            else
            {
                Debug.LogWarning("⚠️ [The ray didn't hit] Mouse does not click any UI Elements！Check Canvas Is it mounted? 【Graphic Raycaster】 Component。");
            }
        }
    }
}