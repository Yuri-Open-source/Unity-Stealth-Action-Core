using UnityEngine;
using System.IO;

public class UncensorPatchManager : MonoBehaviour
{
    public static UncensorPatchManager Instance;

    // Global static variable：Current position“To Marseilles”Status
    public static bool isUncensored = false; 
    
    private bool hasPatchFile = false; // Whether the record is patched
    private float lastZeroPressTime = 0f;  // Record last time press 0 Time

    // 🌟 Automatically Mount Blacktech：No manual drag，Auto Generate Backstage as Game Starts！
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void AutoInitialize()
    {
        if (Instance == null)
        {
            GameObject go = new GameObject("[UncensorPatchManager_Auto]");
            Instance = go.AddComponent<UncensorPatchManager>();
            DontDestroyOnLoad(go);
        }
    }

    void Awake()
    {
        if (Instance == null) Instance = this;

        // 🌟 Check the root after packing（Name .exe Current directory）Or in the editor Assets Peer Directory
        // Player just create a new name under this directory "uncensor.patch" empty file to activate
        string rootPath = Directory.GetParent(Application.dataPath).FullName;
        string patchFilePath = Path.Combine(rootPath, "uncensor.patch");

        // Alternative Path：Right there XXX_Data Or in the folder
        string altPatchFilePath = Path.Combine(Application.dataPath, "uncensor.patch");

        if (File.Exists(patchFilePath) || File.Exists(altPatchFilePath))
        {
            hasPatchFile = true;
            Debug.Log("<color=green>✨ [DLCPatches] Detected uncensor.patch！We're ready to go to Marseilles and hide the instructions。</color>");
        }
        else
        {
            Debug.Log("<color=grey>[DLCPatches] Patch file not detected，Keep Clean Mode。</color>");
        }
    }

    void Update()
    {
        // No Patch File，Nothing happens，We're not doing anything down there
        if (!hasPatchFile) return;

        // Listen to Digital Keyboard 0 (Keypad0) Or master keyboard 0 (Alpha0)
        if (Input.GetKeyDown(KeyCode.Alpha0) || Input.GetKeyDown(KeyCode.Keypad0))
        {
            // 🌟 Double-click（If two buttons are between less than 0.4 sec）
            if (Time.unscaledTime - lastZeroPressTime < 0.4f)
            {
                ToggleCensorship();
                lastZeroPressTime = 0f; // Reset，Prevention of multiple triggers at three times in a row
            }
            else
            {
                lastZeroPressTime = Time.unscaledTime;
            }
        }
    }

    private void ToggleCensorship()
    {
        isUncensored = !isUncensored;
        Debug.Log($"<color=pink>👗 [Patch effective] Marseak state switch：{(isUncensored ? "Closed (No code)" : "Enabled (Yeah)")}</color>");

        // 🌟 Act immediately on the Marseic object on the current image
        // All over the scene Renderer，Find a name censor or mosaic And the components are hidden
        Renderer[] allRenderers = FindObjectsOfType<Renderer>(true);
        foreach (Renderer r in allRenderers)
        {
            string objName = r.gameObject.name.ToLower();
            if (objName.Contains("censor") || objName.Contains("mosaic") || objName.Contains("h_censorship_ball"))
            {
                r.enabled = !isUncensored;
            }
        }
    }
}