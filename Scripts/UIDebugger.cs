using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;
using System.Collections.Generic;

public class UIDebugger : MonoBehaviour
{
    void Update()
    {
        
        // Listen to left mouse click
        if (Input.GetMouseButtonDown(0))
        {
            // If it's in the scene, EventSystem None，Direct error hint
            if (EventSystem.current == null)
            {
                Debug.LogError("<color=red>[UIProbes Fatal Error]</color> The scene is missing EventSystem！Please Hierarchy Right -> UI -> Event System Create！I can't light a frame without it！");
                return;
            }

            // Fire UI Ray
            PointerEventData pointerData = new PointerEventData(EventSystem.current)
            {
                position = Input.mousePosition
            };

            List<RaycastResult> results = new List<RaycastResult>();
            EventSystem.current.RaycastAll(pointerData, results);

            // Print all the rays UI Object
            if (results.Count > 0)
            {
                Debug.Log($"<color=blue>====== [UIProbes] Mouse point hit {results.Count} individual UI Object ======</color>");
                for (int i = 0; i < results.Count; i++)
                {
                    // Line up 0 The top floor、I stopped the click“You're so mean”
                    if (i == 0)
                    {
                        Debug.Log($"<color=yellow>🛑 [Intercept the real killer] The top interceptor is..: {results[i].gameObject.name}</color>");
                    }
                    else
                    {
                        Debug.Log($"-> The objects that are covered under it: {results[i].gameObject.name}");
                    }
                }
            }
            else
            {
                Debug.Log("<color=grey>[UIProbes] Mouse clicked air，I didn't touch anything with it Raycast Target Yes UI Object。</color>");
            }
            
            
        }
    }
}