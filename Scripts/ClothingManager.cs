using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public enum ClothingSlot
{
    Top,          // Button 1: The tops
    Underwear,    // Button 2: lingerie
    Skirt,        // Button 3: The dress
    Panties,      // Button 4: Underpants
    Stockings,    // Button 5: Socks
    Shoes,        // Button 6: Shoes
    Deck          // Button 7: Deck
}

public class ClothingManager : MonoBehaviour
{
    [System.Serializable]
    public struct ClothingItem
    {
        public ClothingSlot slot;
        public List<GameObject> clothingObjects; 
    }

    public List<ClothingItem> clothingConfigs;
    public ClothingUIState uiStateController; 

    [Header("🔞 Dynamic Marseak Settings (Take what?)")]
    public GameObject censorChestLeft;   
    public GameObject censorChestRight;  
    public GameObject censorCrotch;      

    [Header("--- Policing model (FBX) ---")]
    public GameObject accessoryBlindfold; 
    public GameObject accessoryGag;       
    public GameObject accessoryCollar;    

    private Dictionary<ClothingSlot, List<GameObject>> clothingDict = new Dictionary<ClothingSlot, List<GameObject>>();
    private Dictionary<ClothingSlot, bool> isEquippedDict = new Dictionary<ClothingSlot, bool>();

    private PlayerController playerController;

    void Awake()
    {
        foreach (var item in clothingConfigs)
        {
            // 🌟 Rehabilitation 1：Whether it's physical or not,，Forced registration of this slot into the dictionary
            clothingDict[item.slot] = item.clothingObjects != null ? item.clothingObjects : new List<GameObject>();

            if (item.clothingObjects != null && item.clothingObjects.Count > 0)
            {
                GameObject firstValidObj = item.clothingObjects.Find(obj => obj != null);
                isEquippedDict[item.slot] = firstValidObj != null ? firstValidObj.activeSelf : true;
            }
            else
            {
                // 🌟 Rehabilitation 2：Without a physical model,（Like the bra），The default logic is“Put it on”Yes！
                isEquippedDict[item.slot] = true; 
            }
        }
    }

    void Start()
    {
        playerController = FindObjectOfType<PlayerController>();

        foreach (var slot in clothingDict.Keys)
        {
            if (uiStateController != null)
            {
                uiStateController.UpdateSlotUI(slot, isEquippedDict[slot]);
            }
        }

        NotifyPlayerClothingState();
    }

    void Update()
    {
        if (UnityEngine.EventSystems.EventSystem.current != null && 
            UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject != null && 
            UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject.GetComponent<TMPro.TMP_InputField>() != null)
        {
            return; 
        }

        if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Keypad1)) ToggleClothing(ClothingSlot.Top);
        if (Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Keypad2)) ToggleClothing(ClothingSlot.Underwear);
        if (Input.GetKeyDown(KeyCode.Alpha3) || Input.GetKeyDown(KeyCode.Keypad3)) ToggleClothing(ClothingSlot.Skirt);
        if (Input.GetKeyDown(KeyCode.Alpha4) || Input.GetKeyDown(KeyCode.Keypad4)) ToggleClothing(ClothingSlot.Panties);
        if (Input.GetKeyDown(KeyCode.Alpha5) || Input.GetKeyDown(KeyCode.Keypad5)) ToggleClothing(ClothingSlot.Stockings);
        if (Input.GetKeyDown(KeyCode.Alpha6) || Input.GetKeyDown(KeyCode.Keypad6)) ToggleClothing(ClothingSlot.Shoes);
        if (Input.GetKeyDown(KeyCode.Alpha7) || Input.GetKeyDown(KeyCode.Keypad7)) ToggleClothing(ClothingSlot.Deck);
    }

    public void ToggleClothing(ClothingSlot slot)
    {
        if (!clothingDict.ContainsKey(slot)) return;

        bool currentStatus = isEquippedDict[slot];
        bool newStatus = !currentStatus; 

        // Through Hiding/Show Models（Skip automatically if empty list，It won't be wrong）
        foreach (GameObject obj in clothingDict[slot])
        {
            if (obj != null)
            {
                obj.SetActive(newStatus);
            }
        }

        isEquippedDict[slot] = newStatus;

        if (uiStateController != null)
        {
            uiStateController.UpdateSlotUI(slot, newStatus);
        }

        NotifyPlayerClothingState();
    }

    private void NotifyPlayerClothingState()
    {
        bool top = isEquippedDict.ContainsKey(ClothingSlot.Top) ? isEquippedDict[ClothingSlot.Top] : false;
        bool underwear = isEquippedDict.ContainsKey(ClothingSlot.Underwear) ? isEquippedDict[ClothingSlot.Underwear] : false;
        bool skirt = isEquippedDict.ContainsKey(ClothingSlot.Skirt) ? isEquippedDict[ClothingSlot.Skirt] : false;
        bool panties = isEquippedDict.ContainsKey(ClothingSlot.Panties) ? isEquippedDict[ClothingSlot.Panties] : false;

        bool isChestExposed = !underwear && !top;
        bool isCrotchExposed = !panties && !skirt;

        if (censorChestLeft != null) censorChestLeft.SetActive(isChestExposed);
        if (censorChestRight != null) censorChestRight.SetActive(isChestExposed);
        if (censorCrotch != null) censorCrotch.SetActive(isCrotchExposed);

        if (playerController != null)
        {
            playerController.UpdateClothingState(top, underwear, skirt, panties);
        }
    }

    public bool IsSlotEquipped(ClothingSlot slot)
    {
        if (isEquippedDict.ContainsKey(slot))
        {
            return isEquippedDict[slot];
        }
        return false; 
    }

    public void ForceSetClothing(ClothingSlot slot, bool isEquipped)
    {
        if (!clothingDict.ContainsKey(slot)) return;

        isEquippedDict[slot] = isEquipped;

        foreach (GameObject obj in clothingDict[slot])
        {
            if (obj != null) 
            {
                obj.SetActive(isEquipped);
            }
        }

        if (uiStateController != null)
        {
            uiStateController.UpdateSlotUI(slot, isEquipped);
        }

        NotifyPlayerClothingState();
    }

    public void SyncAccessories()
    {
        if (InventoryManager.Instance == null || InventoryManager.Instance.equippedItems == null) return;

        bool hasBlindfold = false, hasGag = false, hasCollar = false;

        foreach (var item in InventoryManager.Instance.equippedItems)
        {
            if (item != null)
            {
                if (item.itemId == "20") hasBlindfold = true;
                if (item.itemId == "10") hasGag = true;
                if (item.itemId == "24") hasCollar = true; 
            }
        }

        if (accessoryBlindfold != null && accessoryBlindfold.activeSelf != hasBlindfold) accessoryBlindfold.SetActive(hasBlindfold);
        if (accessoryGag != null && accessoryGag.activeSelf != hasGag) accessoryGag.SetActive(hasGag);
        if (accessoryCollar != null && accessoryCollar.activeSelf != hasCollar) accessoryCollar.SetActive(hasCollar);
    }
}