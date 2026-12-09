using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class ClothingUIState : MonoBehaviour
{
    [System.Serializable]
    public struct SlotIcon
    {
        public ClothingSlot slot;
        public Image iconImage; // UI Highlight icon on
    }

    public List<SlotIcon> uiIconsConfigs;
    private Dictionary<ClothingSlot, Image> iconDict = new Dictionary<ClothingSlot, Image>();

    // Palette Definition
    public Color equippedColor = Color.white; // Normal color when wearing (RGB: 255,255,255)
    public Color unequippedColor = new Color(0.25f, 0.25f, 0.25f, 0.8f); // Dark gray when taken off，A little transparency

    void Awake()
    {
        foreach (var item in uiIconsConfigs)
        {
            if (item.iconImage != null)
            {
                iconDict[item.slot] = item.iconImage;
            }
        }
    }

    // Core：Update UI Icon Status
    public void UpdateSlotUI(ClothingSlot slot, bool isEquipped)
    {
        if (iconDict.ContainsKey(slot))
        {
            // If you put it on, it'll be bright and white，Take them off and give them dark gray
            iconDict[slot].color = isEquipped ? equippedColor : unequippedColor;
        }
    }
}