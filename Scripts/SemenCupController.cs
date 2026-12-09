using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SemenCupController : MonoBehaviour
{
    [Header("⚙️ UI Component Reference")]
    public Image cupFillImage;         // Internal liquid progress bar (Image Type Required as Filled)
    public Image cupOutlineImage;      // External cup shell Image (It's for free、Half full、Full picture)
    public TextMeshProUGUI volumeText; // Text Component，Show "Quantities of semen: XXX ml"

    [Header("🎨 Picture of the three-state frame of the glass")]
    public Sprite emptyCupSprite;      // Empty Cup Status Chart (0 ml)
    public Sprite halfCupSprite;       // Half-full status map (0 ~ 500 ml Between)
    public Sprite fullCupSprite;       // Full Status Chart (>= 500 ml)

    [Header("📊 Data Configuration")]
    public float maxUiVolume = 500f;   // Value of full progress bar

    private float lastVolume = -1f;    // 📥 Add：Cache Previous Value，It's a way to compare whether it's changed or not

    void Update()
    {
        // 🔥 Core-connected black technology：Check if the total amount of semen has changed in each frame
        if (PlayerController.totalSemen != lastVolume)
        {
            lastVolume = PlayerController.totalSemen; // Update Cache
            UpdateCupUI(lastVolume);                  // Refresh UI Performance
        }
    }

    /// <summary>
    /// Refresh UI Show core logic
    /// </summary>
    private void UpdateCupUI(float currentVolume)
    {
        // 1. Update Text：The numbers will rise as they should，Not at all 500ml Limits
        if (volumeText != null)
        {
            volumeText.text = $"Total Semen: {currentVolume:F0} ml"; 
        }

        // 2. Update internal progress bar：Utilization Mathf.Clamp01 Ensure that the ratio is equal 0 Present 1 Between。
        // When global values exceed 500 Time，The proportion calculated is greater than 1，But it'll get stuck 1 (Name 100% Full)，Achieved UI No change effect。
        if (cupFillImage != null)
        {
            float fillRatio = Mathf.Clamp01(currentVolume / maxUiVolume);
            cupFillImage.fillAmount = fillRatio;
        }

        // 3. Update external cup status（Empty、Half full、All three-state switching）
        if (cupOutlineImage != null)
        {
            if (currentVolume < 250f)
            {
                cupOutlineImage.sprite = emptyCupSprite;
            }
            else if (currentVolume >= 250f && currentVolume < 500f)
            {
                cupOutlineImage.sprite = halfCupSprite;
            }
            else
            {
                cupOutlineImage.sprite = fullCupSprite;
            }
        }
    }
}