using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.InputSystem;

[Serializable]
public struct SerializableVector3
{
    public float x;
    public float y;
    public float z;
    public SerializableVector3(Vector3 v) { x = v.x; y = v.y; z = v.z; }
    public Vector3 ToVector3() { return new Vector3(x, y, z); }
}

[Serializable]
public struct ItemSaveSlot
{
    public string itemId;
    public int count;
}

[Serializable]
public struct NPCSaveData
{
    public string npcID;     
    public SerializableVector3 position;
    public SerializableVector3 rotation;
    public SerializableVector3 homePoint; // 🌟 It has to be home
    public bool isHostile;   
    public float alertTime;  
    public bool isChasing;   // 🌟 There must be a pursuit
    public bool isSeduced;   // 🌟 There must be a state of dementia
}

[Serializable]
public struct DrugEffectSaveSlot
{
    public string effectId;  
    public float timeLeft;   
}

[Serializable]
public struct QuestSaveData
{
    public string questName;
    public string description;
    public int goalType;          
    public float targetAmount;
    public float currentAmount;
    public int targetCount;
    public int currentCount;
    public float timeLimit;
    public float timeRemaining;
    public bool hasClothingLimit;
    public int requiredState;     
    public string requiredItem;
    public string requiredAnimName;
    public bool mustNotBeSpotted;
    public int rewardGold;
    public bool isActive;
    public bool isCompleted;
    public bool isFailed;
}

[Serializable]
public class GameSaveData
{
    public string saveTime;

    [Header("--- Player Core Stats ---")]
    public int sexCount;
    public int climaxCount;
    public int failCount;
    public int successCount;
    public float totalSemen;
    public int totalGold;
    public float currentSensitivity; // 🌟 Add：Save current sensitivity！
    public string currentTitle; 
    public string currentBodyStatus; 

    [Header("--- Player Spatial Data ---")]
    public SerializableVector3 playerPosition;
    public SerializableVector3 playerRotation;

    [Header("--- Player Clothing State ---")]
    public List<bool> clothingSlotStates;

    [Header("--- Inventory Data ---")]
    public List<ItemSaveSlot> backpackItems;
    public string[] equippedItemIds = new string[10];

    [Header("--- 🌟 Action Unlock Status ---")]
    public List<bool> unlockedActionStatus; 

    [Header("--- 🌟 Quest & Drug Systems ---")]
    public List<QuestSaveData> activeQuests; 
    public List<DrugEffectSaveSlot> activeDrugs; 

    [Header("--- NPC States ---")]
    public List<NPCSaveData> npcStates;
}


public class SaveUIManager : MonoBehaviour
{
    public static SaveUIManager Instance;
    public GameObject savePanelRoot; 

    [Header("--- Left: Stats UI ---")]
    public TextMeshProUGUI textSexCount;
    public TextMeshProUGUI textClimaxCount;
    public TextMeshProUGUI textFailCount;
    public TextMeshProUGUI textSuccessCount;
    public TextMeshProUGUI textSemen;
    public TextMeshProUGUI textGold;
    
    [Header("--- Left: Title & Status ---")]
    public TextMeshProUGUI textTitle;
    public TextMeshProUGUI textBodyStatus;
    
    public Button btnSave;

    [Header("--- Right: Save List ---")]
    public Transform saveListContent; 
    public GameObject saveSlotPrefab; 

    [Header("--- 🛠️ Debug ---")]
    public bool enableDebugKeys = true;

    [Header("--- Core Database ---")]
    [Tooltip("Drop all ShopItemSO assets here.")]
    public List<ShopItemSO> itemDatabase; 

    private string saveDirectory;
    private bool wasPanelActive = false;

    void Awake()
    {
        Instance = this;
        saveDirectory = Path.Combine(Application.dataPath, "../Saves/");
        if (!Directory.Exists(saveDirectory)) Directory.CreateDirectory(saveDirectory);
    }

    void Start()
    {
        btnSave.onClick.AddListener(CreateNewSave);
        if (savePanelRoot != null) savePanelRoot.SetActive(false);
    }

    void OnEnable()
    {
        RefreshLeftStats();
        RefreshSaveList();
    }

    void Update()
    {
        if (textSemen != null) textSemen.text = $"Semen: {PlayerController.totalSemen:F0} ml";
        if (textGold != null) textGold.text = $"Gold: {PlayerController.totalGold} G";

        if (savePanelRoot != null)
        {
            bool isPanelActive = savePanelRoot.activeSelf;
            
            if (isPanelActive && !wasPanelActive)
            {
                RefreshLeftStats();
                RefreshSaveList();
            }
            
            wasPanelActive = isPanelActive;
        }

        #if UNITY_EDITOR
        if (enableDebugKeys && savePanelRoot != null && savePanelRoot.activeSelf)
        {
            if (Input.GetKeyDown(KeyCode.F1)) { PlayerController.sexCount += 5; RefreshLeftStats(); }
            if (Input.GetKeyDown(KeyCode.F2)) { PlayerController.climaxCount += 5; RefreshLeftStats(); }
            if (Input.GetKeyDown(KeyCode.F3)) { PlayerController.successCount += 2; RefreshLeftStats(); }
            if (Input.GetKeyDown(KeyCode.F4)) { PlayerController.failCount += 2; RefreshLeftStats(); }
            if (Input.GetKeyDown(KeyCode.F5)) 
            {
                PlayerController.sexCount = 0;
                PlayerController.climaxCount = 0;
                PlayerController.successCount = 0;
                PlayerController.failCount = 0;
                RefreshLeftStats();
            }
        }
        #endif
    }
    
    public void RefreshLeftStats()
    {
        if (textSexCount != null) textSexCount.text = $"Sex Count: {PlayerController.sexCount}"; 
        if (textClimaxCount != null) textClimaxCount.text = $"Climax Count: {PlayerController.climaxCount}"; 
        if (textFailCount != null) textFailCount.text = $"Failure Count: {PlayerController.failCount}";
        
        if (textSuccessCount != null) 
            textSuccessCount.text = $"Success Count: {PlayerController.successCount}"; 

        if (textTitle != null) textTitle.text = $"Current Title:\n{GetLewdTitle()}";
        if (textBodyStatus != null) textBodyStatus.text = $"Body Status:\n{GetBodyStatus()}";
    }

    string GetLewdTitle()
    {
        int win = PlayerController.successCount;
        int fail = PlayerController.failCount;
        int totalBattles = win + fail;
        float winRate = totalBattles > 0 ? (float)win / totalBattles : 0;

        if (totalBattles >= 10)
        {
            if (winRate >= 0.8f) return "<color=#4B0082><b>[Semen Hunter]</b></color>"; 
            if (winRate <= 0.2f) return "<color=#8B008B><b>[Defeated Brat]</b></color>"; 
            if (win == 0 && fail >= 5) return "<color=#1F2937><b>[Unattractive Dummy]</b></color>"; 
            if (win > 30 && fail > 30) return "<color=#8B0000><b>[Frustrated Battle Maniac]</b></color>"; 
        }

        int sex = PlayerController.sexCount; 
        if (sex == 0) return "<color=#0F172A><b>[Pure Body]</b></color>"; 
        if (sex <= 5) return "<color=#003366><b>[Forbidden Fruit Taster]</b></color>"; 
        if (sex <= 15) return "<color=#7A3A00><b>[Novice Succubus]</b></color>"; 
        if (sex <= 30) return "<color=#700B3D><b>[Siren of Lust]</b></color>"; 
        if (sex <= 50) return "<color=#4A0E4E><b>[Semen-Squeezing Succubus]</b></color>"; 
        return "<color=#2B0000><b>[Ultimate Flesh Weapon]</b></color>"; 
    }

    string GetBodyStatus()
    {
        int climax = PlayerController.climaxCount; 

        if (climax == 0) return "<color=#0F3800><b>[Signs of Sensitivity]</b></color>"; 
        if (climax <= 10) return "<color=#800040><b>[Awakening Sensitivity]</b></color>"; 
        if (climax <= 30) return "<color=#7B008B><b>[Tidal Body]</b></color>"; 
        if (climax <= 60) return "<color=#5B0080><b>[Climax Addiction]</b></color>"; 
        return "<color=#3D003D><b>[Broken Pleasure Doll]</b></color>"; 
    }

    public void CreateNewSave()
    {
        PlayerController pc = FindObjectOfType<PlayerController>();
        ClothingManager cm = FindObjectOfType<ClothingManager>();
        NPCMovement[] allNPCs = FindObjectsOfType<NPCMovement>();

        if (pc == null) { Debug.LogError("PlayerController not found!"); return; }

        GameSaveData newData = new GameSaveData
        {
            saveTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
            
            sexCount = PlayerController.sexCount,
            climaxCount = PlayerController.climaxCount,
            failCount = PlayerController.failCount,
            successCount = PlayerController.successCount,
            totalSemen = PlayerController.totalSemen,
            totalGold = PlayerController.totalGold,
            currentSensitivity = pc.currentSensitivity, // 🌟 Save current sensitivity values
            currentTitle = GetLewdTitle(), 
            currentBodyStatus = GetBodyStatus(),

            playerPosition = new SerializableVector3(pc.transform.position),
            playerRotation = new SerializableVector3(pc.transform.eulerAngles),

            clothingSlotStates = new List<bool>(),
            backpackItems = new List<ItemSaveSlot>(),
            npcStates = new List<NPCSaveData>(),
            unlockedActionStatus = new List<bool>(pc.unlockedActionStatus), 
            activeQuests = new List<QuestSaveData>(),                       
            activeDrugs = new List<DrugEffectSaveSlot>()                    
        };

        if (cm != null)
        {
            foreach (ClothingSlot slot in Enum.GetValues(typeof(ClothingSlot)))
            {
                newData.clothingSlotStates.Add(cm.IsSlotEquipped(slot));
            }
        }

        if (InventoryManager.Instance != null)
        {
            foreach (var kvp in InventoryManager.Instance.backpack)
            {
                if (kvp.Key != null)
                {
                    newData.backpackItems.Add(new ItemSaveSlot { itemId = kvp.Key.itemId, count = kvp.Value });
                }
            }
            for (int i = 0; i < 10; i++)
            {
                var item = InventoryManager.Instance.equippedItems[i];
                newData.equippedItemIds[i] = (item != null) ? item.itemId : "";
            }

            foreach (var tracker in InventoryManager.Instance.activeDrugTrackers)
            {
                if (tracker.drug != null)
                {
                    newData.activeDrugs.Add(new DrugEffectSaveSlot { effectId = tracker.drug.itemId, timeLeft = tracker.timeLeft });
                }
            }
        }

        if (QuestManager.Instance != null && QuestManager.Instance.activeQuests != null)
        {
            foreach (var q in QuestManager.Instance.activeQuests)
            {
                if (q == null) continue;
                QuestSaveData sq = new QuestSaveData();
                sq.questName = q.questName;
                sq.description = q.description;
                sq.goalType = (int)q.goalType;
                sq.targetAmount = q.targetAmount;
                sq.currentAmount = q.currentAmount;
                sq.targetCount = q.targetCount;
                sq.currentCount = q.currentCount;
                sq.timeLimit = q.timeLimit;
                sq.timeRemaining = q.timeRemaining;
                sq.hasClothingLimit = q.hasClothingLimit;
                sq.requiredState = (int)q.requiredState;
                sq.requiredItem = q.requiredItem;
                sq.requiredAnimName = q.requiredAnimName;
                sq.mustNotBeSpotted = q.mustNotBeSpotted;
                sq.rewardGold = q.rewardGold;
                sq.isActive = q.isActive;
                sq.isCompleted = q.isCompleted;
                sq.isFailed = q.isFailed;
                
                newData.activeQuests.Add(sq); 
            }
        }

        foreach (var npc in allNPCs)
        {
            NPCSaveData nData = new NPCSaveData
            {
                npcID = npc.gameObject.name, 
                position = new SerializableVector3(npc.transform.position),
                rotation = new SerializableVector3(npc.transform.eulerAngles),
                homePoint = new SerializableVector3(npc.homePoint), 
                isHostile = npc.isHostile,
                
                // 👇 🌟 Core rehabilitation 1：Just keep the real security！
                alertTime = npc.currentAlertTime, 
                isChasing = npc.isChasing,
                isSeduced = npc.isSeduced
            };
            newData.npcStates.Add(nData);
        }

        string json = JsonUtility.ToJson(newData, true);
        string fileName = "Save_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".json";
        string fullPath = Path.Combine(saveDirectory, fileName);
        
        File.WriteAllText(fullPath, json);
        Debug.Log($"<color=green>Save successful! Path: {fullPath}</color>");

        RefreshSaveList();
    }

    public void RefreshSaveList()
    {
        if (saveListContent == null || saveSlotPrefab == null) return;

        foreach (Transform child in saveListContent) 
            Destroy(child.gameObject);

        if (!Directory.Exists(saveDirectory)) return;

        string[] files = Directory.GetFiles(saveDirectory, "*.json");
        Array.Sort(files, (a, b) => File.GetLastWriteTime(b).CompareTo(File.GetLastWriteTime(a)));

        foreach (string file in files)
        {
            GameObject go = Instantiate(saveSlotPrefab, saveListContent);

            string json = File.ReadAllText(file);
            GameSaveData data = JsonUtility.FromJson<GameSaveData>(json);

            Transform timeNode = go.transform.Find("Text_Time");
            Transform semenNode = go.transform.Find("Text_Semen");
            Transform goldNode = go.transform.Find("Text_Gold");

            if (timeNode != null) timeNode.GetComponent<TextMeshProUGUI>().text = $"Saved At:\n{data.saveTime}";
            if (semenNode != null) semenNode.GetComponent<TextMeshProUGUI>().text = $"Semen: {data.totalSemen:F0} ml";
            if (goldNode != null) goldNode.GetComponent<TextMeshProUGUI>().text = $"Gold: {data.totalGold} G";

            Transform deleteNode = go.transform.Find("Btn_Delete"); 
            if (deleteNode != null)
            {
                Button deleteBtn = deleteNode.GetComponent<Button>();
                if (deleteBtn != null)
                {
                    string capturedPath = file; 
                    
                    deleteBtn.onClick.RemoveAllListeners();
                    deleteBtn.onClick.AddListener(() => 
                    {
                        if (File.Exists(capturedPath))
                        {
                            File.Delete(capturedPath); 
                            Debug.Log($"<color=red>Deleted save: {capturedPath}</color>");
                        }
                        RefreshSaveList(); 
                    });
                }
            }

            Button btn = go.GetComponent<Button>();
            if (btn != null)
            {
                string capturedPath = file;
                btn.onClick.AddListener(() => LoadNewSave(capturedPath));
            }
        }
    }

    public void LoadNewSave(string filePath)
    {
        if (!File.Exists(filePath)) return;

        try
        {
            string json = File.ReadAllText(filePath);
            GameSaveData data = JsonUtility.FromJson<GameSaveData>(json);

            PlayerController pc = FindObjectOfType<PlayerController>();
            ClothingManager cm = FindObjectOfType<ClothingManager>();

            PlayerController.sexCount = data.sexCount;
            PlayerController.climaxCount = data.climaxCount;
            PlayerController.failCount = data.failCount;
            PlayerController.successCount = data.successCount;
            PlayerController.totalSemen = data.totalSemen;
            PlayerController.totalGold = data.totalGold;

            if (pc != null)
            {
                pc.currentSensitivity = data.currentSensitivity; // 🌟 Resume sensitivity to player when reading！
                pc.currentSeducedNPCs.Clear();

                if (pc.controller != null) pc.controller.enabled = false; 

                pc.transform.position = data.playerPosition.ToVector3();
                pc.transform.eulerAngles = data.playerRotation.ToVector3();

                if (pc.controller != null) pc.controller.enabled = true;  
                
                if (data.unlockedActionStatus != null && data.unlockedActionStatus.Count > 0)
                {
                    pc.unlockedActionStatus = new List<bool>(data.unlockedActionStatus);
                }
            }

            if (cm != null && data.clothingSlotStates != null)
            {
                int index = 0;
                foreach (ClothingSlot slot in Enum.GetValues(typeof(ClothingSlot)))
                {
                    if (index < data.clothingSlotStates.Count)
                    {
                        cm.ForceSetClothing(slot, data.clothingSlotStates[index]);
                        index++;
                    }
                }
            }

            if (InventoryManager.Instance != null)
            {
                InventoryManager.Instance.backpack.Clear();
                
                if (data.backpackItems != null)
                {
                    foreach (var itemSlot in data.backpackItems)
                    {
                        ShopItemSO so = FindItemById(itemSlot.itemId);
                        if (so != null)
                        {
                            InventoryManager.Instance.backpack.Add(so, itemSlot.count);
                        }
                    }
                }

                if (data.equippedItemIds != null)
                {
                    for (int i = 0; i < 10; i++)
                    {
                        if (i < data.equippedItemIds.Length)
                        {
                            InventoryManager.Instance.equippedItems[i] = FindItemById(data.equippedItemIds[i]);
                        }
                    }
                }
                
                InventoryManager.Instance.ClearAllActiveDrugs();
                if (data.activeDrugs != null)
                {
                    foreach (var drugSave in data.activeDrugs)
                    {
                        ShopItemSO drugSO = FindItemById(drugSave.effectId);
                        if (drugSO != null)
                        {
                            InventoryManager.Instance.LoadSavedDrug(drugSO, drugSave.timeLeft);
                        }
                    }
                }

                InventoryManager.Instance.RecalculateTotalStats();
            }

            if (QuestManager.Instance != null && data.activeQuests != null)
            {
                for (int i = 0; i < data.activeQuests.Count; i++)
                {
                    if (i >= QuestManager.Instance.maxConcurrentQuests) break;

                    QuestSaveData sq = data.activeQuests[i];
                    Quest q = new Quest();
                    q.questName = sq.questName;
                    q.description = sq.description;
                    q.goalType = (QuestGoalType)sq.goalType; 
                    q.requiredState = (PlayerController.ClothingState)sq.requiredState; 
                    q.targetAmount = sq.targetAmount;
                    q.currentAmount = sq.currentAmount;
                    q.targetCount = sq.targetCount;
                    q.currentCount = sq.currentCount;
                    q.timeLimit = sq.timeLimit;
                    q.timeRemaining = sq.timeRemaining;
                    q.hasClothingLimit = sq.hasClothingLimit;
                    q.requiredItem = sq.requiredItem;
                    q.requiredAnimName = sq.requiredAnimName;
                    q.mustNotBeSpotted = sq.mustNotBeSpotted;
                    q.rewardGold = sq.rewardGold;
                    q.isActive = sq.isActive;
                    q.isCompleted = sq.isCompleted;
                    q.isFailed = sq.isFailed;

                    QuestManager.Instance.activeQuests[i] = q;
                    
                    if (QuestManager.Instance.questSlots != null && i < QuestManager.Instance.questSlots.Length)
                    {
                        if (QuestManager.Instance.questSlots[i] != null) 
                            QuestManager.Instance.questSlots[i].UpdateUI(q);
                    }
                }
            }

            NPCMovement[] allNPCs = FindObjectsOfType<NPCMovement>();
            foreach (var npc in allNPCs)
            {
                NPCSaveData nData = data.npcStates.Find(n => n.npcID == npc.gameObject.name);
                
                if (!string.IsNullOrEmpty(nData.npcID)) 
                {
                    // 👇 🌟 Core Breakout：That's what I missed！Put the memory and state back on file NPC！
                    npc.RestoreFromSave(
                        nData.position.ToVector3(),
                        nData.homePoint.ToVector3(),
                        nData.alertTime,
                        nData.isChasing,
                        nData.isSeduced
                    );

                    // Restore rotation and initial hostile setting
                    npc.transform.eulerAngles = nData.rotation.ToVector3();
                    npc.isHostile = nData.isHostile;
                    
                    npc.gameObject.SetActive(true); 
                    InteractableNPC info = npc.GetComponent<InteractableNPC>();
                    if (info != null) info.canInteract = true; 
                }
            }

            RefreshLeftStats();
            savePanelRoot.SetActive(false);
            
            if (UIManager.Instance != null)
            {
                UIManager.Instance.CloseAllPanels();
            }
            else if (pc != null)
            {
                pc.SetUIMode(false); 
            }

            Debug.Log($"<color=#00FF00>Successfully loaded save from [{data.saveTime}]!</color>");
        }
        catch (Exception e)
        {
            Debug.LogError($"[Save Error] Error parsing or applying save: {e.Message}\n{e.StackTrace}");
        }
    }

    private ShopItemSO FindItemById(string id)
    {
        if (string.IsNullOrEmpty(id)) return null;
        return itemDatabase.Find(item => item.itemId == id);
    }
}