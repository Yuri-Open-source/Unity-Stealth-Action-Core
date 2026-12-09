using UnityEngine;
using System.Collections.Generic;
using TMPro; 
using UnityEngine.InputSystem;

public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance;

    public static string currentPlayerRegion = "Undefined";

    [Header("--- 🖥️ HUD Quest Tracker ---")]
    public TextMeshProUGUI hudQuestTrackerText;
    public KeyCode toggleHudKey = KeyCode.L; 

    [Header("--- 📜 Quest Scroll UI ---")]
    public GameObject questSlotPrefab;
    public Transform scrollContent;
    public int maxConcurrentQuests = 6;

    [HideInInspector]
    public QuestSlotUI[] questSlots;
    [HideInInspector]
    public Quest[] activeQuests;

    [Header("--- 🗃️ Generation Pools ---")]
    public string[] animPool = { "CowGirl", "ThighJob", "69", "EroSquat", "Amazon", "BackhandJob", "Ballet", "FootJob", "Oral", "Queen", "SideSaddle", "TitJob" };
    public PlayerController.ClothingState[] statePool = { PlayerController.ClothingState.HalfNaked, PlayerController.ClothingState.FullyNaked };
    public string[] itemPool = { "Rotor", "Anal Plug", "Collar", "Tentacle", "Vibrator", "Ball Gag", "Rotor (RC)", "Nipple Clips", "Eye Mask" };
    public float[] amountPool = { 100f, 300f, 500f, 700f };
    public float[] timePool = { 60f, 120f, 180f, 240f };
    public int[] countPool = { 1, 2, 3 };
    public string[] regionPool = { "Tenshu", "Omote", "Oumon" };

    private float uiRefreshTimer = 0f;
    private const float UI_REFRESH_RATE = 0.25f; 
    private PlayerController playerRef;
    private Dictionary<int, HashSet<Vector2Int>> slotVisitedCells = new Dictionary<int, HashSet<Vector2Int>>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    private void Start()
    {
        playerRef = FindObjectOfType<PlayerController>();

        questSlots = new QuestSlotUI[maxConcurrentQuests];
        activeQuests = new Quest[maxConcurrentQuests];

        for (int i = 0; i < maxConcurrentQuests; i++)
        {
            slotVisitedCells[i] = new HashSet<Vector2Int>();

            GameObject newSlotObj = Instantiate(questSlotPrefab, scrollContent);
            QuestSlotUI slotUI = newSlotObj.GetComponent<QuestSlotUI>();
            questSlots[i] = slotUI;
            slotUI.SetupSlot(i, this);

            activeQuests[i] = GenerateCombinatorialQuest();
            slotUI.UpdateUI(activeQuests[i]);
        }
    }

    private bool IsItemEquipped(string itemName)
    {
        if (string.IsNullOrEmpty(itemName)) return true;
        if (InventoryManager.Instance == null) return false;

        foreach (var item in InventoryManager.Instance.equippedItems)
        {
            if (item != null && item.itemName == itemName) return true;
        }
        return false;
    }

    private void Update()
    {
        bool togglePressed = Input.GetKeyDown(toggleHudKey) || (Gamepad.current != null && Gamepad.current.dpad.up.wasPressedThisFrame);

        if (togglePressed && hudQuestTrackerText != null)
        {
            GameObject hudObj = hudQuestTrackerText.gameObject;
            hudObj.SetActive(!hudObj.activeSelf); 
        }

        uiRefreshTimer += Time.deltaTime;
        bool shouldRefreshUI = uiRefreshTimer >= UI_REFRESH_RATE;
        string hudString = ""; 

        if (shouldRefreshUI)
        {
            uiRefreshTimer = 0f; 
        }

        for (int i = 0; i < activeQuests.Length; i++)
        {
            Quest q = activeQuests[i];
            if (q == null || !q.isActive || q.isCompleted || q.isFailed) continue;
            if (q.questName.Contains("[Unaccepted]")) continue; 

            bool conditionsMet = true;
            if (q.hasClothingLimit && playerRef != null && playerRef.currentClothingState != q.requiredState) conditionsMet = false;
            if (!string.IsNullOrEmpty(q.targetRegion) && q.targetRegion != currentPlayerRegion) conditionsMet = false;
            if (!string.IsNullOrEmpty(q.requiredItem) && !IsItemEquipped(q.requiredItem)) conditionsMet = false;

            if (q.goalType == QuestGoalType.SurviveStealth)
            {
                if (conditionsMet)
                {
                    if (q.timeRemaining > 0) q.timeRemaining -= Time.deltaTime;
                    if (q.timeRemaining < 0) q.timeRemaining = 0;

                    if (playerRef != null)
                    {
                        Vector2Int currentCell = new Vector2Int(Mathf.FloorToInt(playerRef.transform.position.x), Mathf.FloorToInt(playerRef.transform.position.z));
                        if (!slotVisitedCells[i].Contains(currentCell))
                        {
                            slotVisitedCells[i].Add(currentCell);
                            q.currentAmount += 1f;
                            if (q.currentAmount > q.targetAmount) q.currentAmount = q.targetAmount;
                        }
                    }

                    if (q.timeRemaining <= 0 && q.currentAmount >= q.targetAmount)
                    {
                        q.isCompleted = true;
                    }
                }
            }
            else if (q.timeLimit > 0)
            {
                q.timeRemaining -= Time.deltaTime;
                if (q.timeRemaining <= 0)
                {
                    q.isFailed = true;
                }
            }

            // 🌟 English version UI Collapse with HUD Refresh
            if (shouldRefreshUI)
            {
                string[] parts = q.description.Split(new string[] { "\n<color=#00FF00>[Progress]" }, System.StringSplitOptions.None);
                string baseDesc = parts[0];

                string menuProgressStr = "\n<color=#00FF00>[Progress] "; 
                
                string hudPrefix = $"<color=#AAAAAA>[{q.targetRegion}]</color> "; 
                
                if (q.hasClothingLimit) 
                {
                    string stateStr = q.requiredState == PlayerController.ClothingState.FullyNaked ? "Fully Naked" : "Half-Naked";
                    hudPrefix += $"<color=orange>[{stateStr}]</color> ";
                }
                
                if (!string.IsNullOrEmpty(q.requiredItem))
                {
                    hudPrefix += $"<color=#FF69B4>[{q.requiredItem}]</color> ";
                }

                string hudSingleLineStr = hudPrefix; 

                if (q.goalType == QuestGoalType.CollectSemen)
                {
                    menuProgressStr += $"Semen: {Mathf.FloorToInt(q.currentAmount)}/{q.targetAmount}ml ";
                    hudSingleLineStr += $"Semen: {Mathf.FloorToInt(q.currentAmount)}/{q.targetAmount}ml";
                }
                else if (q.goalType == QuestGoalType.SexCount)
                {
                    menuProgressStr += $"Service: {q.currentCount}/{q.targetCount} ";
                    
                    if (!string.IsNullOrEmpty(q.requiredAnimName))
                    {
                        hudSingleLineStr += $"<color=cyan>[{q.requiredAnimName}]</color> ";
                    }
                    hudSingleLineStr += $"Service: {q.currentCount}/{q.targetCount}";
                }
                else if (q.goalType == QuestGoalType.SurviveStealth)
                {
                    menuProgressStr += $"Dist: {Mathf.FloorToInt(q.currentAmount)}/{q.targetAmount}m | Exposed: {Mathf.CeilToInt(q.timeLimit - q.timeRemaining)}/{q.timeLimit}s ";
                    hudSingleLineStr += $"Dist: {Mathf.FloorToInt(q.currentAmount)}/{q.targetAmount}m | Exposed: {Mathf.CeilToInt(q.timeLimit - q.timeRemaining)}/{q.timeLimit}s";
                }

                if (q.timeLimit > 0 && q.goalType != QuestGoalType.SurviveStealth)
                {
                    menuProgressStr += $"| Left: {Mathf.Max(0, Mathf.CeilToInt(q.timeRemaining))}s ";
                    hudSingleLineStr += $" | Left: {Mathf.Max(0, Mathf.CeilToInt(q.timeRemaining))}s";
                }

                if (!conditionsMet)
                {
                    menuProgressStr += "</color><color=red>(Conditions Unmet! Check Gear/Outfit)</color>";
                    hudSingleLineStr = $"<color=#888888>{hudSingleLineStr}</color> <color=red>⚠Unmet Conditions</color>";
                }
                else
                {
                    menuProgressStr += "</color>";
                }

                q.description = baseDesc + menuProgressStr;
                questSlots[i].RefreshProgress(q);

                string cleanQuestName = q.questName.Split('\n')[0];
                hudString += $"<color=yellow>{cleanQuestName}</color> {hudSingleLineStr}\n";
            }
        }

        if (shouldRefreshUI && hudQuestTrackerText != null)
        {
            hudQuestTrackerText.text = string.IsNullOrEmpty(hudString) ? "" : hudString;
        }
    }

    private Quest GenerateCombinatorialQuest()
    {
        Quest q = new Quest();
        int template = Random.Range(0, 7);
        float difficultyMultiplier = 1.0f;

        string maybeItem = Random.value > 0.5f ? GetRandom(itemPool) : "";

        q.targetRegion = GetRandom(regionPool);

        switch (template)
        {
            case 0:
                q.goalType = QuestGoalType.CollectSemen;
                q.requiredAnimName = GetRandom(animPool);
                q.targetAmount = GetRandom(amountPool);
                q.questName = "[Pose Training]";
                q.description = $"Collect {q.targetAmount}ml semen in <color=orange>{q.requiredAnimName}</color> position.";
                difficultyMultiplier = 1.0f;
                break;

            case 1:
                q.goalType = QuestGoalType.CollectSemen;
                q.timeLimit = GetRandom(timePool);
                q.targetAmount = GetRandom(amountPool);
                q.questName = "[Time Attack]";
                q.description = $"Collect {q.targetAmount}ml semen within <color=orange>{q.timeLimit}s</color>.";
                difficultyMultiplier = 1.2f;
                break;

            case 2:
                q.goalType = QuestGoalType.CollectSemen;
                q.hasClothingLimit = true;
                q.requiredState = GetRandom(statePool);
                q.requiredItem = maybeItem;
                q.targetAmount = GetRandom(amountPool);

                string stateName = q.requiredState == PlayerController.ClothingState.FullyNaked ? "Fully Naked" : "Half-Naked";
                string itemText2 = string.IsNullOrEmpty(q.requiredItem) ? "" : $" with <color=orange>{q.requiredItem}</color> equipped";

                q.questName = string.IsNullOrEmpty(q.requiredItem) ? "[Shame Trial]" : "[Shame Toy Trial]";
                q.description = $"Collect {q.targetAmount}ml semen while <color=orange>{stateName}</color>{itemText2}.";
                difficultyMultiplier = q.requiredState == PlayerController.ClothingState.FullyNaked ? 1.5f : 1.2f;
                break;

            case 3:
                q.goalType = QuestGoalType.SexCount;
                q.requiredItem = maybeItem;
                q.requiredAnimName = GetRandom(animPool);
                q.targetCount = GetRandom(countPool);

                string itemText3 = string.IsNullOrEmpty(q.requiredItem) ? "" : $" with <color=orange>{q.requiredItem}</color> equipped";
                q.questName = string.IsNullOrEmpty(q.requiredItem) ? "[Service Trial]" : "[Toy Test Trial]";
                q.description = $"Serve {q.targetCount} times in <color=orange>{q.requiredAnimName}</color> position{itemText3}.";
                difficultyMultiplier = 1.2f;
                break;

            case 4:
                q.goalType = QuestGoalType.CollectSemen;
                q.hasClothingLimit = true;
                q.requiredState = GetRandom(statePool);
                q.targetAmount = GetRandom(amountPool);
                q.mustNotBeSpotted = true;

                string sName = q.requiredState == PlayerController.ClothingState.FullyNaked ? "Fully Naked" : "Half-Naked";
                q.questName = "[Outdoor Squeeze]";
                q.description = $"Collect {q.targetAmount}ml semen while <color=orange>{sName}</color> without being caught! (Don't get caught!)";
                difficultyMultiplier = q.requiredState == PlayerController.ClothingState.FullyNaked ? 2.2f : 1.8f;
                break;

            case 5:
                q.goalType = QuestGoalType.SexCount;
                q.hasClothingLimit = true;
                q.requiredState = GetRandom(statePool);
                q.requiredItem = maybeItem;
                q.timeLimit = GetRandom(timePool);
                q.targetCount = GetRandom(countPool);
                q.mustNotBeSpotted = true;

                string stateN = q.requiredState == PlayerController.ClothingState.FullyNaked ? "Fully Naked" : "Half-Naked";
                string itemText5 = string.IsNullOrEmpty(q.requiredItem) ? "" : $" with <color=orange>{q.requiredItem}</color> equipped";

                q.questName = "[Thrill Service]";
                q.description = $"Evade guards while <color=orange>{stateN}</color>{itemText5}, succeed {q.targetCount} times within <color=orange>{q.timeLimit}s</color>! (Don't get caught!)";
                difficultyMultiplier = q.requiredState == PlayerController.ClothingState.FullyNaked ? 3.0f : 2.5f;
                break;

            case 6:
                q.goalType = QuestGoalType.SurviveStealth;
                q.hasClothingLimit = true;
                q.requiredState = GetRandom(statePool);

                string maybeItemCase6 = "";
                if (Random.value > 0.5f)
                {
                    List<string> validItems = new List<string>();
                    string[] excludedIds = { "2", "4", "12", "19" }; 

                    if (ShopManager.Instance != null && ShopManager.Instance.allShopItems != null)
                    {
                        foreach (var shopItem in ShopManager.Instance.allShopItems)
                        {
                            if (shopItem == null) continue;
                            bool isExcluded = false;

                            foreach (string id in excludedIds)
                            {
                                if (shopItem.itemId == id)
                                {
                                    isExcluded = true;
                                    break;
                                }
                            }

                            if (!isExcluded && !validItems.Contains(shopItem.itemName))
                            {
                                validItems.Add(shopItem.itemName);
                            }
                        }
                    }

                    if (validItems.Count == 0)
                    {
                        foreach (var name in itemPool) validItems.Add(name);
                    }

                    if (validItems.Count > 0)
                    {
                        maybeItemCase6 = validItems[Random.Range(0, validItems.Count)];
                    }
                }
                q.requiredItem = maybeItemCase6;

                q.targetAmount = GetRandom(amountPool) / 5f;
                q.timeLimit = GetRandom(timePool);

                q.currentAmount = 0f;
                q.timeRemaining = q.timeLimit;
                q.mustNotBeSpotted = true;

                string pureState = q.requiredState == PlayerController.ClothingState.FullyNaked ? "Fully Naked" : "Half-Naked";
                string itemText6 = string.IsNullOrEmpty(q.requiredItem) ? "" : $" with <color=orange>{q.requiredItem}</color> equipped";

                q.questName = "[Pure Exhibition]";
                q.description = $"Walk <color=orange>{q.targetAmount}m</color> in new area while <color=orange>{pureState}</color>{itemText6} for <color=orange>{q.timeLimit}s</color>.";

                difficultyMultiplier = q.requiredState == PlayerController.ClothingState.FullyNaked ? 2.5f : 1.8f;
                break;
        }
        q.description = $"Location: <color=orange>{q.targetRegion}</color>\n" + q.description;

        float calcGold = 50f; 

        if (q.goalType == QuestGoalType.CollectSemen && q.targetAmount > 0) calcGold += q.targetAmount * 0.5f; 
        if (q.goalType == QuestGoalType.SexCount && q.targetCount > 0) calcGold += q.targetCount * 120f;       
        if (q.goalType == QuestGoalType.SurviveStealth && q.targetAmount > 0) calcGold += q.targetAmount * 10f; 
        if (q.timeLimit > 0) calcGold += q.timeLimit * 1.0f; 

        calcGold *= difficultyMultiplier;
        if (!string.IsNullOrEmpty(q.requiredItem)) calcGold *= 1.3f;

        q.rewardGold = Mathf.RoundToInt(calcGold);

        q.Initialize();
        q.questName += "\n<size=80%><color=#888888>[Unaccepted]</color></size>";

        return q;
    }

    public void ReportProgress(float amount, string animUsed, PlayerController.ClothingState currentState, List<string> equippedItems, bool isSpotted)
    {
        float roundedAmount = Mathf.Round(amount);

        for (int i = 0; i < activeQuests.Length; i++)
        {
            Quest q = activeQuests[i];
            if (q == null || !q.isActive || q.isCompleted || q.isFailed) continue;
            if (q.questName.Contains("[Unaccepted]")) continue;

            if (!string.IsNullOrEmpty(q.targetRegion) && q.targetRegion != currentPlayerRegion) 
            {
                continue; 
            }

            if (q.mustNotBeSpotted && isSpotted)
            {
                q.isFailed = true;
                questSlots[i].RefreshProgress(q);
                continue;
            }

            if (q.hasClothingLimit && currentState != q.requiredState) continue;
            if (!string.IsNullOrEmpty(q.requiredItem) && (equippedItems == null || !equippedItems.Contains(q.requiredItem))) continue;
            
            if (!string.IsNullOrEmpty(q.requiredAnimName) && !string.Equals(animUsed, q.requiredAnimName, System.StringComparison.OrdinalIgnoreCase)) continue;

            if (q.goalType == QuestGoalType.CollectSemen && roundedAmount > 0)
            {
                q.currentAmount += roundedAmount;
                if (q.currentAmount >= q.targetAmount)
                {
                    q.currentAmount = q.targetAmount;
                    q.isCompleted = true;
                }
                questSlots[i].RefreshProgress(q);
            }
            else if (q.goalType == QuestGoalType.SexCount && roundedAmount > 0)
            {
                q.currentCount += 1;
                if (q.currentCount >= q.targetCount)
                {
                    q.currentCount = q.targetCount;
                    q.isCompleted = true;
                }
                questSlots[i].RefreshProgress(q);
            }
        }
    }

    public void TryClaimOrAbandonQuest(int slotIndex)
    {
        Quest q = activeQuests[slotIndex];

        if (q.questName.Contains("[Unaccepted]"))
        {
            q.questName = q.questName.Replace("\n<size=80%><color=#888888>[Unaccepted]</color></size>", "\n<size=80%><color=#00FF00>[In Progress]</color></size>");
            if (slotVisitedCells.ContainsKey(slotIndex)) slotVisitedCells[slotIndex].Clear();
            questSlots[slotIndex].UpdateUI(q);
            return;
        }

        if (q.isCompleted)
        {
            PlayerController.totalGold += q.rewardGold;
            activeQuests[slotIndex] = GenerateCombinatorialQuest();
            if (slotVisitedCells.ContainsKey(slotIndex)) slotVisitedCells[slotIndex].Clear();
            questSlots[slotIndex].UpdateUI(activeQuests[slotIndex]);
        }
        else
        {
            activeQuests[slotIndex] = GenerateCombinatorialQuest();
            if (slotVisitedCells.ContainsKey(slotIndex)) slotVisitedCells[slotIndex].Clear();
            questSlots[slotIndex].UpdateUI(activeQuests[slotIndex]);
        }
    }

    private T GetRandom<T>(T[] array)
    {
        return array[Random.Range(0, array.Length)];
    }
}