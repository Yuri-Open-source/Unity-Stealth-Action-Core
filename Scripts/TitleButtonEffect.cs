using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

public class TitleButtonEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("--- 🔍 Suspend Zooming Settings ---")]
    [Tooltip("Target to be scaled up，If the default zoom button itself is not filled（You can drag it into the button Text）")]
    public Transform targetToScale;
    public float hoverScale = 1.18f; // Zoom in time of suspension
    public float scaleSpeed = 12f;   // Scale smooth transition speed

    private Vector3 originalScale;
    private Vector3 targetScale;

    void Start()
    {
        // 1. Initialize anchor
        if (targetToScale == null) targetToScale = transform;
        originalScale = targetToScale.localScale;
        targetScale = originalScale;
    }

    void Update()
    {
        // Use unscaledDeltaTime Make sure even if the game is suspended，UI And it's smooth
        targetToScale.localScale = Vector3.Lerp(targetToScale.localScale, targetScale, Time.unscaledDeltaTime * scaleSpeed);
    }

    // 🌟 Mouse Move：Bigger + Trigger Sweep
    public void OnPointerEnter(PointerEventData eventData)
    {
        targetScale = originalScale * hoverScale;
    }

    // 🌟 Mouse Out：Revert Size
    public void OnPointerExit(PointerEventData eventData)
    {
        targetScale = originalScale;
    }
}