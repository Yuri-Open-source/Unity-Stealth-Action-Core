using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class VirtualNumberPad : MonoBehaviour
{
    public static VirtualNumberPad Instance;

    [Header("--- Virtual Keyboard UI ---")]
    public GameObject keypadRoot;             // 📥 Drag to a whole digital keyboard panel root object (Panel)
    private TMP_InputField currentInputField; // Text box currently being entered

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        if (keypadRoot != null) keypadRoot.SetActive(false); // Default Close
    }

    // 🌟 Open keyboard and bind target input box
    public void OpenKeypad(TMP_InputField targetInput)
    {
        currentInputField = targetInput;
        if (keypadRoot != null) 
        {
            keypadRoot.SetActive(true);
            Debug.Log("<color=cyan>⌨️ Virtual digital keyboard is out</color>");
        }
    }

    // 🌟 Close Keyboard
    public void CloseKeypad()
    {
        currentInputField = null;
        if (keypadRoot != null) 
        {
            keypadRoot.SetActive(false);
        }
    }

    // 🔢 Call on number button (Import "0"-"9")
    public void OnNumberButtonClicked(string numberStr)
    {
        if (currentInputField != null)
        {
            currentInputField.text += numberStr;
        }
    }

    // ⌫ Backup button
    public void OnBackspaceButtonClicked()
    {
        if (currentInputField != null && currentInputField.text.Length > 0)
        {
            currentInputField.text = currentInputField.text.Substring(0, currentInputField.text.Length - 1);
        }
    }

    // ✔️ Confirm button
    public void OnConfirmButtonClicked()
    {
        CloseKeypad();
    }
}