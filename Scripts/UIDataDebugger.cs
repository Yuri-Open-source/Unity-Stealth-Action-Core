using UnityEngine;
using TMPro;

public class UIDataDebugger : MonoBehaviour
{
    [Header("The ones that don't have to be refreshed Text Drag here")]
    public TextMeshProUGUI testSemenText;
    public TextMeshProUGUI testGoldText;

    void Update()
    {
        // Playtime，Push the keyboard [J key] Trigger detection
        if (Input.GetKeyDown(KeyCode.J))
        {
            Debug.Log("<color=blue>====== 🔍 UI The data infusion depth test begins ======</color>");

            // 1. Check the water table：Check for money and semen in the static variable library
            Debug.Log($"<color=yellow>[1. Backend Real Data]</color> PlayerController Medium Gold={PlayerController.totalGold} | Semen={PlayerController.totalSemen}");

            if (testSemenText == null || testGoldText == null)
            {
                Debug.LogError("<color=red>[2. Reference Lost]</color> You forgot Text Component Drag UIDataDebugger In the script！");
                return;
            }

            // 2. Check surface：Look UI What exactly are the words on the card now?
            Debug.Log($"<color=orange>[2. Frontend Current Display]</color> Semen UI Show: '{testSemenText.text}' | Gold UI Show: '{testGoldText.text}'");

            // 3. Forced injection：No Voodoo，Just stick back end data in UI
            testSemenText.text = $"Quantities of sperm: {PlayerController.totalSemen:F0} ml";
            testGoldText.text = $"コイン: {PlayerController.totalGold} G";

            Debug.Log($"<color=green>[3. Forced injection complete]</color> Forced Refresh，See if the numbers on the game screen have changed！");
            Debug.Log("<color=blue>=============================================</color>");
        }
    }
}