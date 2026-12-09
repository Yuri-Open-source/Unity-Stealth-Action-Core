using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("--- Core Components ---")]
    public CharacterController controller;
    public Animator anim;
    private SimpleBattle sexScript;
    private static float _totalSemen = 0f;
    public static float maxTotalSemen = 10000f;

    [Header("--- Movement Parameters ---")]
    public float walkSpeed = 3f;
    public float sprintSpeed = 6f;
    public float crawlSpeed = 1.5f; 
    [HideInInspector] public bool isCrouching = false; // Recording whether he's currently down
    private float turnSmoothVelocity;
    public float virtualMouseSpeed = 1000f;
    public float virtualScrollSpeed = 2f;
    private float burstRumbleTimer = 0f;
    private float lastSquareClickTime = 0f;
    private bool isSprintToggled = false;

    [Header("--- 📳 Eject remote control system ---")]
    public GameObject remotePrefab; // Drag into the remote prefabricateds just made
    public bool isRemoteDeployed = false; // Is the remote outside?
    public NPCMovement npcHoldingRemote = null; // Which one? NPC Pick it up
    private GameObject activeRemoteObj; // Remote Control Entity on Earth
    private string vibratorItemId = "7"; 

    // Check if you're wearing a remote jumper
    public bool HasRemoteVibrator()
    {
        if (InventoryManager.Instance == null || InventoryManager.Instance.equippedItems == null) return false;
        foreach (var item in InventoryManager.Instance.equippedItems)
        {
            if (item != null && item.itemId == vibratorItemId) return true;
        }
        return false;
    }

    [Header("--- 🎮 Handheld remote shortcut ---")]
    private float dpadRightHoldTimer = 0f;
    private bool dpadRightLongPressTriggered = false;

    [Header("--- Jump & Physics ---")]
    public float gravity = -9.81f;
    private Vector3 velocity;

    [Header("--- Interaction Settings ---")]
    public float detectRange = 2f;
    public LayerMask npcLayer;
    public SceneFader fader;
    [HideInInspector] public bool isInteracting = false;
    [HideInInspector] public bool isDoingH = false;
    public NPCMovement isHostile;

    [HideInInspector] public string currentHAnimName = "";

    [Header("--- View Toggle ---")]
    public bool isFirstPerson = true;

    [Header("--- Animation Prefabs ---")]
    private GameObject currentSceneObject;
    public List<RandomAction> RadialMenuActions;
    public List<RandomAction> randomActions;

    [Header("--- Interaction Camera ---")]
    public CinemachineVirtualCamera interactionVcam;
    private Transform currentFPVAnchor;
    private Transform currentTPVAnchor;
    private float targetAngleY;

    [Header("--- UI ---")]
    public RadialMenuController radialMenu;
    public TextMeshProUGUI permanentSemenText;
    public GameObject rewardPopupGo;
    public TextMeshProUGUI rewardPopupText;
    public float rollDuration = 1.5f;
    public GameObject mainBarsPanel;
    public Slider mainRiskSlider;
    public Slider mainWinSlider;
    public Image mainRiskFillImage;  // 🌟 Add：Large Map Desktop Risk The strip Fill Layer
    public TextMeshProUGUI mainRiskMultiplierText; // 🌟 Add：Large Map Desktop Risk Multiplier text next to the bar


    [Header("--- Defeat Settings ---")]
    public Transform dungeonSpawnPoint;

    [System.Serializable]
    public struct RandomAction
    {
        public string animationName;
        public GameObject prefab;
    }

    [Header("👗 Clothing States")]
    public ClothingState currentClothingState = ClothingState.Dressed;
    public bool hasTop = true;
    public bool hasSkirt = true;
    public bool hasUnderwearTop = true;
    public bool hasUnderwearBottom = true;

    [Header("--- L1 Strip Settings ---")]
    private float l1HoldTimer = 0f;
    private bool hasTriggeredLongPress = false;
    public float longPressDuration = 0.4f;

    private float hPulseTimer = 0f;
    private float postOrgasmVulnerabilityTimer = 0f;
    public static float uiCloseProtectionTimer = 0f;

    public enum ClothingState
    {
        Dressed,
        HalfNaked,
        FullyNaked
    }

    private static int _totalGold = 0;
    public TextMeshProUGUI permanentGoldText;

    public static int totalGold
    {
        get { return _totalGold; }
        set { _totalGold = Mathf.Max(0, value); }
    }

    [Header("--- Seduction Limits ---")]
    public int maxSeducedCount = 2;
    [HideInInspector] public List<NPCMovement> currentSeducedNPCs = new List<NPCMovement>();

    [Header("--- Action Unlock System ---")]
    [Tooltip("Check to unlock action by default.")]
    public List<bool> unlockedActionStatus = new List<bool>();

    [Header("--- 🏛️ HRoom Actions ---")]
    public List<RandomAction> hRoomActions;

    public static int sexCount = 0;
    public static int climaxCount = 0;
    public static int failCount = 0;
    public static int successCount = 0;

    [Header("--- 🌿 Stealth System ---")]
    [HideInInspector] public bool isHidden = false;

    [Header("--- ⚠️ Alert UI ---")]
    public TextMeshProUGUI alertWarningText;
    private Collider[] alertColliders = new Collider[20];

    [Header("--- 🕳️ The empty-default system ---")]
    public float killZHeight = -40f; // Falling to the bottom30Forced to pull back in the rice time
    private Vector3 safeRespawnPoint;  // Record the security coordinates for the opening

    private Collider[] interactionColliders = new Collider[15];
    private Collider[] noiseColliders = new Collider[15];

    void Start()
    {
        safeRespawnPoint = transform.position;

        if (fader != null)
        {
            fader.gameObject.SetActive(true);

            if (fader.fadeGroup == null) fader.fadeGroup = fader.GetComponent<CanvasGroup>();
            if (fader.fadeGroup != null) fader.fadeGroup.alpha = 1f;

            StartCoroutine(fader.FadeOut(0.4f));
        }
        else
        {
            Debug.LogWarning("⚠️ Fader missing on PlayerController!");
        }

        isFirstPerson = true;

        CameraSwitcher switcher = GetComponent<CameraSwitcher>();
        if (switcher != null)
        {
            switcher.SetIsFirstPerson(true);
        }

        if (controller == null) controller = GetComponent<CharacterController>();
        if (anim == null) anim = GetComponent<Animator>();

        anim = GetComponent<Animator>();
        sexScript = GetComponent<SimpleBattle>();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        CinemachineCore.GetInputAxis = (axisName) =>
        {
            if (isInteracting) return 0f;

            // 🌟 Smart Merge：Try to read the handle right
            if (Gamepad.current != null)
            {
                Vector2 rightStick = Gamepad.current.rightStick.ReadValue();
                // Only when the pole is really pushed（More than dead 0.05）Time，I took over the camera
                if (axisName == "Mouse X" && Mathf.Abs(rightStick.x) > 0.05f) return rightStick.x * 2f;
                if (axisName == "Mouse Y" && Mathf.Abs(rightStick.y) > 0.05f) return rightStick.y * 2f;
            }

            // 🌟 If you're not in the handle,，Or the handle's not moving，Default seamless reading mouse input！
            return Input.GetAxis(axisName);
        };
    }

    void Update()
    {
        if (uiCloseProtectionTimer > 0f)
        {
            uiCloseProtectionTimer -= Time.unscaledDeltaTime;
        }

        if (transform.position.y < killZHeight)
        {
            Debug.LogWarning("<color=red>【Drop-proof system】Player detected empty，Forced to pull back to the surface！</color>");
            
            // ⚠️ Key knowledge points：Yes Unity Lee，We have to turn it off first CharacterController So you can change the coordinates with the code，Or you'll be forced back by a physical engine！
            if (controller != null) controller.enabled = false;
            
            transform.position = safeRespawnPoint; 
            velocity = Vector3.zero; // Clear the gravitational acceleration of accumulation，To prevent a fall and a fall
            
            if (controller != null) controller.enabled = true;
        }

#if UNITY_EDITOR
        if (Input.GetKeyDown(KeyCode.P))
        {
            totalGold += 10000;
            totalSemen += 10000;
            Debug.Log($"<color=yellow>[Dev] Assets Injected! Gold: {totalGold}G, Semen: {totalSemen}ml</color>");
            if (permanentGoldText != null) permanentGoldText.text = $"Gold: {totalGold}";
            if (permanentSemenText != null) permanentSemenText.text = $"Total Semen: {totalSemen:F0} ml";
        }
        if (Input.GetKeyDown(KeyCode.M))
        {
            Debug.Log($"<color=yellow>[Stats] Sex: {sexCount} | Climax: {climaxCount} | Defeat: {failCount} | Victory: {successCount}</color>");
        }
#endif

        bool isRadialMenuOpen = (radialMenu != null && radialMenu.gameObject.activeSelf);

        if (isInteracting && Gamepad.current != null && Mouse.current != null)
        {
            Vector2 leftStick = Gamepad.current.leftStick.ReadValue();
            if (leftStick.sqrMagnitude > 0.01f)
            {
                Vector2 currentMousePos = Mouse.current.position.ReadValue();
                Vector2 newMousePos = currentMousePos + leftStick * virtualMouseSpeed * Time.unscaledDeltaTime;
                Mouse.current.WarpCursorPosition(newMousePos);
            }

            if (Gamepad.current.squareButton.wasPressedThisFrame)
            {
                SimulateUIClick();
            }
            Vector2 rightStick = Gamepad.current.rightStick.ReadValue();
            if (Mathf.Abs(rightStick.y) > 0.1f)
            {
                SimulateUIScroll(rightStick.y);
            }
        }

        bool switchView = Input.GetKeyDown(KeyCode.V) || (Gamepad.current != null && Gamepad.current.crossButton.wasPressedThisFrame);
        if (switchView && !isInteracting)
        {
            isFirstPerson = !isFirstPerson;
            CameraSwitcher switcher = GetComponent<CameraSwitcher>();
            if (switcher != null) switcher.SetIsFirstPerson(isFirstPerson);
            UpdateCameraTarget();
        }

        if (isInteracting && !isRadialMenuOpen)
        {
            UpdateContinuousRumble();
            return;
        }

                // ===================================
        // 🎮 Hand handle cross right (D-Pad Right) Long/Short Click Test
        // ===================================
        bool gamepadDropCommand = false;
        bool gamepadPickCommand = false;

        if (Gamepad.current != null)
        {
            var dpadRight = Gamepad.current.dpad.right;

            // Just pressed it：Reset Status
            if (dpadRight.wasPressedThisFrame)
            {
                dpadRightHoldTimer = 0f;
                dpadRightLongPressTriggered = false;
            }

            // Hold on：Cumulative time
            if (dpadRight.isPressed)
            {
                dpadRightHoldTimer += Time.unscaledDeltaTime;

                // Hold over 0.5 sec -> Trigger Long（Drop the remote）
                if (dpadRightHoldTimer >= 0.5f && !dpadRightLongPressTriggered)
                {
                    dpadRightLongPressTriggered = true;
                    gamepadDropCommand = true; 
                }
            }

            // Unhand the handle：If it's short,（less than 0.5 sec）-> Trigger to pick up the remote
            if (dpadRight.wasReleasedThisFrame)
            {
                if (!dpadRightLongPressTriggered && dpadRightHoldTimer > 0f)
                {
                    gamepadPickCommand = true;
                }
                dpadRightHoldTimer = 0f;
            }
        }

        // ===================================
        // 1. Throw it out/Take back the remote logic (Keyboard T or The handle length)
        // ===================================
        
        // 🌟 Discard Condition：(Keyboard Press T And the remote's still on) Or.. (Right handle)
        if ((Input.GetKeyDown(KeyCode.T) && !isRemoteDeployed) || gamepadDropCommand)
        {
            if (HasRemoteVibrator()) 
            {
                isRemoteDeployed = true;
                activeRemoteObj = Instantiate(remotePrefab, transform.position, Quaternion.identity);
                Debug.Log("Dropped the jumper！");
            }
            else
            {
                Debug.Log("Unequipped remote jumper，Could not remove remote！");
            }
        }
        // 👇 🌟 Core rehabilitation：It has to be here else if！And with the prefix，We'll cut off the same range！
        // Pick up the terms：(Keyboard Press T And the remote's outside) Or.. (Short handle right button)
        else if ((Input.GetKeyDown(KeyCode.T) && isRemoteDeployed) || gamepadPickCommand)
        {
            if (activeRemoteObj != null && activeRemoteObj.activeSelf)
            {
                // It'll be within two meters of that
                if (Vector3.Distance(transform.position, activeRemoteObj.transform.position) < 2.0f)
                {
                    activeRemoteObj.GetComponent<VibratorRemote>().Reclaim();
                    Debug.Log("Got the jumper from the ground！");
                }
                else
                {
                    Debug.Log("It's too far from the remote，I can't find it！");
                }
            }
        }

        // ===================================
        // 2. Continuously increasing sensitivity logic (NPC Take it and you're wearing a jumper)
        // ===================================
        if (isRemoteDeployed && npcHoldingRemote != null && HasRemoteVibrator())
        {
            // Just.. NPC Take the remote，Your sensitivity rises every second！（You can adjust the values yourself）
            currentSensitivity += 8.0f * Time.deltaTime; 
        }

        if (Gamepad.current != null && !isInteracting)
        {
            var l1 = Gamepad.current.leftShoulder;

            if (l1.wasPressedThisFrame)
            {
                l1HoldTimer = 0f;
                hasTriggeredLongPress = false;
            }

            if (l1.isPressed)
            {
                l1HoldTimer += Time.unscaledDeltaTime;

                if (l1HoldTimer >= longPressDuration && !hasTriggeredLongPress)
                {
                    hasTriggeredLongPress = true;
                    ExecuteLongL1Press();
                }
            }

            if (l1.wasReleasedThisFrame)
            {
                if (!hasTriggeredLongPress && l1HoldTimer > 0f)
                {
                    ExecuteShortL1Press();
                }

                l1HoldTimer = 0f;
                hasTriggeredLongPress = false;
            }
        }

        if (Gamepad.current != null)
        {
            if (Gamepad.current.leftStick.ReadValue().sqrMagnitude < 0.01f)
            {
                isSprintToggled = false;
            }
            else if (Gamepad.current.leftStickButton.wasPressedThisFrame)
            {
                isSprintToggled = !isSprintToggled;
            }
        }

        if (isOrgasmStunned)
        {
            controller.Move(Vector3.zero);
            if (anim != null) anim.SetFloat("Speed", 0f);
            return;
        }

        // ==========================================
        // 👇 🌟 Downside Switch (KeyboardCkey / Right-hand shaker press R3)
        // ==========================================
        if (!isInteracting && !isDoingH) // Make sure you don't interact
        {
            bool crouchToggle = Input.GetKeyDown(KeyCode.C) || 
                               (Gamepad.current != null && Gamepad.current.rightStickButton.wasPressedThisFrame);
            if (crouchToggle)
            {
                isCrouching = !isCrouching;
                Debug.Log(isCrouching ? "Into submersible mode" : "Disengage");
            }
        }

        if (postOrgasmVulnerabilityTimer > 0f)
        {
            postOrgasmVulnerabilityTimer -= Time.deltaTime;
        }

        HandleSensitivityAndRotor();

        if (mainRiskSlider != null) mainRiskSlider.value = currentSensitivity;
        if (mainWinSlider != null) mainWinSlider.value = 0f;

        if (mainRiskFillImage != null || mainRiskMultiplierText != null)
        {
            Color mainColor = Color.white;
            string mainMultStr = "x0.4";

            if (currentSensitivity >= 85f) 
            {
                mainColor = Color.red; 
                mainMultStr = "x2";
            }
            else if (currentSensitivity >= 60f) 
            {
                mainColor = new Color(1f, 0.5f, 0f); // Orange
                mainMultStr = "x1.5";
            }
            else if (currentSensitivity >= 35f) 
            {
                mainColor = Color.yellow; 
                mainMultStr = "x1.0";
            }

            if (mainRiskFillImage != null) mainRiskFillImage.color = mainColor;
            
            if (mainRiskMultiplierText != null)
            {
                mainRiskMultiplierText.text = mainMultStr;
                mainRiskMultiplierText.color = mainColor;
            }
        }

        HandleMovementWithSpeedPenalties();

        HandleVibrationNoise();

        if (permanentSemenText != null)
        {
            permanentSemenText.text = $"Total Semen: {totalSemen:F0} ml";
        }

        HandleInteractionDetection();

        if (permanentGoldText != null)
        {
            permanentGoldText.text = $"Gold: {totalGold}";
        }
        ClothingManager cm = GetComponent<ClothingManager>();
        if (cm != null) cm.SyncAccessories();

        UpdateAlertWarningUI();
        UpdateContinuousRumble();
    }

    void HandleInteractionDetection()
    {
        int hitCount = Physics.OverlapSphereNonAlloc(transform.position, 1.6f, interactionColliders, npcLayer);

        for (int i = 0; i < hitCount; i++)
        {
            var hitCollider = interactionColliders[i];
            InteractableNPC npc = hitCollider.GetComponent<InteractableNPC>();
            if (npc == null || !npc.canInteract) continue;

            Vector3 dirToNPC = (npc.transform.position - transform.position).normalized;
            float playerLookAtNPC = Vector3.Dot(transform.forward, dirToNPC);

            Vector3 dirToPlayer = (transform.position - npc.transform.position).normalized;
            float npcLookAtPlayer = Vector3.Dot(npc.transform.forward, dirToPlayer);

            NPCMovement npcAI = hitCollider.GetComponent<NPCMovement>();
            bool isHostileNow = (npcAI != null) ? npcAI.IsHostileToPlayer() : false;
            bool immuneToCatch = isHidden && npcAI != null && !npcAI.IsActivelyTracking();

            bool interactPressed = Input.GetKeyDown(KeyCode.F) || (Gamepad.current != null && Gamepad.current.squareButton.wasPressedThisFrame);
            if (interactPressed)
            {
                if (playerLookAtNPC > 0.5f)
                {
                    if (CheatCodeManager.isInHRoom || SceneManager.GetActiveScene().name == "HRoom")
                    {
                        if (HRoomMenu.Instance != null)
                        {
                            HRoomMenu.Instance.OpenMenu(npc);
                        }
                    }
                    else
                    {
                        if (radialMenu != null && !radialMenu.gameObject.activeSelf)
                        {
                            radialMenu.OpenMenu(npc);
                        }
                    }
                    return;
                }
            }

            bool isFriendlySeduced = (npcAI != null && !isHostileNow);
            bool isActuallyChasing = (npcAI != null && npcAI.IsActivelyTracking());

            Vector3 posA = new Vector3(transform.position.x, 0, transform.position.z);
            Vector3 posB = new Vector3(npc.transform.position.x, 0, npc.transform.position.z);
            float flatDistance = Vector3.Distance(posA, posB);

            bool catchFromChase = isActuallyChasing && (flatDistance <= 1.5f || (postOrgasmVulnerabilityTimer > 0f && flatDistance <= 1.7f));
            bool catchFromBump = !isActuallyChasing && flatDistance <= 1.2f && npcLookAtPlayer > 0.5f;

            if (!immuneToCatch && isHostileNow && !isFriendlySeduced && (catchFromChase || catchFromBump))
            {
                if (isOrgasmStunned) continue;

                if (radialMenu != null && radialMenu.gameObject.activeSelf) radialMenu.CloseMenu();

                if (QuestManager.Instance != null)
                {
                    QuestManager.Instance.ReportProgress(0f, "", currentClothingState, new List<string>(), true);
                }

                if (randomActions != null && randomActions.Count > 0)
                {
                    int randomIndex = Random.Range(0, randomActions.Count);
                    RandomAction selected = randomActions[randomIndex];
                    StartCoroutine(TriggerInteractionFlow(npc, selected.animationName, selected.prefab));
                    break;
                }
            }
        }
    }

    public void StartFurnitureInteraction(GameObject prefab, Transform snapPoint)
    {
        // =========================================================
        // 🌟 The ultimate physical firewall：Forced interception Unity Trigger Bug The ghost triggers it！
        // =========================================================
        if (snapPoint != null)
        {
            // Real-time calculation of the real physical distance of the player to the furniture（Ignore height differences，Only flat distance）
            Vector3 posA = new Vector3(transform.position.x, 0, transform.position.z);
            Vector3 posB = new Vector3(snapPoint.position.x, 0, snapPoint.position.z);
            float realDistance = Vector3.Distance(posA, posB);

            // If the distance exceeds 3 Rice（Which means the player was already transferred），Just kick it out！
            if (realDistance > 3.0f)
            {
                Debug.LogWarning($"<color=yellow>【Defense intercept】Spectacle trigger detected！Player Distance Furniture {realDistance:F1} Rice，Forced to cut off interaction！</color>");
                return; // Direct Abort，Never do the next one H Process
            }
        }

        // Validation pass，Import null No, it's not NPC Participation，snapPoint It's where the furniture is
        StartCoroutine(TriggerInteractionFlow(null, "", prefab, snapPoint));
    }

    IEnumerator TriggerInteractionFlow(InteractableNPC npc, string animName, GameObject targetPrefab, Transform customSnapPoint = null)
    {
        currentHAnimName = animName;

        isDoingH = true;
        isInteracting = true;
        if (npc != null) npc.canInteract = false;

        Animator playerAnim = GetComponent<Animator>();
        if (playerAnim != null)
        {
            playerAnim.SetFloat("Speed", 0f);
        }

        yield return StartCoroutine(fader.FadeIn());

        Renderer[] allRenderers = GetComponentsInChildren<Renderer>();
        foreach (var r in allRenderers)
        {
            r.enabled = false;
        }
        if (npc != null) npc.gameObject.SetActive(false);

        Transform spawnTrans = customSnapPoint != null ? customSnapPoint : npc.transform;
        currentSceneObject = Instantiate(targetPrefab, spawnTrans.position, spawnTrans.rotation);

        if (npc != null)
        {
            Transform dummyNPC = FindDeepChild(currentSceneObject.transform, "DummyNPC");

            if (dummyNPC == null)
            {
                Debug.LogError("❌ DummyNPC missing in prefab!");
            }
            else
            {
                NPCAvatarMap avatarMap = npc.GetComponent<NPCAvatarMap>();

                if (avatarMap == null || avatarMap.nakedPrefab == null)
                {
                    Debug.LogError($"❌ NPCAvatarMap or nakedPrefab missing on {npc.gameObject.name}!");
                }
                else
                {
                    GameObject dynamicNPC = Instantiate(avatarMap.nakedPrefab, dummyNPC.position, dummyNPC.rotation, currentSceneObject.transform);

                    if (dynamicNPC.GetComponent<NPCMovement>()) Destroy(dynamicNPC.GetComponent<NPCMovement>());
                    if (dynamicNPC.GetComponent<UnityEngine.AI.NavMeshAgent>()) Destroy(dynamicNPC.GetComponent<UnityEngine.AI.NavMeshAgent>());
                    if (dynamicNPC.GetComponent<InteractableNPC>()) Destroy(dynamicNPC.GetComponent<InteractableNPC>());
                    if (dynamicNPC.GetComponent<NPCCuller>()) Destroy(dynamicNPC.GetComponent<NPCCuller>());

                    Animator dynamicAnim = dynamicNPC.GetComponent<Animator>();
                    Animator dummyAnim = dummyNPC.GetComponent<Animator>();

                    Transform[] dummyChildren = dummyNPC.GetComponentsInChildren<Transform>(true);
                    foreach (Transform child in dummyChildren)
                    {
                        string objName = child.name.ToLower();
                        if (objName.Contains("h_censorship_ball"))
                        {
                            Transform originalParentBone = child.parent;
                            if (originalParentBone != null)
                            {
                                Transform targetBone = FindDeepChild(dynamicNPC.transform, originalParentBone.name);

                                if (targetBone != null)
                                {
                                    child.SetParent(targetBone, false);
                                }
                                else
                                {
                                    child.SetParent(dynamicNPC.transform, false);
                                }
                            }
                        }
                    }

                    if (dynamicAnim != null && dummyAnim != null)
                    {
                        dynamicAnim.runtimeAnimatorController = dummyAnim.runtimeAnimatorController;
                        if (dummyAnim.avatar != null)
                        {
                            dynamicAnim.runtimeAnimatorController = dummyAnim.runtimeAnimatorController;
                        }
                    }

                    Destroy(dummyNPC.gameObject);
                }
            }
        }

        Animator[] allAnimsInPrefab = currentSceneObject.GetComponentsInChildren<Animator>();
        SimpleBattle battleLogic = currentSceneObject.GetComponentInChildren<SimpleBattle>();

        if (battleLogic != null)
        {
            battleLogic.climaxValue = this.currentSensitivity;
        }

        if (mainBarsPanel != null) mainBarsPanel.SetActive(false);

        ClothingManager playerClothing = GetComponent<ClothingManager>();
        ClothingManager prefabClothing = currentSceneObject.GetComponentInChildren<ClothingManager>();

        if (playerClothing != null && prefabClothing != null)
        {
            GameObject CloneVisualToPrefab(GameObject sourceObj)
            {
                if (sourceObj == null) return null;

                string objName = sourceObj.name.ToLower();
                bool isCensorObj = objName.Contains("censor") || objName.Contains("mosaic") || objName.Contains("h_censorship_ball");

                // 🌟 Core rehabilitation：If it's a Marseille object,，Unconditional cloning（Whether it's hidden or not,）！
                // Only if it's not Marseic（It's like a blindfold）And when it's hidden,，It's not a clone。
                if (!sourceObj.activeSelf && !isCensorObj) return null;

                Transform originalBone = sourceObj.transform.parent;
                if (originalBone == null) return null;

                Transform targetBone = FindDeepChild(prefabClothing.transform, originalBone.name);
                if (targetBone != null)
                {
                    GameObject clone = Instantiate(sourceObj, targetBone);
                    clone.transform.localPosition = sourceObj.transform.localPosition;
                    clone.transform.localRotation = sourceObj.transform.localRotation;
                    clone.transform.localScale = sourceObj.transform.localScale;

                    Renderer[] cloneRenderers = clone.GetComponentsInChildren<Renderer>(true);
                    foreach (var r in cloneRenderers)
                    {
                        if (isCensorObj && UncensorPatchManager.isUncensored)
                        {
                            r.enabled = false;
                        }
                        else
                        {
                            r.enabled = true;
                        }
                    }

                    return clone;
                }
                return null;
            }

            prefabClothing.censorChestLeft = CloneVisualToPrefab(playerClothing.censorChestLeft);
            prefabClothing.censorChestRight = CloneVisualToPrefab(playerClothing.censorChestRight);
            prefabClothing.censorCrotch = CloneVisualToPrefab(playerClothing.censorCrotch);

            prefabClothing.accessoryBlindfold = CloneVisualToPrefab(playerClothing.accessoryBlindfold);
            prefabClothing.accessoryGag = CloneVisualToPrefab(playerClothing.accessoryGag);
            prefabClothing.accessoryCollar = CloneVisualToPrefab(playerClothing.accessoryCollar);

            foreach (ClothingSlot slot in System.Enum.GetValues(typeof(ClothingSlot)))
            {
                bool playerHasIt = playerClothing.IsSlotEquipped(slot);
                prefabClothing.ForceSetClothing(slot, playerHasIt);
            }
        }

        if (battleLogic != null)
        {
            battleLogic.animators = allAnimsInPrefab;
        }

        // =========================================================
        // 🌟 【Final decoded repair】：Clear H Prefabricated and self-carried mosaics！
        // When the prefabricated was first generated，NPC/The environment itself is open by default。
        // Forced scan of what just started H scene，& Synchronize the current decode status！
        // =========================================================
        Renderer[] allPrefabRenderers = currentSceneObject.GetComponentsInChildren<Renderer>(true);
        foreach (Renderer r in allPrefabRenderers)
        {
            string objName = r.gameObject.name.ToLower();
            if (objName.Contains("censor") || objName.Contains("mosaic") || objName.Contains("h_censorship_ball"))
            {
                // If the world is decoded,，We'll have to turn off the rendering here；Otherwise, it's on
                r.enabled = !UncensorPatchManager.isUncensored;
            }
        }

        currentFPVAnchor = FindDeepChild(currentSceneObject.transform, "Anchor_FPV");
        currentTPVAnchor = FindDeepChild(currentSceneObject.transform, "Anchor_TPV");

        CameraSwitcher switcher = GetComponent<CameraSwitcher>();
        if (switcher != null) switcher.enabled = false;
        if (switcher != null)
        {
            this.isFirstPerson = switcher.GetIsFirstPerson();
        }
        else
        {
            isFirstPerson = false;
        }

        UpdateCameraTarget();
        interactionVcam.Priority = 30;

        yield return new WaitForEndOfFrame();

        if (fader != null)
        {
            yield return StartCoroutine(fader.FadeOut());
        }

        if (battleLogic != null)
        {
            while (!battleLogic.isGameOver)
            {
                SyncClimaxAnimation();

                bool switchView = Input.GetKeyDown(KeyCode.V) || (Gamepad.current != null && Gamepad.current.crossButton.wasPressedThisFrame);
                if (switchView)
                {
                    isFirstPerson = !isFirstPerson;
                    if (switcher != null) switcher.SetIsFirstPerson(isFirstPerson);
                    UpdateCameraTarget();
                }
                yield return null;
            }
            SyncClimaxAnimation();
        }

        yield return new WaitForSeconds(3.0f);

        if (fader != null)
        {
            yield return StartCoroutine(fader.FadeIn());
        }

        yield return new WaitForEndOfFrame();

        interactionVcam.Priority = 0;
        interactionVcam.Follow = null;
        interactionVcam.LookAt = null;

        // 🌟 Core rehabilitation：Force renderer to awaken body，But we have to stick to the decoded protocol！
        allRenderers = GetComponentsInChildren<Renderer>(true);
        foreach (var r in allRenderers)
        {
            string objName = r.gameObject.name.ToLower();
            bool isCensorObj = objName.Contains("censor") || objName.Contains("mosaic") || objName.Contains("h_censorship_ball");

            if (isCensorObj && UncensorPatchManager.isUncensored)
            {
                r.enabled = false; // If you go to the code patch,，Hold on to Marseek！
            }
            else
            {
                r.enabled = true;  // Other normal models don't worry
            }
        }

        if (CheatCodeManager.isInHRoom || UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "HRoom")
        {
            if (currentSceneObject != null) Destroy(currentSceneObject);
            if (switcher != null) switcher.enabled = true;

            if (npc != null)
            {
                npc.gameObject.SetActive(true);
                npc.canInteract = true;
            }

            // 3. Force to restore the player 's own rendering status（We'll follow the coded protocol）
            allRenderers = GetComponentsInChildren<Renderer>(true);
            foreach (var r in allRenderers)
            {
                string objName = r.gameObject.name.ToLower();
                if ((objName.Contains("censor") || objName.Contains("mosaic") || objName.Contains("h_censorship_ball")) && UncensorPatchManager.isUncensored)
                {
                    r.enabled = false;
                }
                else
                {
                    r.enabled = true;
                }
            }

            this.currentSensitivity = 0f;

            if (mainBarsPanel != null) mainBarsPanel.SetActive(true);

            yield return new WaitForEndOfFrame();

            if (fader != null) yield return StartCoroutine(fader.FadeOut());

            isDoingH = false;
            isInteracting = false;

            uiCloseProtectionTimer = 0.5f;
        }
        else
        {
            if (battleLogic != null && battleLogic.isVictory)
            {
                isRemoteDeployed = false;
                if (npcHoldingRemote != null) npcHoldingRemote.ShowRemoteIcon(false);
                npcHoldingRemote = null;
                if (activeRemoteObj != null) Destroy(activeRemoteObj);

                if (currentSceneObject != null) Destroy(currentSceneObject);

                if (currentSceneObject != null) Destroy(currentSceneObject);
                if (npc != null) HandleNPCDispose(npc);

                if (playerClothing != null)
                {
                    foreach (ClothingSlot slot in System.Enum.GetValues(typeof(ClothingSlot)))
                    {
                        playerClothing.ForceSetClothing(slot, false);
                    }

                    hasTop = false;
                    hasSkirt = false;
                    hasUnderwearTop = false;
                    hasUnderwearBottom = false;
                    UpdateClothingState(false, false, false, false);
                }

                if (DungeonManager.Instance != null && DungeonManager.Instance.isPlayerInDungeon)
                {
                    DungeonManager.Instance.AddClimax(this);
                }
                else
                {
                    if (dungeonSpawnPoint != null)
                    {
                        if (controller != null) controller.enabled = false;
                        transform.position = dungeonSpawnPoint.position;
                        transform.rotation = dungeonSpawnPoint.rotation;
                        if (controller != null) controller.enabled = true;
                    }
                    if (DungeonManager.Instance != null) DungeonManager.Instance.EnterDungeon();
                }

                yield return new WaitForSeconds(0.5f);

                if (fader != null) yield return StartCoroutine(fader.FadeOut());
                if (switcher != null) switcher.enabled = true;

                this.currentSensitivity = 30f;
                if (mainBarsPanel != null) mainBarsPanel.SetActive(true);

                isDoingH = false;
                isInteracting = false;
            }
            else
            {
                if (isRemoteDeployed && npcHoldingRemote != null && npc != null)
                {
                    if (npcHoldingRemote.gameObject == npc.gameObject)
                    {
                        npcHoldingRemote.ShowRemoteIcon(false); // Turn off the icon on his head
                        isRemoteDeployed = false; // Reset remote control status
                        npcHoldingRemote = null;
                        if (activeRemoteObj != null) Destroy(activeRemoteObj);
                        Debug.Log("<color=green>【Return to the owner】I got the remote back from the dry-dried bastard！</color>");
                    }
                }

                if (battleLogic != null) this.currentSensitivity = battleLogic.climaxValue;
                if (mainBarsPanel != null) mainBarsPanel.SetActive(true);

                float rewardAmount = battleLogic != null ? battleLogic.earnedReward : 0f;

                if (QuestManager.Instance != null && rewardAmount > 0)
                {
                    // 1. Get all the prop names that the player is wearing right now
                    List<string> currentEquipped = new List<string>();
                    if (InventoryManager.Instance != null && InventoryManager.Instance.equippedItems != null)
                    {
                        foreach (var item in InventoryManager.Instance.equippedItems)
                        {
                            if (item != null) currentEquipped.Add(item.itemName);
                        }
                    }

                    // 2. Directly uses interactive input standards animName，Discard the bottom of the grab clip.name It's a mistake
                    string finalPoseName = string.IsNullOrEmpty(animName) ? "Unknown" : animName;

                    // 3. Report the most authentic data（Include real collections、Standard Action Name、Clothes status、A real list of your equipment）
                    QuestManager.Instance.ReportProgress(rewardAmount, finalPoseName, currentClothingState, currentEquipped, false);
                }

                if (currentSceneObject != null) Destroy(currentSceneObject);
                if (npc != null) HandleNPCDispose(npc);
                if (switcher != null) switcher.enabled = true;
                yield return new WaitForEndOfFrame();

                if (fader != null) yield return StartCoroutine(fader.FadeOut());

                yield return StartCoroutine(AnimateSemenRewardFlow(rewardAmount));
                isDoingH = false;
                isInteracting = false;
            }
        }
    }

    void UpdateCameraTarget()
    {
        Transform targetAnchor = isFirstPerson ? currentFPVAnchor : currentTPVAnchor;

        if (targetAnchor != null && interactionVcam != null)
        {
            interactionVcam.Follow = targetAnchor;
            interactionVcam.LookAt = targetAnchor;
        }
    }

    Transform FindDeepChild(Transform aParent, string aName)
    {
        Queue<Transform> queue = new Queue<Transform>();
        queue.Enqueue(aParent);
        while (queue.Count > 0)
        {
            var c = queue.Dequeue();
            if (c.name == aName) return c;
            foreach (Transform t in c) queue.Enqueue(t);
        }
        return null;
    }

    void SyncClimaxAnimation()
    {
        SimpleBattle currentBattle = isInteracting ? currentSceneObject.GetComponentInChildren<SimpleBattle>() : sexScript;
        Animator[] targetAnims = isInteracting ? currentSceneObject.GetComponentsInChildren<Animator>() : new Animator[] { anim };

        if (currentBattle != null && targetAnims != null)
        {
            foreach (var a in targetAnims)
            {
                if (a == null || !a.gameObject.activeInHierarchy || a.runtimeAnimatorController == null) continue;

                if (!currentBattle.isGameOver)
                {
                    // ==========================================
                    // 👇 🌟 Visual untie：Remove【Hazard】and【Victory progress】Maximum！
                    // I don't care if you're being squeezed（The victory is almost full），It's still falling apart（The danger is almost full），
                    // Animation becomes very, very crazy！I'm not going to wear a hand！
                    // ==========================================
                    float visualIntensity = Mathf.Max(currentBattle.climaxValue, currentBattle.winProgress);
                    a.SetFloat("Climax", visualIntensity);
                    a.SetBool("Win", false);
                }
                else
                {
                    if (currentBattle.winProgress >= 100)
                    {
                        a.SetBool("Win", true);
                        a.SetFloat("Climax", 0f);
                    }
                    else
                    {
                        a.SetBool("Win", false);
                        a.SetFloat("Climax", 100f);
                    }
                }
            }
        }
    }

    public void StartInteraction(InteractableNPC npc, string animName, GameObject prefab)
    {
        StartCoroutine(TriggerInteractionFlow(npc, animName, prefab));
    }

    void LateUpdate()
    {
        bool isRadialMenuOpen = (radialMenu != null && radialMenu.gameObject.activeSelf);
        if (isInteracting && !isRadialMenuOpen) return;

        float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngleY, ref turnSmoothVelocity, 0.03f);
        transform.rotation = Quaternion.Euler(0f, angle, 0f);
    }

    public static float totalSemen
    {
        get { return _totalSemen; }
        set
        {
            _totalSemen = Mathf.Clamp(value, 0f, maxTotalSemen);
        }
    }

    IEnumerator AnimateSemenRewardFlow(float rewardAmount)
    {
        if (rewardAmount <= 0) yield break;

        if (rewardPopupGo != null) rewardPopupGo.SetActive(true);
        if (rewardPopupText != null) rewardPopupText.text = $"+{rewardAmount:F0} ml";

        float startValue = totalSemen;
        float targetValue = startValue + rewardAmount;
        float elapsed = 0f;

        while (elapsed < rollDuration)
        {
            elapsed += Time.deltaTime;
            float progress = elapsed / rollDuration;

            totalSemen = Mathf.Lerp(startValue, targetValue, progress);

            if (permanentSemenText != null)
            {
                permanentSemenText.text = $"Total Semen: {totalSemen:F0} ml";
            }

            yield return null;
        }

        totalSemen = targetValue;
        if (permanentSemenText != null)
        {
            permanentSemenText.text = $"Total Semen: {totalSemen:F0} ml";
        }

        yield return new WaitForSeconds(1.2f);
        if (rewardPopupGo != null) rewardPopupGo.SetActive(false);
    }

    public void UpdateClothingState(bool hasTop, bool hasUnderwear, bool hasSkirt, bool hasPanties)
    {
        if (!hasTop && !hasSkirt && !hasUnderwear && !hasPanties)
        {
            currentClothingState = ClothingState.FullyNaked;
        }
        else if (!hasTop && !hasSkirt)
        {
            currentClothingState = ClothingState.HalfNaked;
        }
        else
        {
            currentClothingState = ClothingState.Dressed;
        }
    }

    public void SetUIMode(bool isUIOpen)
    {
        isInteracting = isUIOpen || isDoingH;

        if (isUIOpen)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            if (radialMenu != null && radialMenu.gameObject.activeSelf)
                Time.timeScale = 0.2f;
            else
                Time.timeScale = 0f;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            Time.timeScale = 1f;

            uiCloseProtectionTimer = 0.3f;
        }
    }

    [Header("--- 💖 Sensitivity System ---")]
    [Range(0, 100)] public float currentSensitivity = 0f;
    public bool isOrgasmStunned = false;
    private float rotorTimer = 5f;

    private void HandleSensitivityAndRotor()
    {
        bool isSuppressing = Input.GetKey(KeyCode.Space) || (Gamepad.current != null && Gamepad.current.rightShoulder.isPressed);
        if (isSuppressing)
        {
            currentSensitivity -= 15f * Time.deltaTime;
            currentSensitivity = Mathf.Clamp(currentSensitivity, 0f, 100f);
        }

        if (InventoryManager.Instance == null) return;

        // 🌟 Smart Merge：Get handle input
        float gamepadH = Gamepad.current != null ? Gamepad.current.leftStick.ReadValue().x : 0f;
        float gamepadV = Gamepad.current != null ? Gamepad.current.leftStick.ReadValue().y : 0f;

        // 🌟 If the handle is pushed,（More than dead），Use the handle，Otherwise, read the keyboard seamlessly WASD
        float h = Mathf.Abs(gamepadH) > 0.1f ? gamepadH : Input.GetAxisRaw("Horizontal");
        float v = Mathf.Abs(gamepadV) > 0.1f ? gamepadV : Input.GetAxisRaw("Vertical");
        bool isMoving = (new Vector3(h, 0f, v).sqrMagnitude >= 0.01f);

        float speedMult = InventoryManager.Instance.totalMoveSpeedMultiplier;
        bool canSprint = (speedMult > 0.4f) && !isSuppressing;
        // 🌟 Smart Merge：Just press the keyboard Shift，Or the handle's running open，They're all running！
        bool isSprintingInput = Input.GetKey(KeyCode.LeftShift) || (Gamepad.current != null && isSprintToggled);
        bool isSprinting = isMoving && isSprintingInput && canSprint;

        float sprintMultiplierBonus = 0f;

        if (isSprinting)
        {
            string[] targetIds = { "1", "6", "7", "8", "21", "23" };
            foreach (var item in InventoryManager.Instance.equippedItems)
            {
                if (item != null && System.Array.IndexOf(targetIds, item.itemId) >= 0)
                {
                    sprintMultiplierBonus += 0.05f;
                }
            }
        }

        float finalMultiplier = InventoryManager.Instance.totalSensitivityGainMultiplier + sprintMultiplierBonus;

        float passiveGain = InventoryManager.Instance.totalPassiveSensitivityGain;

        if (passiveGain > 0 && !isSuppressing)
        {
            float gainPerSecond = passiveGain / 5f;
            AddSensitivity(gainPerSecond * finalMultiplier * Time.deltaTime);
        }

        if (InventoryManager.Instance.hasRandomRotor)
        {
            rotorTimer -= Time.deltaTime;
            if (rotorTimer <= 0f)
            {
                rotorTimer = UnityEngine.Random.Range(3f, 10f);
                float randomGain = UnityEngine.Random.Range(10f, 20f);
                float finalGain = randomGain * finalMultiplier;
                AddSensitivity(finalGain);

                float randomLow = UnityEngine.Random.Range(0.1f, 0.4f);
                float randomHigh = UnityEngine.Random.Range(0.4f, 1.0f);
                float randomDuration = UnityEngine.Random.Range(1.0f, 2.5f);

                TriggerRumble(randomLow, randomHigh, randomDuration);
            }
        }

        if (currentSensitivity >= 100f && !isOrgasmStunned)
        {
            currentSensitivity = 100f;
            StartCoroutine(TriggerOnTheSpotOrgasm());
        }
    }

    public void AddSensitivity(float value)
    {
        if (value <= 0 || isOrgasmStunned) return;

        currentSensitivity = Mathf.Clamp(currentSensitivity + value, 0f, 100f);
    }

    private IEnumerator TriggerOnTheSpotOrgasm()
    {
        isOrgasmStunned = true;
        climaxCount++;

        TriggerRumble(1.0f, 1.0f, 5.0f);

        if (anim != null) anim.SetTrigger("OrgasmSpasm");

        AlertNPCsOnOrgasm();

        if (interactionVcam != null)
        {
            Transform fpvTarget = FindDeepChild(transform, "FPV_object");

            if (fpvTarget != null)
            {
                interactionVcam.Follow = fpvTarget;
                interactionVcam.LookAt = fpvTarget;
                interactionVcam.Priority = 35;
            }
        }

        yield return new WaitForSeconds(5.0f);

        if (interactionVcam != null)
        {
            interactionVcam.Priority = 0;
            interactionVcam.Follow = null;
            interactionVcam.LookAt = null;
        }

        currentSensitivity = 0f;
        isOrgasmStunned = false;
        postOrgasmVulnerabilityTimer = 3.0f;
    }

    private void HandleMovementWithSpeedPenalties()
    {
        // 🎮 Compatible Left Rock
        float gamepadH = Gamepad.current != null ? Gamepad.current.leftStick.ReadValue().x : 0f;
        float gamepadV = Gamepad.current != null ? Gamepad.current.leftStick.ReadValue().y : 0f;

        float horizontal = Mathf.Abs(gamepadH) > 0.1f ? gamepadH : Input.GetAxisRaw("Horizontal");
        float vertical = Mathf.Abs(gamepadV) > 0.1f ? gamepadV : Input.GetAxisRaw("Vertical");
        Vector3 direction = new Vector3(horizontal, 0f, vertical).normalized;

        float speedMult = (InventoryManager.Instance != null) ? InventoryManager.Instance.totalMoveSpeedMultiplier : 1.0f;

        // 🎮 Repression and running decisions
        bool isSuppressing = Input.GetKey(KeyCode.Space) || (Gamepad.current != null && Gamepad.current.rightShoulder.isPressed);
        bool isSprintingInput = Input.GetKey(KeyCode.LeftShift) || (Gamepad.current != null && isSprintToggled);
        
        // 🌟 Core intercept：Just get down，No triggers are allowed Sprint！
        bool canSprint = (speedMult > 0.4f) && !isSuppressing && !isCrouching; 
        bool isSprinting = isSprintingInput && canSprint;

        float baseSpeed = walkSpeed;
        float finalSpeed = 0f;

        if (isCrouching)
        {
            // 🌟 Lock it down：When you get down, you ignore all the equipment，Ignore keys，It's locked to death 1.5 The speed of the climb！
            finalSpeed = crawlSpeed; 
        }
        else
        {
            // Stand by：Normal calculation of walking/Run，And we'll add it to the equipment
            baseSpeed = isSprinting ? sprintSpeed : walkSpeed;
            finalSpeed = baseSpeed * speedMult;
        }

        // Apply Gravity
        if (controller.isGrounded && velocity.y < 0) velocity.y = -2f;
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        // ==========================================
        // 👇 🌟 Core rehabilitation：Restoring the global logic of the first and third person
        // ==========================================
        if (isFirstPerson)
        {
            // First：Follow the camera completely，Press the left and right keys to move (Strafe)
            targetAngleY = Camera.main.transform.eulerAngles.y;
            Vector3 move = transform.right * horizontal + transform.forward * vertical;
            controller.Move(move.normalized * finalSpeed * Time.deltaTime);
        }
        else
        {
            // Third：According to the roller/The key's going in the direction
            if (direction.magnitude >= 0.1f)
            {
                // 🌟 Rehabilitation：It's for the whole world targetAngleY Granted，Here you go LateUpdate It's a swirl！
                targetAngleY = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + Camera.main.transform.eulerAngles.y;
                Vector3 moveDir = Quaternion.Euler(0f, targetAngleY, 0f) * Vector3.forward;
                controller.Move(moveDir.normalized * finalSpeed * Time.deltaTime);
            }
        }

        // Pass to Animator
        if (anim != null)
        {
            float animSpeedValue = 0f;
            if (direction.magnitude >= 0.1f)
            {
                if (isCrouching) animSpeedValue = 1.5f; 
                else animSpeedValue = isSprinting ? 1f : 0.5f;
            }
            
            anim.SetFloat("Speed", animSpeedValue, 0.1f, Time.deltaTime);
            anim.SetBool("IsCrouching", isCrouching);
        }
    }

    private void HandleVibrationNoise()
    {
        if (InventoryManager.Instance == null) return;

        float radius = InventoryManager.Instance.maxVibrationNoiseRadius;
        if (radius <= 0f) return;

        int hitCount = Physics.OverlapSphereNonAlloc(transform.position, radius, noiseColliders, npcLayer);
        for (int i = 0; i < hitCount; i++)
        {
            var hit = noiseColliders[i];
            NPCMovement npcAI = hit.GetComponent<NPCMovement>();
            if (npcAI != null && !npcAI.IsHostileToPlayer())
            {
                npcAI.OnHearNoise(transform.position);
            }
        }
    }

    public void RestoreAllClothing()
    {
        ClothingManager clothingManager = GetComponent<ClothingManager>();
        if (clothingManager != null)
        {
            foreach (ClothingSlot slot in System.Enum.GetValues(typeof(ClothingSlot)))
            {
                clothingManager.ForceSetClothing(slot, true);
            }

            hasTop = true;
            hasSkirt = true;
            hasUnderwearTop = true;
            hasUnderwearBottom = true;

            UpdateClothingState(true, true, true, true);
        }
    }

    private void HandleNPCDispose(InteractableNPC npcToDispose)
    {
        if (npcToDispose == null) return;

        NPCMovement ai = npcToDispose.GetComponent<NPCMovement>();

        if (ai != null && ai.isStationary)
        {
            StartCoroutine(RespawnStationaryNPC(npcToDispose, 60f));
        }
        else
        {
            Destroy(npcToDispose.gameObject);
        }
    }

    private IEnumerator RespawnStationaryNPC(InteractableNPC npcToRespawn, float delay)
    {
        npcToRespawn.gameObject.SetActive(false);

        yield return new WaitForSeconds(delay);

        if (npcToRespawn != null)
        {
            npcToRespawn.gameObject.SetActive(true);

            NPCMovement ai = npcToRespawn.GetComponent<NPCMovement>();
            if (ai != null) ai.ResetToHome();

            npcToRespawn.canInteract = true;
        }
    }

    public void TriggerRumble(float lowFrequency, float highFrequency, float duration)
    {
        if (Gamepad.current != null)
        {
            burstRumbleTimer = duration;
            Gamepad.current.SetMotorSpeeds(lowFrequency, highFrequency);
        }
    }

    private void UpdateContinuousRumble()
    {
        if (Gamepad.current == null) return;

        if (burstRumbleTimer > 0f)
        {
            burstRumbleTimer -= Time.unscaledDeltaTime;
            if (burstRumbleTimer <= 0f)
            {
                Gamepad.current.SetMotorSpeeds(0f, 0f);
            }
            return;
        }

        float targetLow = 0f;
        float targetHigh = 0f;

        if (isDoingH && currentSceneObject != null)
        {
            SimpleBattle battle = currentSceneObject.GetComponentInChildren<SimpleBattle>();
            if (battle != null)
            {
                float currentHProgress = battle.climaxValue;

                float pulseInterval = Mathf.Lerp(0.6f, 0.08f, currentHProgress / 100f);

                hPulseTimer -= Time.unscaledDeltaTime;
                if (hPulseTimer <= 0f)
                {
                    hPulseTimer = pulseInterval;

                    float rumbleIntensity = Mathf.Lerp(0.2f, 0.8f, currentHProgress / 100f);
                    if (battle.isPunishmentMode) rumbleIntensity *= 0.4f;

                    // ==========================================
                    // 👇 🌟 Core Diversion：Special introspective vibrations against unilateral actions
                    // ==========================================
                    if (!string.IsNullOrEmpty(currentHAnimName) && currentHAnimName.Contains("BackhandJob"))
                    {
                        // 🌟 BackhandJob Exclusive：Put all vibrating power on the handle left. Side（Low-frequency motor，It's boring），Right（HF motor）Mute！
                        TriggerRumble(rumbleIntensity, 0f, 0.08f);
                    }
                    else
                    {
                        // Normal Actions：Default Mixed Bilateral Vibration (Left Low Frequency Bottom 0.5Double，Right high frequency)
                        TriggerRumble(rumbleIntensity * 0.5f, rumbleIntensity, 0.08f);
                    }
                    return;
                }
            }
        }
        else
        {
            if (InventoryManager.Instance != null)
            {
                bool hasItem6 = false;
                bool hasItem7 = false;
                bool hasItem23 = false;

                foreach (var item in InventoryManager.Instance.equippedItems)
                {
                    if (item != null)
                    {
                        if (item.itemId == "6") hasItem6 = true;
                        if (item.itemId == "7") hasItem7 = true;
                        if (item.itemId == "23") hasItem23 = true;
                    }
                }

                if (hasItem23)
                {
                    targetLow = 0.1f;
                    targetHigh = 0.15f;
                }
                else if (hasItem6)
                {
                    float pulse = Mathf.Sin(Time.unscaledTime * 5f);
                    if (pulse > 0)
                    {
                        targetLow = 0.1f * pulse;
                        targetHigh = 0.15f * pulse;
                    }
                    else
                    {
                        targetLow = 0f;
                        targetHigh = 0f;
                    }
                }
                else if (hasItem7)
                {
                    if (Random.value > 0.95f)
                    {
                        float randomIdleLow = Random.Range(0.05f, 0.25f);
                        float randomIdleHigh = Random.Range(0.1f, 0.5f);
                        float randomIdleDuration = Random.Range(0.15f, 0.5f);

                        TriggerRumble(randomIdleLow, randomIdleHigh, randomIdleDuration);
                    }
                }
            }
        }
        Gamepad.current.SetMotorSpeeds(targetLow, targetHigh);
    }

    private IEnumerator RumbleCoroutine(float low, float high, float duration)
    {
        Gamepad.current.SetMotorSpeeds(low, high);
        yield return new WaitForSecondsRealtime(duration);
        if (Gamepad.current != null)
        {
            Gamepad.current.SetMotorSpeeds(0f, 0f);
        }
    }

    void OnDisable()
    {
        if (Gamepad.current != null)
        {
            Gamepad.current.SetMotorSpeeds(0f, 0f);
        }
    }

    private void SimulateUIClick()
    {
        try
        {
            if (EventSystem.current == null || Mouse.current == null) return;

            PointerEventData pointerData = new PointerEventData(EventSystem.current)
            {
                position = Mouse.current.position.ReadValue()
            };

            if (Time.unscaledTime - lastSquareClickTime < 0.3f)
            {
                pointerData.clickCount = 2;
            }
            else
            {
                pointerData.clickCount = 1;
            }
            lastSquareClickTime = Time.unscaledTime;

            List<RaycastResult> results = new List<RaycastResult>();
            EventSystem.current.RaycastAll(pointerData, results);

            if (results == null || results.Count == 0) return;

            GameObject target = results[0].gameObject;
            if (target == null) return;

            GameObject clickHandler = ExecuteEvents.GetEventHandler<IPointerClickHandler>(target);

            if (clickHandler != null)
            {
                ExecuteEvents.Execute(clickHandler, pointerData, ExecuteEvents.pointerClickHandler);

                TMP_InputField inputField = clickHandler.GetComponent<TMP_InputField>();
                if (inputField != null && VirtualNumberPad.Instance != null)
                {
                    VirtualNumberPad.Instance.OpenKeypad(inputField);
                }
            }
        }
        catch (System.Exception e)
        {
            Debug.LogWarning($"<color=yellow>Handled UI interaction exception gracefully: {e.Message}</color>");
        }
    }


    private void SimulateUIScroll(float scrollValue)
    {
        if (EventSystem.current == null) return;

        PointerEventData pointerData = new PointerEventData(EventSystem.current)
        {
            position = Mouse.current.position.ReadValue(),
            scrollDelta = new Vector2(0f, scrollValue * virtualScrollSpeed)
        };

        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(pointerData, results);

        if (results.Count > 0)
        {
            GameObject target = results[0].gameObject;
            GameObject scrollHandler = ExecuteEvents.GetEventHandler<IScrollHandler>(target);

            if (scrollHandler != null)
            {
                ExecuteEvents.Execute(scrollHandler, pointerData, ExecuteEvents.scrollHandler);
            }
        }
    }

    private void ExecuteShortL1Press()
    {
        ClothingManager cm = GetComponent<ClothingManager>();
        if (cm == null) return;

        if (currentClothingState == ClothingState.HalfNaked)
        {
            RestoreAllClothing();
        }
        else
        {
            cm.ForceSetClothing(ClothingSlot.Top, false);
            cm.ForceSetClothing(ClothingSlot.Skirt, false);
            cm.ForceSetClothing(ClothingSlot.Underwear, true);
            cm.ForceSetClothing(ClothingSlot.Panties, true);
            UpdateClothingState(false, true, false, true);
        }
    }

    private void ExecuteLongL1Press()
    {
        ClothingManager cm = GetComponent<ClothingManager>();
        if (cm == null) return;

        if (currentClothingState == ClothingState.FullyNaked)
        {
            RestoreAllClothing();
        }
        else
        {
            cm.ForceSetClothing(ClothingSlot.Top, false);
            cm.ForceSetClothing(ClothingSlot.Skirt, false);
            cm.ForceSetClothing(ClothingSlot.Underwear, false);
            cm.ForceSetClothing(ClothingSlot.Panties, false);
            UpdateClothingState(false, false, false, false);
        }
    }

    private void AlertNPCsOnOrgasm()
    {
        float alertRadius = 5f;
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, alertRadius, npcLayer);
        foreach (var hitCollider in hitColliders)
        {
            NPCMovement npcAI = hitCollider.GetComponent<NPCMovement>();
            if (npcAI != null && npcAI.gameObject.activeInHierarchy)
            {
                npcAI.OnWitnessPlayerOrgasm(this.transform);
            }
        }
    }

    private void UpdateAlertWarningUI()
    {
        if (alertWarningText == null) return;

        if (InventoryManager.Instance != null && InventoryManager.Instance.HasSpecialEffect(ItemSpecialEffect.ReducePlayerVision))
        {
            alertWarningText.text = "";
            return;
        }

        int hitCount = Physics.OverlapSphereNonAlloc(transform.position, 20f, alertColliders, npcLayer);

        bool isHunted = false;
        bool isStalked = false;
        bool isSpotted = false;

        for (int i = 0; i < hitCount; i++)
        {
            NPCMovement npc = alertColliders[i].GetComponent<NPCMovement>();
            if (npc != null && npc.gameObject.activeInHierarchy)
            {
                if (npc.IsActivelyTracking() && npc.IsHostileToPlayer()) isHunted = true;
                else if (npc.IsActivelyTracking() && !npc.IsHostileToPlayer()) isStalked = true;
                else if (npc.currentAlertTime > 0) isSpotted = true;
            }
        }

        if (isHunted)
            alertWarningText.text = "<color=red>[Hunted]</color>";
        else if (isStalked)
            alertWarningText.text = "<color=#FF69B4>[Stalking]</color>";
        else if (isSpotted)
            alertWarningText.text = "<color=yellow>[Spotted]</color>";
        else
            alertWarningText.text = "";
    }

    // ==========================================
    // 🌟 Add：After the victory, we automatically take back the jumper！
    // ==========================================
    public void ReclaimRemoteOnVictory()
    {
        // Only if the remote is really out there，And by someone NPC When I took it，It's the only way to trigger recovery
        if (isRemoteDeployed && npcHoldingRemote != null)
        {
            // Turn off the jumper's head UI
            npcHoldingRemote.ShowRemoteIcon(false);

            // Reset remote control status of players completely
            isRemoteDeployed = false;
            npcHoldingRemote = null;

            // Physical models on the ground destroyed（If it's still there）
            if (activeRemoteObj != null)
            {
                Destroy(activeRemoteObj);
            }

            Debug.Log("<color=green>【Revenge recovery】It worked，The jumper was recovered from the enemy！</color>");
        }
    }
}