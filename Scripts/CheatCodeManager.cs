using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class CheatCodeManager : MonoBehaviour
{
    public static CheatCodeManager Instance;

    [Header("--- Transfer Tags ---")]
    [Tooltip("The name of the colored room delivery point，Default Call HRoomSpawn")]
    public string hRoomSpawnName = "HRoomSpawn"; 

    public static bool isInHRoom = false;       // Global Tag：Current position HRoom Status
    private Vector3 previousPosition;           // Record the coordinates before entering the room
    private Quaternion previousRotation;        // Record the direction before entering the room
    private bool isTransitioning = false;

    // ⌨️ Keyboard Count ( [ ] Alternate 5 Times，Total 10 Times)
    private int kbIndex = 0; 
    private float kbTimer = 0f;

    // 🎮 Hand handle count ( R3 Continuous 5 Times)
    private int padClickCount = 0; 
    private float padTimer = 0f;

    public float inputTimeout = 3.0f; 

    // 🌟 Auto Generate Mount，You don't have to drag the script into the scene manually
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void AutoInitialize()
    {
        if (Instance == null)
        {
            GameObject go = new GameObject("[CheatCodeManager_Auto]");
            Instance = go.AddComponent<CheatCodeManager>();
            DontDestroyOnLoad(go);
            Debug.Log("<color=green>✨ [Secretary system] Automatic initialization complete！Coordinate transmission mode ready。</color>");
        }
    }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
    }

    void Update()
    {
        if (isTransitioning) return;

#if UNITY_EDITOR
        // ⚙️ F9 One-key debugging
        if (Input.GetKeyDown(KeyCode.F9))
        {
            Debug.Log("<color=cyan>⚙️ [Test Shortcuts F9] Trigger HRoom Coordinate Transfer！</color>");
            ToggleHRoomMode();
            return;
        }
#endif

        DetectKeyboardInput();
        DetectGamepadInput();
    }

    // ⌨️ Listen Keyboard：[ and ] Alternate 5 Times
    private void DetectKeyboardInput()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        if (kbIndex > 0)
        {
            kbTimer += Time.deltaTime;
            if (kbTimer > inputTimeout) { kbIndex = 0; kbTimer = 0f; }
        }

        bool leftPressed = kb.leftBracketKey.wasPressedThisFrame;   // [ key
        bool rightPressed = kb.rightBracketKey.wasPressedThisFrame; // ] key

        if (leftPressed || rightPressed)
        {
            bool expectedLeft = (kbIndex % 2 == 0);

            if ((expectedLeft && leftPressed) || (!expectedLeft && rightPressed))
            {
                kbIndex++;
                kbTimer = 0f;
                Debug.Log($"<color=yellow>[Keyboard Secret] {(expectedLeft ? "[" : "]")} Match Success ({kbIndex}/10)</color>");

                if (kbIndex >= 10)
                {
                    kbIndex = 0;
                    ToggleHRoomMode();
                }
            }
            else
            {
                kbIndex = leftPressed ? 1 : 0;
                kbTimer = 0f;
            }
        }
    }

    // 🎮 I'm listening to the handle：Right handle down (R3) Continuous 5 Times
    private void DetectGamepadInput()
    {
        Gamepad pad = Gamepad.current;
        if (pad == null) return;

        if (padClickCount > 0)
        {
            padTimer += Time.deltaTime;
            if (padTimer > inputTimeout) { padClickCount = 0; padTimer = 0f; }
        }

        if (pad.rightStickButton.wasPressedThisFrame)
        {
            padClickCount++;
            padTimer = 0f;
            Debug.Log($"<color=pink>[The handle secret] Right swing(R3) Click Success ({padClickCount}/5)</color>");

            if (padClickCount >= 5)
            {
                padClickCount = 0;
                ToggleHRoomMode();
            }
        }
    }

    public void ToggleHRoomMode()
    {
        if (isTransitioning) return;

        PlayerController player = FindObjectOfType<PlayerController>();
        SceneFader fader = FindObjectOfType<SceneFader>();

        if (player == null)
        {
            Debug.LogWarning("❌ Transmission failed：It wasn't found in the scene PlayerController！");
            return;
        }

        StartCoroutine(DoInSceneTeleport(player, fader));
    }

    private IEnumerator DoInSceneTeleport(PlayerController player, SceneFader fader)
    {
        isTransitioning = true;

        // 1. Fade to Blackscreen
        if (fader != null)
        {
            yield return StartCoroutine(fader.FadeIn());
        }

        // 🌟 Core：Temporary Close CharacterController Physics，Otherwise set position It won't work[cite: 1, 3, 5]
        CharacterController cc = player.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        if (!isInHRoom)
        {
            // --- Enter HRoom Small room ---
            // Note original coordinates and rotation before entering
            previousPosition = player.transform.position;
            previousRotation = player.transform.rotation;

            // Look for a small room
            GameObject spawnPoint = GameObject.Find(hRoomSpawnName);
            if (spawnPoint != null)
            {
                player.transform.position = spawnPoint.transform.position;
                player.transform.rotation = spawnPoint.transform.rotation;
                isInHRoom = true;
                Debug.Log($"<color=pink>✨ [Secret Transfer] Player successfully delivered to small room：{spawnPoint.transform.position}</color>");
            }
            else
            {
                Debug.LogError($"❌ Transmission failed：Name not found in scene '{hRoomSpawnName}' The object！Please HRoom An empty object named {hRoomSpawnName}");
            }
        }
        else
        {
            // --- Exit HRoom Small room ---
            // Return the previous coordinates
            player.transform.position = previousPosition;
            player.transform.rotation = previousRotation;
            isInHRoom = false;
            Debug.Log($"<color=green>🚪 [Secret Transfer] Leave the small room，Back to original position：{previousPosition}</color>");
        }

        // Restore CharacterController Physics[cite: 1, 3, 5]
        if (cc != null) cc.enabled = true;

        yield return new WaitForSeconds(0.2f);

        // 2. Fade Black Screen，Show a new picture
        if (fader != null)
        {
            yield return StartCoroutine(fader.FadeOut());
        }

        isTransitioning = false;
    }
}