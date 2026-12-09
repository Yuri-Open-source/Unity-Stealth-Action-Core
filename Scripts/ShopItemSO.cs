using UnityEngine;
using System.Collections.Generic;

public enum ShopItemType
{
    Clothing,    // Clothing parts
    Drug,        // Drugs
    Buff         // Supplies
}

public enum DrugTargetType
{
    None,   // Non-pharmacological
    Self,   // Use it on yourself
    NPC     // To the enemy/NPCUse
}

[CreateAssetMenu(fileName = "NewShopItem", menuName = "Shop/ShopItem")]
public class ShopItemSO : ScriptableObject
{
    [Header("--- Basic information ---")]
    public string itemId;
    public string itemName;
    [TextArea(3, 5)]
    public string description;
    public Sprite icon;
    public int price;
    public ShopItemType itemType;

    [Header("--- [Clothing] ---")]
    public ClothingSlot clothingSlot;

    [Header("--- [Drug-specific settings] ---")]
    public DrugTargetType drugTarget = DrugTargetType.None;
    public float effectDuration = 30f;

    [Header("--- [Numeric Changes] ---")]
    public float semenGainMultiplier = 1.0f; //Emancipation multiplier
    public float semenFlatBonus = 0f;//semen gain fixed value
    public float winProgressModifier = 0f;//Winning value multiplier

    [Header("--- 🌟 [New extension mechanism] ---")]
    [Tooltip("Multiplication rate：1.0 Normal，0.7 It's slowing down 30%，0.4 It's slowing down 60%")]
    public float moveSpeedMultiplier = 1.0f;

    [Tooltip("Sensitivity acquisition factor：1.0 Normal，1.5 It means sensitivity is growing fast 50%")]
    public float sensitivityGainMultiplier = 1.0f;

    [Tooltip("NPC Solder speed factor：1.0 Normal，2.0 It represents a doubling of alarm speed（It's easier to find）")]
    public float enemyDetectionSpeedMultiplier = 1.0f;

    [Tooltip("Every 5 Fixed sensitivity of seconds automatically increased")]
    public float passiveSensitivityGain = 0f;

    [Tooltip("【It's for a remote jump】Whether to enable random surprise irritation")]
    public bool isRandomRotor = false;

    [Tooltip("【vibrating sound】Sound Radius（Rice），The walls will attract NPC Come here")]
    public float vibrationNoiseRadius = 0f;

    [Header("--- [Organisation] ---")]
    public string playerStateModifier = "";
    public string npcStateModifier = "";

    [Header("--- 🎭 Retention effect of special mechanisms ---")]
    [Tooltip("Special mechanisms triggered when the item is equipped or used")]
    public List<ItemSpecialEffect> specialEffects = new List<ItemSpecialEffect>();
}