using UnityEngine;
using UnityEngine.EventSystems; 
using TMPro;

public class QuestSlotUI : MonoBehaviour, IPointerClickHandler
{
    [HideInInspector] public int slotIndex;
    private QuestManager manager;

    [Header("UI Text Components")]
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI descText;
    public TextMeshProUGUI rewardText;
    public TextMeshProUGUI progressText;

    public void SetupSlot(int index, QuestManager qm)
    {
        slotIndex = index;
        manager = qm;
    }

    public void UpdateUI(Quest quest)
    {
        if (quest == null || !quest.isActive) return;

        nameText.text = quest.questName;
        descText.text = quest.description;
        rewardText.text = $"Reward: <color=#FFD700>{quest.rewardGold} G</color>";

        RefreshProgress(quest);
    }

    public void RefreshProgress(Quest quest)
    {
        if (quest.isFailed)
        {
            progressText.text = "<color=#FF0000>Quest Failed!\n</color>";
            return;
        }

        if (quest.isCompleted)
        {
            progressText.text = "<color=#00FF00>Quest Complete!\n</color>";
            return;
        }

        switch (quest.goalType)
        {
            case QuestGoalType.CollectSemen:
                string timeStr = quest.timeLimit > 0 ? $"\nTime Limit: <color=#FFA500>{Mathf.CeilToInt(quest.timeRemaining)}s</color>" : "";
                progressText.text = $"Progress: {quest.currentAmount}/{quest.targetAmount} ml{timeStr}";
                break;

            case QuestGoalType.SexCount:
                progressText.text = $"Count: {quest.currentCount}/{quest.targetCount} times";
                break;

            case QuestGoalType.SurviveStealth:
                progressText.text = $"Stealth!\nTimer: <color=#00FFFF>{Mathf.CeilToInt(quest.timeRemaining)}s</color>";
                break;
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.clickCount == 2)
        {
            manager.TryClaimOrAbandonQuest(slotIndex);
        }
    }
}