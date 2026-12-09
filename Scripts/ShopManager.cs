using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.Linq; 

public class ShopManager : MonoBehaviour
{
    [Header("--- Database ---")]
    public List<ShopItemSO> allShopItems; 

    [Header("--- 1. Top: Exchange ---")]
    public TMP_InputField exchangeInputField;
    public Button exchangeButton;

    [Header("--- 2. Left: Category Tabs ---")]
    public Button tabAllButton;
    public Button tabClothingButton;
    public Button tabBuffButton;
    public Button tabDrugButton;

    [Header("--- 3. Mid-Left: Item List ---")]
    public Transform itemGridParent;      
    public GameObject itemButtonPrefab;   

    [Header("--- 4. Mid-Right: Details ---")]
    public Image detailIcon;
    public TextMeshProUGUI detailNameText;
    public TextMeshProUGUI detailDescText;
    public TextMeshProUGUI detailPriceText;
    public TextMeshProUGUI detailCountText; 
    public Button buyButton;

    [Header("--- 5. Bottom: Asset Display ---")]
    public TextMeshProUGUI bottomSemenText;
    public TextMeshProUGUI bottomGoldText;

    private ShopItemSO selectedItem;
    public static ShopManager Instance;

    void Start()
    {
        buyButton.onClick.AddListener(ExecuteBuyItem);
        exchangeButton.onClick.AddListener(ExecuteSemenExchange);

        tabAllButton.onClick.AddListener(() => RefreshShopList("All"));
        tabClothingButton.onClick.AddListener(() => RefreshShopList("Clothing"));
        tabBuffButton.onClick.AddListener(() => RefreshShopList("Buff"));
        tabDrugButton.onClick.AddListener(() => RefreshShopList("Drug"));

        RefreshShopList("All");
        UpdateWalletUI();
    }

    void Update()
    {
    }

    void OnEnable()
    {
        UpdateWalletUI(); 
    }

    void RefreshShopList(string filterCategory)
    {
        foreach (Transform child in itemGridParent) 
        {
            Destroy(child.gameObject);
        }

        List<ShopItemSO> itemsToShow = new List<ShopItemSO>();

        if (string.IsNullOrEmpty(filterCategory) || filterCategory.Equals("All", System.StringComparison.OrdinalIgnoreCase)) 
        {
            itemsToShow = allShopItems;
        }
        else 
        {
            itemsToShow = allShopItems.Where(i => i.itemType.ToString().Equals(filterCategory, System.StringComparison.OrdinalIgnoreCase)).ToList();
        }

        foreach (var item in itemsToShow)
        {
            if (item == null) continue; 

            GameObject go = Instantiate(itemButtonPrefab, itemGridParent);
            
            Transform iconTransform = go.transform.Find("Icon");
            if (iconTransform != null)
            {
                Image img = iconTransform.GetComponent<Image>();
                if (img != null) img.sprite = item.icon;
            }

            Transform countTransform = go.transform.Find("Icon/Count");
            if (countTransform != null)
            {
                countTransform.gameObject.SetActive(false);
            }

            Button btn = go.GetComponent<Button>();
            if (btn != null)
            {
                btn.onClick.AddListener(() => ShowItemDetail(item));
            }
        }

        if (itemsToShow.Count > 0)
        {
            ShowItemDetail(itemsToShow[0]);
        }
        else
        {
            selectedItem = null;
            if (detailIcon != null) detailIcon.enabled = false; 
            if (detailNameText != null) detailNameText.text = "";
            if (detailDescText != null) detailDescText.text = "";
            if (detailPriceText != null) detailPriceText.text = "";
            if (detailCountText != null) detailCountText.text = "";
            if (buyButton != null) buyButton.interactable = false;
        }
    }

    void ShowItemDetail(ShopItemSO item)
    {
        selectedItem = item;
        if (item == null) return;

        detailIcon.enabled = true;
        if (detailIcon != null) detailIcon.sprite = item.icon;
        if (detailNameText != null) detailNameText.text = item.itemName;
        if (detailPriceText != null) detailPriceText.text = $"{item.price} G";

        if (detailDescText != null)
        {
            string finalDesc = item.description + "\n\n";

            finalDesc += "<color=#FFD700>[Basic Info]</color>\n";
            if (item.itemType == ShopItemType.Clothing) finalDesc += $"Category: Clothing Part <color=yellow>[{item.clothingSlot}]</color>\n";
            else if (item.itemType == ShopItemType.Drug) finalDesc += $"Category: Consumable <color=blue>[{(item.drugTarget == DrugTargetType.Self ? "Use on Self" : "Use on NPC")}]</color>\nDuration: <color=orange>{item.effectDuration}s</color>\n";
            else if (item.itemType == ShopItemType.Buff) finalDesc += $"Category: Equipment <color=green>[Passive]</color>\n";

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
            if (InventoryManager.Instance != null && InventoryManager.Instance.backpack.ContainsKey(item))
            {
                count = InventoryManager.Instance.backpack[item];
            }
            detailCountText.text = $"Owned: {count}";
        }
        buyButton.interactable = (PlayerController.totalGold >= item.price);
    }

    void ExecuteBuyItem()
    {
        if (selectedItem == null || PlayerController.totalGold < selectedItem.price) return;

        PlayerController.totalGold -= selectedItem.price;

        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.AddItem(selectedItem);
        }
        else
        {
            Debug.LogError("InventoryManager not found!");
        }

        if (selectedItem.itemType == ShopItemType.Clothing)
        {
            ClothingManager cm = FindObjectOfType<ClothingManager>();
            if (cm != null) cm.ForceSetClothing(selectedItem.clothingSlot, true);
        }

        UpdateWalletUI();
        ShowItemDetail(selectedItem); 
    }

    // ==========================================
    // 💰 Upgrading of the exchange system：Will "I'll buy gold with cum" For "Selling semen for gold"
    // Assumptions of economic exchange rate： 1 ml Semen = 2 A coin
    // ==========================================
    private float exchangeRate = 2f;

    void ExecuteSemenExchange()
    {
        if (exchangeInputField == null || string.IsNullOrEmpty(exchangeInputField.text)) return;

        // 1. Read the amount of semen the player wants to sell (ml)
        if (int.TryParse(exchangeInputField.text, out int sellAmount_ml))
        {
            // Defense programming：Prevent input of negative number or0
            if (sellAmount_ml <= 0) return;
            
            // 2. Check the player's inventory for sale
            if (PlayerController.totalSemen >= sellAmount_ml)
            {
                // 3. Compute the gold coins obtained (Remove Down，Prevent decimal gold coins)
                int goldToGive = Mathf.FloorToInt(sellAmount_ml * exchangeRate);

                // 4. Settlement：Less semen，Add gold
                PlayerController.totalSemen -= sellAmount_ml;
                PlayerController.totalGold += goldToGive;
                
                // 5. Empty input box after successful transaction
                exchangeInputField.text = ""; 

                // 6. Refresh Interface
                UpdateWalletUI();
                if (selectedItem != null) ShowItemDetail(selectedItem); 
            }
            else
            {
                Debug.LogWarning("<color=orange>【Transactions failed】Insufficient inventory！Please go get more。</color>");
            }
        }
    }

    // 🌟 Add Method：It's bound for you "All exchange (Tab All Button)" Move
    public void ExecuteExchangeAll()
    {
        // Read directly all semen on the player，Remove Down
        int allSemenAvailable = Mathf.FloorToInt(PlayerController.totalSemen);
        
        if (allSemenAvailable > 0)
        {
            // Fill in the input box，Then pretend to push the exchange button
            exchangeInputField.text = allSemenAvailable.ToString();
            ExecuteSemenExchange();
        }
    }

    void UpdateWalletUI()
    {
        if (bottomSemenText != null) bottomSemenText.text = $"Semen: {PlayerController.totalSemen:F0} ml";
        if (bottomGoldText != null) bottomGoldText.text = $"Gold: {PlayerController.totalGold} G";
    }
}