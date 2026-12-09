using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;
    public static event Action OnEquipmentChanged; 
    public static event Action<ShopItemSO> OnSelfDrugUsed; 

    public Dictionary<ShopItemSO, int> backpack = new Dictionary<ShopItemSO, int>();
    public ShopItemSO[] equippedItems = new ShopItemSO[12];

    // 🌟 Core Upgrade：A recorder for tracking the remaining time of the drug in real time（Ham Coroutine The handle）
    [Serializable]
    public class ActiveDrugTracker
    {
        public ShopItemSO drug;
        public float timeLeft;
        public Coroutine coroutine; 
    }
    [HideInInspector] public List<ActiveDrugTracker> activeDrugTrackers = new List<ActiveDrugTracker>();

    [Header("--- 🌟 Combination/Package system ---")]
    [Tooltip("Yes Inspector It's all configured ItemSetSO Combination Asset Drag it in")]
    public List<ItemSetSO> allItemSets = new List<ItemSetSO>();

    [HideInInspector] public ItemSetSO activeSet = null; 

    public string ActiveSetTitle => (activeSet != null) ? activeSet.setName : "";

    [Header("--- 🌟 Total properties superimposed in real time ---")]
    public float totalSemenGainMultiplier = 1.0f; 
    public float totalSemenFlatBonus = 0f;        
    public float totalWinProgressModifier = 1.0f; 
    public float totalPassiveSensitivityGain = 0f;
    
    public float totalSensitivityGainMultiplier = 1.0f; 
    public float totalEnemyDetectionSpeedMultiplier = 1.0f;

    public float totalMoveSpeedMultiplier = 1.0f; 
    public float maxVibrationNoiseRadius = 0f;   
    public bool hasRandomRotor = false;           
    
    public List<string> activeSetNames = new List<string>();

    private float activeDrugMultiplierBonus = 0f;
    private float activeDrugFlatBonus = 0f;
    private float activeDrugWinModifierBonus = 0f;
    private float activeDrugSensitivityBonus = 0f;
    
    private float activeDrugSensitivityMultiplierBonus = 0f; 
    private float activeDrugEnemyDetectionMultiplierBonus = 0f;
    
    private float activeDrugMoveSpeedMultiplier = 1.0f;

    public HashSet<ItemSpecialEffect> activeSpecialEffects = new HashSet<ItemSpecialEffect>();
    private List<ItemSpecialEffect> activeDrugSpecialEffects = new List<ItemSpecialEffect>();
    
    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Update()
    {
        bool useSelfDrug = Input.GetKeyDown(KeyCode.E) || (Gamepad.current != null && Gamepad.current.dpad.left.wasPressedThisFrame);
        bool useNPCDrug = Input.GetKeyDown(KeyCode.R) || (Gamepad.current != null && Gamepad.current.dpad.right.wasPressedThisFrame);

        if (useSelfDrug) UseDrugInSlot(10, DrugTargetType.Self);
        if (useNPCDrug) UseDrugInSlot(11, DrugTargetType.NPC);
    }

    public void EquipItem(ShopItemSO item)
    {
        if (item == null || !backpack.ContainsKey(item) || backpack[item] <= 0) return;

        if (!CanEquipItem(item))
        {
            Debug.LogWarning($"<color=yellow>【Equipment restrictions】Equipment failed！{item.itemName} The maximum number or part of the wear is reached！</color>");
            
            // And on the game screen, you know, tip the player（Need to go with step two）
            if (InventoryUIManager.Instance != null)
            {
                InventoryUIManager.Instance.SpawnTextNotification("The physical equip limit has been reached! (Equipment slot conflict)");
            }
            return;
        }

        if (equippedItems == null || equippedItems.Length < 12)
        {
            System.Array.Resize(ref equippedItems, 12);
        }

        int targetIndex = -1;

        if (item.itemType == ShopItemType.Clothing) targetIndex = FindEmptyOrReplaceSlot(item, 0, 5);
        else if (item.itemType == ShopItemType.Buff) targetIndex = FindEmptyOrReplaceSlot(item, 6, 9);
        else if (item.itemType == ShopItemType.Drug)
        {
            if (item.drugTarget == DrugTargetType.Self) targetIndex = 10;
            else if (item.drugTarget == DrugTargetType.NPC) targetIndex = 11;
        }

        if (targetIndex >= 0 && targetIndex < equippedItems.Length)
        {
            if (equippedItems[targetIndex] != null)
            {
                UnequipItem(targetIndex);
            }

            backpack[item]--;
            if (backpack[item] <= 0) backpack.Remove(item);

            equippedItems[targetIndex] = item;
            
            RecalculateTotalStats();
            Debug.Log($"<color=green>Successfully equipped {item.itemName} to slot {targetIndex}</color>");
        }
    }

    public bool HasSpecialEffect(ItemSpecialEffect effect)
    {
        return activeSpecialEffects.Contains(effect);
    }

    public void RecalculateTotalStats()
    {
        totalSemenGainMultiplier = 1.0f;
        totalSemenFlatBonus = 0f;
        totalWinProgressModifier = 1.0f;
        totalPassiveSensitivityGain = 0f;
        totalSensitivityGainMultiplier = 1.0f; 
        totalMoveSpeedMultiplier = 1.0f;
        totalEnemyDetectionSpeedMultiplier = 1.0f;
        maxVibrationNoiseRadius = 0f;
        hasRandomRotor = false;
        activeSetNames.Clear();
        activeSpecialEffects.Clear(); 

        CheckItemSetCombinations();

        for (int i = 6; i <= 9; i++) 
        {
            if (equippedItems[i] != null)
            {
                totalSemenGainMultiplier += (equippedItems[i].semenGainMultiplier - 1.0f);
                totalSemenFlatBonus += equippedItems[i].semenFlatBonus;
                totalWinProgressModifier += equippedItems[i].winProgressModifier;
                totalPassiveSensitivityGain += equippedItems[i].passiveSensitivityGain;
                totalSensitivityGainMultiplier += (equippedItems[i].sensitivityGainMultiplier - 1.0f);
                totalEnemyDetectionSpeedMultiplier += (equippedItems[i].enemyDetectionSpeedMultiplier - 1.0f);
                totalMoveSpeedMultiplier *= equippedItems[i].moveSpeedMultiplier;

                if (equippedItems[i].vibrationNoiseRadius > maxVibrationNoiseRadius)
                    maxVibrationNoiseRadius = equippedItems[i].vibrationNoiseRadius;

                if (equippedItems[i].isRandomRotor) hasRandomRotor = true;

                foreach (var effect in equippedItems[i].specialEffects)
                {
                    activeSpecialEffects.Add(effect);
                }
            }
        }

        if (activeSet != null)
        {
            activeSetNames.Add(activeSet.setName);

            totalSemenGainMultiplier += (activeSet.setSemenGainMultiplier - 1.0f);
            totalSemenFlatBonus += activeSet.setSemenFlatBonus;
            totalWinProgressModifier += activeSet.setWinProgressModifier;
            totalPassiveSensitivityGain += activeSet.setPassiveSensitivityGain;
            totalSensitivityGainMultiplier += (activeSet.setSensitivityGainMultiplier - 1.0f);
            totalEnemyDetectionSpeedMultiplier += (activeSet.setEnemyDetectionSpeedMultiplier - 1.0f);
            totalMoveSpeedMultiplier *= activeSet.setMoveSpeedMultiplier;
            
            if (activeSet.activateSetRotor) hasRandomRotor = true;

            foreach (var effect in activeSet.setSpecialEffects)
            {
                activeSpecialEffects.Add(effect);
            }
        }

        totalSemenGainMultiplier += activeDrugMultiplierBonus;
        totalSemenFlatBonus += activeDrugFlatBonus;
        totalWinProgressModifier += activeDrugWinModifierBonus;
        totalPassiveSensitivityGain += activeDrugSensitivityBonus;
        totalSensitivityGainMultiplier += activeDrugSensitivityMultiplierBonus;
        totalEnemyDetectionSpeedMultiplier += activeDrugEnemyDetectionMultiplierBonus;
        totalMoveSpeedMultiplier *= activeDrugMoveSpeedMultiplier;

        foreach (var effect in activeDrugSpecialEffects)
        {
            activeSpecialEffects.Add(effect);
        }

        totalSemenGainMultiplier = Mathf.Clamp(totalSemenGainMultiplier, 0.5f, 4.0f);
        totalSemenFlatBonus = Mathf.Clamp(totalSemenFlatBonus, 0f, 10f);
        totalSensitivityGainMultiplier = Mathf.Clamp(totalSensitivityGainMultiplier, 0.2f, 3.0f);
        totalEnemyDetectionSpeedMultiplier = Mathf.Clamp(totalEnemyDetectionSpeedMultiplier, 0.3f, 2.5f);
        totalMoveSpeedMultiplier = Mathf.Clamp(totalMoveSpeedMultiplier, 0.4f, 1.8f);

        if (InventoryUIManager.Instance != null) InventoryUIManager.Instance.RefreshAllUI();
        OnEquipmentChanged?.Invoke();
    }

    private void CheckItemSetCombinations()
    {
        activeSet = null;
        if (allItemSets == null || allItemSets.Count == 0) return;

        List<ShopItemSO> currentEquippedList = new List<ShopItemSO>();
        foreach (var item in equippedItems)
        {
            if (item != null) currentEquippedList.Add(item);
        }

        ItemSetSO matchedSet = null;

        foreach (var set in allItemSets)
        {
            if (set == null || set.requiredItems == null || set.requiredItems.Count == 0) continue;

            bool isSatisfied = true;
            List<ShopItemSO> tempInventory = new List<ShopItemSO>(currentEquippedList);

            foreach (var reqItem in set.requiredItems)
            {
                if (tempInventory.Contains(reqItem))
                {
                    tempInventory.Remove(reqItem); 
                }
                else
                {
                    isSatisfied = false; 
                    break;
                }
            }

            if (isSatisfied)
            {
                if (matchedSet == null || set.requiredItems.Count > matchedSet.requiredItems.Count)
                {
                    matchedSet = set;
                }
            }
        }

        activeSet = matchedSet;
        if (activeSet != null)
        {
            Debug.Log($"<color=#00FFFF>[Set Activated] Current Set: {activeSet.setName}</color>");
        }
    }

    private void UseDrugInSlot(int slotIndex, DrugTargetType expectedTarget)
    {
        ShopItemSO drugToUse = equippedItems[slotIndex];

        if (drugToUse == null || drugToUse.itemType != ShopItemType.Drug || drugToUse.drugTarget != expectedTarget)
            return;

        if (expectedTarget == DrugTargetType.NPC)
        {
            PlayerController player = FindObjectOfType<PlayerController>();
            if (player == null) return;

            Collider[] hitColliders = Physics.OverlapSphere(player.transform.position, 3f, player.npcLayer);
            NPCMovement closestNPC = null;
            float minDistance = float.MaxValue;

            foreach (var hit in hitColliders)
            {
                NPCMovement npc = hit.GetComponent<NPCMovement>();
                if (npc != null)
                {
                    float dist = Vector3.Distance(player.transform.position, npc.transform.position);
                    if (dist < minDistance)
                    {
                        minDistance = dist;
                        closestNPC = npc;
                    }
                }
            }

            if (closestNPC == null)
            {
                Debug.LogWarning("<color=yellow>⚠️ No nearby NPC target found, drug kept!</color>");
                return; 
            }

            if (drugToUse.drugTarget == DrugTargetType.NPC)
            {
                OnSelfDrugUsed?.Invoke(drugToUse); 
            }

            Debug.Log($"<color=magenta>Successfully used {drugToUse.itemName} on NPC [{closestNPC.gameObject.name}]!</color>");
            closestNPC.SendMessage("ReceiveDrugEffect", drugToUse, SendMessageOptions.DontRequireReceiver);
        }
        else
        {
            Debug.Log($"<color=magenta>Used drug on self: {drugToUse.itemName}!</color>");
        }

        if (backpack.ContainsKey(drugToUse) && backpack[drugToUse] > 0)
        {
            backpack[drugToUse]--;
            if (backpack[drugToUse] <= 0) backpack.Remove(drugToUse);
        }
        else
        {
            equippedItems[slotIndex] = null; 
        }

        if (InventoryUIManager.Instance != null) InventoryUIManager.Instance.RefreshAllUI();
        OnEquipmentChanged?.Invoke();

        if (drugToUse.drugTarget == DrugTargetType.Self)
        {
            OnSelfDrugUsed?.Invoke(drugToUse);
            
            // 🌟 Accurate process tracking initiated
            ActiveDrugTracker tracker = new ActiveDrugTracker { drug = drugToUse, timeLeft = drugToUse.effectDuration };
            tracker.coroutine = StartCoroutine(DrugEffectTimerRoutine(tracker));
            activeDrugTrackers.Add(tracker);
        }
    }

    private IEnumerator DrugEffectTimerRoutine(ActiveDrugTracker tracker)
    {
        ShopItemSO drug = tracker.drug;

        if (drug.drugTarget == DrugTargetType.Self)
        {
            activeDrugMultiplierBonus += (drug.semenGainMultiplier - 1.0f);
            activeDrugFlatBonus += drug.semenFlatBonus;
            activeDrugWinModifierBonus += drug.winProgressModifier;
            activeDrugSensitivityBonus += drug.passiveSensitivityGain;
            activeDrugSensitivityMultiplierBonus += (drug.sensitivityGainMultiplier - 1.0f);
            activeDrugEnemyDetectionMultiplierBonus += (drug.enemyDetectionSpeedMultiplier - 1.0f);
            activeDrugMoveSpeedMultiplier *= drug.moveSpeedMultiplier;
            if (drug.specialEffects != null) activeDrugSpecialEffects.AddRange(drug.specialEffects);
        }
        RecalculateTotalStats(); 

        while (tracker.timeLeft > 0)
        {
            tracker.timeLeft -= Time.deltaTime;
            yield return null; 
        }

        if (drug.drugTarget == DrugTargetType.Self)
        {
            activeDrugMultiplierBonus -= (drug.semenGainMultiplier - 1.0f);
            activeDrugFlatBonus -= drug.semenFlatBonus;
            activeDrugWinModifierBonus -= drug.winProgressModifier;
            activeDrugSensitivityBonus -= drug.passiveSensitivityGain;
            activeDrugSensitivityMultiplierBonus -= (drug.sensitivityGainMultiplier - 1.0f);
            activeDrugEnemyDetectionMultiplierBonus -= (drug.enemyDetectionSpeedMultiplier - 1.0f);
            activeDrugMoveSpeedMultiplier /= drug.moveSpeedMultiplier;
            if (drug.specialEffects != null)
            {
                foreach (var effect in drug.specialEffects) activeDrugSpecialEffects.Remove(effect);
            }
        }
        
        activeDrugTrackers.Remove(tracker);
        RecalculateTotalStats(); 
    }

    // ==========================================
    // 🌟 Special interface for the archiving system
    // ==========================================
    public void ClearAllActiveDrugs()
    {
        foreach (var tracker in activeDrugTrackers)
        {
            if (tracker.coroutine != null) StopCoroutine(tracker.coroutine);
        }
        
        activeDrugMultiplierBonus = 0f;
        activeDrugFlatBonus = 0f;
        activeDrugWinModifierBonus = 0f;
        activeDrugSensitivityBonus = 0f;
        activeDrugSensitivityMultiplierBonus = 0f;
        activeDrugEnemyDetectionMultiplierBonus = 0f;
        activeDrugMoveSpeedMultiplier = 1.0f;
        activeDrugSpecialEffects.Clear();
        activeDrugTrackers.Clear();
        
        RecalculateTotalStats();
    }

    public void LoadSavedDrug(ShopItemSO drug, float timeLeft)
    {
        ActiveDrugTracker tracker = new ActiveDrugTracker { drug = drug, timeLeft = timeLeft };
        tracker.coroutine = StartCoroutine(DrugEffectTimerRoutine(tracker));
        activeDrugTrackers.Add(tracker);
    }

    public int FindEmptyOrReplaceSlot(ShopItemSO item, int startIndex, int endIndex)
    {
        for (int i = startIndex; i <= endIndex; i++)
        {
            if (equippedItems[i] == null) return i;
        }
        return startIndex;
    }

    public void UnequipItem(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= equippedItems.Length) return;

        ShopItemSO itemToUnequip = equippedItems[slotIndex];
        
        // 👇 🌟 Core security lock：If it's a remote jump,（IDYes7），And the remote's still outside，Stop it！
        if (itemToUnequip != null && itemToUnequip.itemId == "7") 
        {
            PlayerController pc = FindObjectOfType<PlayerController>();
            if (pc != null && pc.isRemoteDeployed)
            {
                Debug.LogWarning("The remote is still in hand/On the ground，You can't take off your jump！");
                if (InventoryUIManager.Instance != null) 
                    InventoryUIManager.Instance.SpawnTextNotification("Since I don't have the remote control on hand, I can't take it apart.！");
                return; // Direct intercept，No stripping logic down！
            }
        }

        if (itemToUnequip != null)
        {
            if (backpack.ContainsKey(itemToUnequip)) backpack[itemToUnequip]++;
            else backpack.Add(itemToUnequip, 1);

            equippedItems[slotIndex] = null;
            
            RecalculateTotalStats();
            OnEquipmentChanged?.Invoke();
        }
    }

    public void AddItem(ShopItemSO item)
    {
        if (item == null) return;

        if (backpack.ContainsKey(item)) backpack[item]++;
        else backpack.Add(item, 1);
    }

    public void RemoveItem(ShopItemSO item, int amount = 1)
    {
        if (backpack != null && backpack.ContainsKey(item))
        {
            backpack[item] -= amount;

            if (backpack[item] <= 0)
            {
                backpack.Remove(item);
            }

            OnEquipmentChanged?.Invoke(); 
        }
    }

    // ==========================================
    // 🛡️ Equipment physical ceiling security door
    // ==========================================
    private bool CanEquipItem(ShopItemSO newItem)
    {
        // It's a logic to keep clothes and drugs，Direct release
        if (newItem.itemType != ShopItemType.Buff) return true;

        int countSelf = 0;
        int countHoles = 0; // It's for recording 1 and 21 occupied“Hole”Number

        // Check Current 6 Present 9 No. No Buff What's in the slot?
        for (int i = 6; i <= 9; i++)
        {
            if (equippedItems[i] != null)
            {
                string eqId = equippedItems[i].itemId;
                
                if (eqId == newItem.itemId) countSelf++;
                
                // If there's one 1 Or.. 21，The record occupied a hole
                if (eqId == "1" || eqId == "21") countHoles++;
            }
        }

        string id = newItem.itemId;

        // Rule 1：Absolutely（Most 1 individual）
        if (id == "19" || id == "20" || id == "24" || id == "2" || id == "4" || id == "10" || id == "12")
        {
            if (countSelf >= 1) return false;
        }
        // Rule 2：Physics“Double hole”Crust restrictions（1 and 21 We can't add up 2 individual）
        else if (id == "1" || id == "21")
        {
            if (countHoles >= 2) return false;
        }
        // Rule 3：Double cap（Most 2 individual）
        else if (id == "8" || id == "23")
        {
            if (countSelf >= 2) return false;
        }

        return true; // It's enough，Allow equipment！
    }
}