using UnityEngine;

// Target type：Collect semen、Number completed、Survive
public enum QuestGoalType { CollectSemen, SexCount, SurviveStealth }

[System.Serializable]
public class Quest
{
    public string questName;
    public string description;
    public QuestGoalType goalType;

    [Header("--- Target area ---")]
    public string targetRegion = ""; // 🌟 Add：Areas required by the mandate

    [Header("--- Target value ---")]
    public float targetAmount;    // Target semen volume
    public int targetCount;       // Target number
    public float timeLimit;       // Time limits (Greater than0Other Organiser)
    
    [Header("--- Real time progress ---")]
    public float currentAmount;
    public int currentCount;
    public float timeRemaining;

    [Header("--- Spell Limit ---")]
    public string requiredAnimName;    // Limit Actions (Other Organiser)
    public string requiredItem;        // Restrictions on carrying (Other Organiser)
    public bool mustNotBeSpotted;      // Shouldn't they be discovered?
    public bool hasClothingLimit;      // Is there a dress limit?
    public PlayerController.ClothingState requiredState; // Limit Status

    [Header("--- Status and awards ---")]
    public bool isActive;
    public bool isCompleted;
    public bool isFailed;
    public int rewardGold;

    // Initialise Task Status
    public void Initialize()
    {
        currentAmount = 0;
        currentCount = 0;
        timeRemaining = timeLimit;
        isActive = true;
        isCompleted = false;
        isFailed = false;
    }
}