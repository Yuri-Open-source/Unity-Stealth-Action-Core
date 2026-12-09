using UnityEngine;

public class RegionTrigger : MonoBehaviour
{
    [Header("--- 🗺️ Area Settings ---")]
    [Tooltip("Enter the name of the area，Like：Guard、Your Majesty、Mikura")]
    public string regionName = "Guard"; 

    private void OnTriggerEnter(Collider other)
    {
        // Make sure the object in is a player (The label must be Player)
        if (other.CompareTag("Player"))
        {
            // 1. Update Top Right UI
            if (HUDManager.Instance != null)
            {
                HUDManager.Instance.UpdateRegionNameUI(regionName);
            }

            // 2. Syncback logic：Tell the task manager where the player stands now
            if (QuestManager.Instance != null)
            {
                QuestManager.currentPlayerRegion = regionName;
                Debug.Log($"<color=cyan>🗺️ Player entered the area：{regionName}</color>");
            }
        }
    }
}