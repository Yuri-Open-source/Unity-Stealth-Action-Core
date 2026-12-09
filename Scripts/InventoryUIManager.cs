using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class InventoryUIManager : MonoBehaviour
{
    public static InventoryUIManager Instance;

    [Header("--- Left: Category Tabs ---")]
    public Button tabAllButton;
    public Button tabClothingButton;
    public Button tabDrugButton;
    public Button tabBuffButton;

    [Header("--- Left: Inventory List ---")]
    public Transform itemGridParent;
    public GameObject itemButtonPrefab;

    [Header("--- Center: Details & Equip ---")]
    public Image detailIcon;
    public TextMeshProUGUI detailNameText;
    public TextMeshProUGUI detailDescText; 
    public TextMeshProUGUI detailCountText; 
    public Button equipButton;

    [Header("--- Right: Equip Slots ---")]
    public EquipSlotUI[] equipSlots;

    [Header("--- Asset Display ---")]
    public TextMeshProUGUI semenText;
    public TextMeshProUGUI goldText;

    [Header("--- 🎒 Text Notification Stream ---")]
    public Transform textNotificationContainer;     
    public GameObject textPopupPrefab;              

    private ShopItemSO selectedItem;
    private string currentFilterCategory = "All"; 

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (equipButton != null) equipButton.onClick.AddListener(ExecuteEquip);

        if (tabAllButton != null) tabAllButton.onClick.AddListener(() => FilterAndRefresh("All"));
        if (tabClothingButton != null) tabClothingButton.onClick.AddListener(() => FilterAndRefresh("Clothing"));
        if (tabBuffButton != null) tabBuffButton.onClick.AddListener(() => FilterAndRefresh("Buff"));
        if (tabDrugButton != null) tabDrugButton.onClick.AddListener(() => FilterAndRefresh("Drug"));

        RefreshAllUI();
    }

    void OnEnable()
    {
        InventoryManager.OnEquipmentChanged += RefreshAllUI;
        RefreshAllUI();
    }

    void OnDisable()
    {
        InventoryManager.OnEquipmentChanged -= RefreshAllUI;

        // When closing the backpack panel，Forced empties of all the drifting tips that haven't finished
        if (textNotificationContainer != null)
        {
            foreach (Transform child in textNotificationContainer)
            {
                // 👇 🌟 Core rehabilitation：Pay the gold！
                // If this sub-matter is the template you dragged into the slot itself,，Skip it，Don't kill them！
                if (textPopupPrefab != null && child.gameObject == textPopupPrefab)
                {
                    continue;
                }
                
                Destroy(child.gameObject);
            }
        }
    }

    public void FilterAndRefresh(string category)
    {
        currentFilterCategory = category;
        RefreshInventoryList();
    }

    public void RefreshAllUI()
    {
        RefreshInventoryList();
        RefreshEquipSlots();
        RefreshWalletUI();

        if (selectedItem != null) ShowDetail(selectedItem);
    }

    void RefreshInventoryList()
    {
        if (itemGridParent == null) return;
        
        foreach (Transform child in itemGridParent) Destroy(child.gameObject);
        
        if (InventoryManager.Instance == null || InventoryManager.Instance.backpack == null) return;

        ShopItemSO previousSelected = selectedItem;
        bool foundPrevious = false;
        ShopItemSO firstMatch = null;

        foreach (var kvp in InventoryManager.Instance.backpack)
        {
            ShopItemSO item = kvp.Key;
            int count = kvp.Value;
            if (item == null || count <= 0) continue; 

            bool isMatch = false;
            if (string.IsNullOrEmpty(currentFilterCategory) || currentFilterCategory.Equals("All", System.StringComparison.OrdinalIgnoreCase))
            {
                isMatch = true;
            }
            else
            {
                isMatch = item.itemType.ToString().Equals(currentFilterCategory, System.StringComparison.OrdinalIgnoreCase);
            }

            if (!isMatch) continue; 

            if (firstMatch == null) firstMatch = item;
            if (item == previousSelected) foundPrevious = true;

            GameObject go = Instantiate(itemButtonPrefab, itemGridParent);
            Transform iconTransform = go.transform.Find("Icon");
            if (iconTransform != null)
            {
                Image img = iconTransform.GetComponent<Image>();
                if (img != null) img.sprite = item.icon;
            }
            
            Transform countTransform = go.transform.Find("Icon/Count");
            if (countTransform != null) countTransform.gameObject.SetActive(false);

            Button btn = go.GetComponent<Button>();
            if (btn != null)
            {
                btn.onClick.AddListener(() => ShowDetail(item));
            }
        }
        
        if (foundPrevious)
        {
            ShowDetail(previousSelected); 
        }
        else if (firstMatch != null)
        {
            ShowDetail(firstMatch); 
        }
        else
        {
            ClearDetailPanel(); 
        }
    }
    
    void ClearDetailPanel()
    {
        selectedItem = null;
        detailIcon.enabled = false; 
        if (detailIcon != null) detailIcon.sprite = null;
        if (detailNameText != null) detailNameText.text = "";
        if (detailDescText != null) detailDescText.text = "";
        if (detailCountText != null) detailCountText.text = "";
        if (equipButton != null) equipButton.interactable = false;
    }

    void ShowDetail(ShopItemSO item)
    {
        selectedItem = item;
        detailIcon.enabled = true; 
        if (detailIcon != null) detailIcon.sprite = item.icon;
        if (detailNameText != null) detailNameText.text = item.itemName;

        if (detailDescText != null)
        {
            string finalDesc = item.description + "\n\n";

            // 1. Basic Info
            finalDesc += "<color=#FFD700>[Basic Info]</color>\n";
            if (item.itemType == ShopItemType.Clothing) finalDesc += $"Category: Clothing Part <color=yellow>[{item.clothingSlot}]</color>\n";
            else if (item.itemType == ShopItemType.Drug) finalDesc += $"Category: Consumable <color=blue>[{(item.drugTarget == DrugTargetType.Self ? "Use on Self" : "Use on NPC")}]</color>\nDuration: <color=orange>{item.effectDuration}s</color>\n";
            else if (item.itemType == ShopItemType.Buff) finalDesc += $"Category: Equipment <color=green>[Passive]</color>\n";

            // 2. Stats
            bool hasStats = false;
            string statsStr = "";

            if (item.semenGainMultiplier != 1.0f) { float v = (item.semenGainMultiplier - 1.0f) * 100f; statsStr += $"Semen Multiplier: <color={(v>0?"#00FF00":"#FF4500")}>{(v>0?"+":"")}{v:F0}%</color>\n"; hasStats = true; }
            if (item.semenFlatBonus != 0f) { statsStr += $"Semen Flat Bonus: <color={(item.semenFlatBonus>0?"#00FF00":"#FF4500")}>{(item.semenFlatBonus>0?"+":"")}{item.semenFlatBonus} ml</color>\n"; hasStats = true; }
            if (item.winProgressModifier != 0f) { float v = item.winProgressModifier * 100f; statsStr += $"Squeeze Efficiency: <color={(v>0?"#00FF00":"#FF4500")}>{(v>0?"+":"")}{v:F0}%</color>\n"; hasStats = true; }
            
            if (item.moveSpeedMultiplier != 1.0f) { float v = (item.moveSpeedMultiplier - 1.0f) * 100f; statsStr += $"Move Speed: <color={(v>0?"#00FF00":"#FF4500")}>{(v>0?"+":"")}{v:F0}%</color>\n"; hasStats = true; }
            if (item.sensitivityGainMultiplier != 1.0f) { float v = (item.sensitivityGainMultiplier - 1.0f) * 100f; statsStr += $"Sensitivity Gain Rate: <color={(v>0?"#FF4500":"#00FF00")}>{(v>0?"+":"")}{v:F0}%</color>\n"; hasStats = true; }
            if (item.enemyDetectionSpeedMultiplier != 1.0f) { float v = (item.enemyDetectionSpeedMultiplier - 1.0f) * 100f; statsStr += $"NPC Alert Rate: <color={(v>0?"#FF4500":"#00FF00")}>{(v>0?"+":"")}{v:F0}%</color>\n"; hasStats = true; }
            
            if (item.passiveSensitivityGain != 0f) { statsStr += $"Auto-Arousal: <color=#FF4500>+{(item.passiveSensitivityGain)} / 5s</color>\n"; hasStats = true; }
            if (item.vibrationNoiseRadius > 0f) { statsStr += $"Vibe Noise Radius: <color=#FF4500>{item.vibrationNoiseRadius} m</color>\n"; hasStats = true; }
            if (item.isRandomRotor) { statsStr += $"<color=#FF69B4>⚠ Random Rotor Stimulation</color>\n"; hasStats = true; }

            if (hasStats) finalDesc += "<color=#00FFFF>[Status Effects]</color>\n" + statsStr;

            // 3. Special Effects
            if (item.specialEffects != null && item.specialEffects.Count > 0)
            {
                finalDesc += "<color=#FF69B4>[Special Effects]</color>\n";
                foreach (var effect in item.specialEffects)
                {
                    if (effect == ItemSpecialEffect.ReducePlayerVision) finalDesc += "<color=red>▪ Blindness</color>\n";
                    else if (effect == ItemSpecialEffect.ForceNPCFollow) finalDesc += "<color=#FF69B4>▪ Forced Charm & Follow</color>\n";
                    else if (effect == ItemSpecialEffect.FreezeNearbyNPCs) finalDesc += "<color=#87CEEB>▪ Intimidation Freeze</color>\n";
                    else if (effect == ItemSpecialEffect.UnlockAction) finalDesc += "<color=#FF69B4>▪ Unlock Pose</color>\n";
                    else if (effect == ItemSpecialEffect.EnrageAllNPCs) finalDesc += "<color=red>▪ Frenzy Pheromone</color>\n";

                }
            }

            if (!hasStats && (item.specialEffects == null || item.specialEffects.Count == 0)) 
                finalDesc += "<color=#888888>No additional stats or special effects.</color>";

            detailDescText.text = finalDesc;
        }

        if (detailCountText != null)
        {
            int count = 0;
            if (InventoryManager.Instance.backpack.ContainsKey(item)) count = InventoryManager.Instance.backpack[item];
            detailCountText.text = $"Owned: {count}";
            
            if (equipButton != null) 
            {
                bool canEquipType = (item.itemType == ShopItemType.Clothing || item.itemType == ShopItemType.Buff || item.itemType == ShopItemType.Drug);
                
                bool isUnlockBook = (item.specialEffects != null && item.specialEffects.Contains(ItemSpecialEffect.UnlockAction));
                
                equipButton.interactable = (count > 0) && canEquipType;

                TextMeshProUGUI btnText = equipButton.GetComponentInChildren<TextMeshProUGUI>();
                if (btnText != null) 
                {
                    btnText.text = isUnlockBook ? "Use" : "Equip";
                }
            }
        }
    }

    void ExecuteEquip()
    {
        if (selectedItem == null) return;

        ShopItemSO currentItem = selectedItem;

        bool isUnlockBook = false;
        if (currentItem.specialEffects != null)
        {
            foreach (var effect in currentItem.specialEffects)
            {
                if (effect == ItemSpecialEffect.UnlockAction)
                {
                    isUnlockBook = true;
                    break;
                }
            }
        }

        if (isUnlockBook)
        {
            PlayerController player = FindObjectOfType<PlayerController>();
            
            if (player != null && player.RadialMenuActions != null && player.RadialMenuActions.Count > 0)
            {
                if (player.unlockedActionStatus == null) 
                {
                    player.unlockedActionStatus = new List<bool>();
                }

                List<int> lockedIndexes = new List<int>();
                for (int i = 0; i < player.RadialMenuActions.Count; i++)
                {
                    if (i >= player.unlockedActionStatus.Count) 
                    {
                        player.unlockedActionStatus.Add(false);
                    }
                    if (!player.unlockedActionStatus[i]) 
                    {
                        lockedIndexes.Add(i);
                    }
                }

                if (lockedIndexes.Count > 0)
                {
                    int randomIndex = lockedIndexes[Random.Range(0, lockedIndexes.Count)];
                    player.unlockedActionStatus[randomIndex] = true;
                    string unlockedAnimName = player.RadialMenuActions[randomIndex].animationName;
                    
                    SpawnTextNotification($"Pose Unlocked: {unlockedAnimName}");
                }
                else
                {
                    PlayerController.totalGold += 200;
                    SpawnTextNotification("All poses learned. Converted to 200 Gold.");
                }

                if (InventoryManager.Instance != null)
                {
                    InventoryManager.Instance.RemoveItem(currentItem, 1);
                }

                RefreshWalletUI(); 
                RefreshAllUI(); 
                
                return; 
            }
            else
            {
                Debug.LogWarning("⚠️ Use Failed: RadialMenuActions not configured or PlayerController missing.");
                return;
            }
        }

        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.EquipItem(currentItem);
        }
        
        if (currentItem != null && currentItem.itemType == ShopItemType.Clothing)
        {
            ClothingManager cm = FindObjectOfType<ClothingManager>();
            if (cm != null) cm.ForceSetClothing(currentItem.clothingSlot, true);
        }

        RefreshAllUI(); 
    }

    private System.Collections.IEnumerator HidePopupDelay(GameObject popup, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (popup != null) popup.SetActive(false);
    }

    void RefreshEquipSlots()
    {
        foreach (var slot in equipSlots)
        {
            if (slot != null) slot.RefreshDisplay();
        }
    }

    void RefreshWalletUI()
    {
        if (semenText != null) semenText.text = $"Semen: {PlayerController.totalSemen:F0} ml";
        if (goldText != null) goldText.text = $"Gold: {PlayerController.totalGold} G";
    }

    private System.Collections.IEnumerator HideInventoryPopupDelay(GameObject popup, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (popup != null) popup.SetActive(false);
    }

    public void SpawnTextNotification(string message)
    {
        if (textNotificationContainer != null && textPopupPrefab != null)
        {
            GameObject newTextObj = Instantiate(textPopupPrefab, textNotificationContainer);
            
            TextPopupItem popup = newTextObj.GetComponent<TextPopupItem>();
            if (popup != null)
            {
                popup.Init(message, 2.0f);
            }
        }
    }
}