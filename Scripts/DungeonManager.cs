using UnityEngine;
using TMPro; // Introduction TextMeshPro Namespace
using System.Collections;

public class DungeonManager : MonoBehaviour
{
    public static DungeonManager Instance;

    [Header("--- The dungeon rules ---")]
    public int targetClimaxCount = 1; // Number of requirements
    public int currentClimaxCount = 0; // Current Number
    public bool isPlayerInDungeon = false; // Is the player currently in a dungeon?

    [Header("--- Transfer and UI ---")]
    [Tooltip("When released, it is transmitted back to the birthplace of the Lord")]
    public Transform mainWorldSpawnPoint; 
    [Tooltip("Hang on the dungeon wall TextMeshPro Text Component")]
    public TextMeshProUGUI signBoardText; 

    void Awake()
    {
        // Set Single Cases，Easy for other scripts to call
        if (Instance == null) Instance = this;
        UpdateSign();
    }

    // The player was called when he was thrown into the dungeon for the first time
    public void EnterDungeon()
    {
        isPlayerInDungeon = true;
        currentClimaxCount = 0;
        UpdateSign();
    }

    // Every orgasm in the dungeon（Defeat）Time Call
    // Every orgasm in the dungeon（Defeat）Time Call
    public void AddClimax(PlayerController player)
    {
        if (!isPlayerInDungeon) return;

        // 1. Increased escape rate in the dungeon
        currentClimaxCount++; 

        UpdateSign();

        // Check for compliance，Execute release process if standards are met
        if (currentClimaxCount >= targetClimaxCount)
        {
            StartCoroutine(EscapeSequence(player));
        }
        else
        {
            Debug.Log($"ここをVerれるには、あと {targetClimaxCount - currentClimaxCount} It's necessaryです！");
        }
    }

    // Update text on billboard
    void UpdateSign()
    {
        if (signBoardText != null)
        {
            signBoardText.text = $"<color=#FF3333>【Isolation Room Rules】</color>\nTo regain your freedom, you must reach orgasm {targetClimaxCount} times!\n\nCurrent Count: <size=150%>{currentClimaxCount} / {targetClimaxCount}</size>";
        }
    }

    // The release process
    IEnumerator EscapeSequence(PlayerController player)
    {
        // Wait0.5sec，Make sure the black screen animation is in progress
        yield return new WaitForSeconds(0.5f); 
        
        // Conduct physical transport，Back to the Lord
        if (player.controller != null) player.controller.enabled = false;
        player.transform.position = mainWorldSpawnPoint.position;
        player.transform.rotation = mainWorldSpawnPoint.rotation;
        if (player.controller != null) player.controller.enabled = true;

        
        // Fetch scripts on the player，One key to get dressed！
PlayerController pc = FindObjectOfType<PlayerController>();
if (pc != null)
{
    pc.RestoreAllClothing();
}

        // Reset the dungeon，Waiting for the next arrest
        isPlayerInDungeon = false;
        currentClimaxCount = 0; 
        UpdateSign();

        Debug.Log("<color=green>Released after serving sentence！Transferred to Main World！</color>");
    }
}