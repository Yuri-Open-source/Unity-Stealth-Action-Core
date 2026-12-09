using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.IO;

public class SaveSlotUI : MonoBehaviour
{
    public TextMeshProUGUI timeText;
    public TextMeshProUGUI semenText;
    public TextMeshProUGUI goldText;
    public Button deleteButton;

    private string filePath;
    private SaveUIManager uiManager; // Quote Master Manager to Refresh List

    // Initiating data from the receiver manager
    public void Init(GameSaveData data, string path, SaveUIManager manager)
    {
        filePath = path;
        uiManager = manager;

        timeText.text = $"Save Day: {data.saveTime}";
        semenText.text = $"Quantities of sperm: {data.totalSemen:F0} ml";
        goldText.text = $"コイン: {data.totalGold} G";

        // Tie Delete button
        deleteButton.onClick.RemoveAllListeners();
        deleteButton.onClick.AddListener(DeleteSaveFile);
    }

    void DeleteSaveFile()
    {
        // Physical removal of local files
        if (File.Exists(filePath))
        {
            File.Delete(filePath);
            Debug.Log($"<color=red>Other Organiser: {filePath}</color>");
        }
        
        // Notify master manager to read and refresh the list
        uiManager.RefreshSaveList();
    }
}