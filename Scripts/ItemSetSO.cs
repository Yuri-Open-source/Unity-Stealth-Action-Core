using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NewItemSet", menuName = "Shop/ItemSet (Combination)")]
public class ItemSetSO : ScriptableObject
{
    [Header("--- Combining basic technology information ---")]
    public string setName = "Mysterious Group";
    [TextArea(2, 4)]
    public string setDescription = "The hidden effect of activation when a given widget is assembled";

    [Header("--- It takes time【Equipment】Items ---")]
    [Tooltip("Only when these items are in the equipment tank at the same time，The combination will activate")]
    public List<ShopItemSO> requiredItems = new List<ShopItemSO>();

    [Header("--- 🌟 Combination Additional Buff Awards ---")]
    public float setSemenGainMultiplier = 1.0f; // I'll give you more than that
    public float setSemenFlatBonus = 0f;
    public float setWinProgressModifier = 0f;
    public float setMoveSpeedMultiplier = 1.0f;
    public float setPassiveSensitivityGain = 0f;// Fixed sensitivity added

    [Tooltip("Combine technology velocity multiplier：1.0 Normal，1.5 It means more insinuation/It's easier to be NPC Eyes locked")]
    public float setEnemyDetectionSpeedMultiplier = 1.0f;

    // 🌟 Add：The sensitivity of combination technology is increased by (For example:：1.3 Representative combinations make sensitivity grow fast 30%)
    public float setSensitivityGainMultiplier = 1.0f;

    public bool activateSetRotor = false;

    [Header("--- 🎭 Special mechanisms for portfolio technology ---")]
    [Tooltip("The special effect of extra activation after the combination")]
    public List<ItemSpecialEffect> setSpecialEffects = new List<ItemSpecialEffect>();
}