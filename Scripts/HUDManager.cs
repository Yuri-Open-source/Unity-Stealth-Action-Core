using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class HUDManager : MonoBehaviour
{
    public static HUDManager Instance;

    [Header("--- 1. Bottom Right: Equip Slots ---")]
    public Image iconBuffSlot1;
    public Image iconBuffSlot2;
    public Image iconBuffSlot3;
    public Image iconBuffSlot4;
    public Image iconDrugSelf;
    public Image iconDrugNPC;

    [Header("--- 2. Left: Buff Status List ---")]
    public Transform statusListParent;   
    public GameObject statusTextPrefab;  

    [Header("--- 3. Up：Location ---")]
    public TextMeshProUGUI regionNameText;

    private Dictionary<string, GameObject> activePassiveUI = new Dictionary<string, GameObject>();

    void Awake()
    {
        Instance = this;
    }

    void OnEnable()
    {
        InventoryManager.OnEquipmentChanged += RefreshQuickIcons;
        InventoryManager.OnEquipmentChanged += RefreshPassiveStatusList;
    }

    void OnDisable()
    {
        InventoryManager.OnEquipmentChanged -= RefreshQuickIcons;
        InventoryManager.OnEquipmentChanged -= RefreshPassiveStatusList;
    }

    void Start()
    {
        RefreshQuickIcons();
        RefreshPassiveStatusList();
    }

    void Update()
    {
        // 🌟 Synchronize the real time on the back of each frame，No miscalculation after reading
        SyncDrugTimersWithInventory();
    }

    void RefreshQuickIcons()
    {
        if (InventoryManager.Instance == null || InventoryManager.Instance.equippedItems.Length < 10) return;

        ShopItemSO[] items = InventoryManager.Instance.equippedItems;

        UpdateSingleSlotUI(iconBuffSlot1, items[6]);
        UpdateSingleSlotUI(iconBuffSlot2, items[7]);
        UpdateSingleSlotUI(iconBuffSlot3, items[8]);
        UpdateSingleSlotUI(iconBuffSlot4, items[9]);
        UpdateSingleSlotUI(iconDrugSelf, items[10]);
        UpdateSingleSlotUI(iconDrugNPC, items[11]);
    }

    void UpdateSingleSlotUI(Image slotImage, ShopItemSO item)
    {
        if (slotImage == null) return;

        if (item != null && item.icon != null)
        {
            slotImage.sprite = item.icon;
            slotImage.gameObject.SetActive(true);
        }
        else
        {
            slotImage.gameObject.SetActive(false);
        }
    }

    void RefreshPassiveStatusList()
    {
        if (InventoryManager.Instance == null || statusListParent == null) return;

        HashSet<string> currentValidBuffs = new HashSet<string>();

        ItemSetSO activeSet = InventoryManager.Instance.activeSet;
        if (activeSet != null)
        {
            string key = $"ActiveSet_{activeSet.setName}";
            currentValidBuffs.Add(key);

            string shortEffectDesc = GetItemSetEffectDesc(activeSet);
            string formatText = $"<color=#FFD700><b>[{activeSet.setName}]</b></color> {shortEffectDesc} <color=green>(Active)</color>";
            
            UpdateOrCreatePassiveUI(key, formatText);
            
            if (activePassiveUI.ContainsKey(key) && activePassiveUI[key] != null)
            {
                activePassiveUI[key].transform.SetAsFirstSibling();
            }
        }

        if (InventoryManager.Instance.equippedItems != null)
        {
            for (int i = 6; i <= 9; i++)
            {
                if (i >= InventoryManager.Instance.equippedItems.Length) break;

                ShopItemSO item = InventoryManager.Instance.equippedItems[i];
                if (item != null)
                {
                    string key = $"Slot_{i}";
                    currentValidBuffs.Add(key);

                    string effectStr = GetItemEffectDesc(item);
                    UpdateOrCreatePassiveUI(key, $"<color=yellow>[Equipped]</color> {item.itemName}: {effectStr}");
                }
            }
        }

        List<string> keysToRemove = new List<string>();
        foreach (var key in activePassiveUI.Keys)
        {
            if (!currentValidBuffs.Contains(key) && !key.StartsWith("Drug_"))
            {
                keysToRemove.Add(key);
            }
        }

        foreach (var key in keysToRemove)
        {
            Destroy(activePassiveUI[key]);
            activePassiveUI.Remove(key);
        }
    }

    void UpdateOrCreatePassiveUI(string key, string textContent)
    {
        if (!activePassiveUI.ContainsKey(key))
        {
            GameObject go = Instantiate(statusTextPrefab, statusListParent);
            activePassiveUI.Add(key, go);
        }

        TextMeshProUGUI txt = activePassiveUI[key].GetComponentInChildren<TextMeshProUGUI>();
        if (txt != null)
        {
            txt.text = textContent;
        }
    }

    private void SyncDrugTimersWithInventory()
    {
        if (InventoryManager.Instance == null || statusListParent == null) return;

        HashSet<string> currentValidDrugs = new HashSet<string>();

        foreach (var tracker in InventoryManager.Instance.activeDrugTrackers)
        {
            if (tracker.drug == null) continue;

            string uniqueKey = $"Drug_{tracker.drug.itemName}_{tracker.drug.drugTarget}";
            currentValidDrugs.Add(uniqueKey);

            string targetTag = (tracker.drug.drugTarget == DrugTargetType.Self) ? "<color=blue>[Drug-Self]</color>" : "<color=magenta>[Drug-NPC]</color>";
            string effectStr = GetItemEffectDesc(tracker.drug);
            
            string formatText = $"{targetTag} {tracker.drug.itemName}: {effectStr} (<color=orange>{tracker.timeLeft:F1}s</color>)";

            UpdateOrCreatePassiveUI(uniqueKey, formatText);
        }

        List<string> keysToRemove = new List<string>();
        foreach (var key in activePassiveUI.Keys)
        {
            if (key.StartsWith("Drug_") && !currentValidDrugs.Contains(key))
            {
                keysToRemove.Add(key);
            }
        }

        foreach (var key in keysToRemove)
        {
            if (activePassiveUI[key] != null) Destroy(activePassiveUI[key]);
            activePassiveUI.Remove(key);
        }
    }

    private string GetItemEffectDesc(ShopItemSO item)
    {
        string desc = "";

        if (item.semenGainMultiplier > 1.0f) desc += $"Gain +{(item.semenGainMultiplier - 1.0f) * 100:F0}% ";
        if (item.semenFlatBonus > 0f) desc += $"Base +{item.semenFlatBonus} ";
        if (item.winProgressModifier > 0f) desc += "Efficiency UP ";

        if (item.moveSpeedMultiplier < 1.0f) desc += $"Slow Down ";
        if (item.passiveSensitivityGain > 0f) desc += "Constant Arousal ";
        if (item.sensitivityGainMultiplier > 1.0f) desc += "Sensitive Body ";
        if (item.enemyDetectionSpeedMultiplier > 1.0f) desc += "Detection Rate UP ";
        if (item.isRandomRotor) desc += "Rotor Strike ";
        if (item.vibrationNoiseRadius > 0f) desc += "Noise Source ";

        if (item.specialEffects != null)
        {
            if (item.specialEffects.Contains(ItemSpecialEffect.ReducePlayerVision)) desc += "<color=red>Blindness</color> ";
            if (item.specialEffects.Contains(ItemSpecialEffect.ForceNPCFollow)) desc += "<color=#FF69B4>Forced Charm</color> ";
            if (item.specialEffects.Contains(ItemSpecialEffect.FreezeNearbyNPCs)) desc += "<color=#87CEEB>Intimidation Freeze</color> ";
        }

        if (string.IsNullOrEmpty(desc)) desc = "Active";
        return desc;
    }

    private string GetItemSetEffectDesc(ItemSetSO set)
    {
        if (set == null) return "";
        string desc = "";

        if (set.setSemenGainMultiplier > 1.0f) 
            desc += $"Semen +{(set.setSemenGainMultiplier - 1.0f) * 100:F0}% ";
        
        if (set.setSemenFlatBonus > 0f) 
            desc += $"Base Semen +{set.setSemenFlatBonus} ";

        if (set.setSensitivityGainMultiplier > 1.0f) 
            desc += $"Pleasure +{(set.setSensitivityGainMultiplier - 1.0f) * 100:F0}% ";
        
        if (set.setMoveSpeedMultiplier < 1.0f) 
            desc += $"Speed -{(1.0f - set.setMoveSpeedMultiplier) * 100:F0}% ";

        if (set.setEnemyDetectionSpeedMultiplier > 1.0f) 
            desc += $"Detection Speed +{(set.setEnemyDetectionSpeedMultiplier - 1.0f) * 100:F0}% ";

        if (set.setPassiveSensitivityGain > 0f) 
            desc += $"Passive Sensitivity + ";

        if (string.IsNullOrEmpty(desc)) 
            desc = set.setDescription; 

        return desc;
    }

    public void UpdateRegionNameUI(string newRegion)
    {
        if (regionNameText != null)
        {
            // Use rich text highlight area names
            regionNameText.text = $"<color=#FFFFFF>[{newRegion}]</color>";
        }
    }
}