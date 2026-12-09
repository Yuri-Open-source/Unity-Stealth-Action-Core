using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems; // This must be quoted to handle the click event

// Achieved IPointerClickHandler Interface to take over mouse clicks
public class EquipSlotUI : MonoBehaviour, IPointerClickHandler
{
    public int slotIndex; // Yes Inspector Here 10 Fill in each grid 0 Present 9
    public Image itemIcon; // Drag into the grid Image (Icon for displaying objects)

    // Automatically refresh the display of grids
    public void RefreshDisplay()
    {
        ShopItemSO equippedItem = InventoryManager.Instance.equippedItems[slotIndex];
        
        if (equippedItem != null)
        {
            itemIcon.sprite = equippedItem.icon;
            itemIcon.enabled = true;
        }
        else
        {
            itemIcon.sprite = null;
            itemIcon.enabled = false;
        }
    }

    // Mouse Click Event Listen
    public void OnPointerClick(PointerEventData eventData)
    {
        // If double click detected (clickCount == 2)
        if (eventData.clickCount == 2)
        {
            if (InventoryManager.Instance.equippedItems[slotIndex] != null)
            {
                InventoryManager.Instance.UnequipItem(slotIndex);
            }
        }
    }
}