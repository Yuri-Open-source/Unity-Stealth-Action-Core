using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;
using System.Collections;

public class NPCMovement : MonoBehaviour
{
    [Header("--- 👥 Camp Settings ---")]
    [Tooltip("Picked as the default Red Patrol；Uncheck is friendly/The passersbyNPC（Could be seduced）")]
    public bool isHostile = true;
    private bool isDynamicHostile = false;
    [HideInInspector] public bool isSeduced = false;

    [Header("--- Move Settings ---")]
    public bool isStationary = false;
    public float walkSpeed = 1.5f;
    public float runSpeed = 4f;
    public float detectionRange = 8f;
    public float wanderRadius = 10f;
    public float wanderTimer = 5f;

    [Header("--- Entries and alerts ---")]
    public float alertThreshold = 3f;
    public float currentAlertTime = 0f; // 👈 From private For public
    [HideInInspector] public bool isChasing = false;
    private float lastNoiseTime = -10f; 

    [Header("--- UI Settings ---")]
    public Slider alertSlider;
    public GameObject alertCanvas;

    [Header("--- FOV Settings ---")]
    public float viewAngle = 90f;
    public float viewDistance = 10f;

    [Header("--- 😵‍💫 Special Control Status ---")]
    public bool isStunned = false;
    private float stunTimer = 0f;
    private bool isDrugForcedFollow = false;

    [Header("--- Area limitations (Electronic foot shackles) ---")]
    public float roamRadius = 8f;
    [HideInInspector] public Vector3 homePoint;

    [Header("--- 📳 Remote control interaction ---")]
    public GameObject remoteUI_Icon; // NPC Top of the head means“With the remote”Yes UI Nodes
    private VibratorRemote targetRemote = null; // Remote control under investigation
    private bool isInvestigatingRemote = false; // Is it in investigation mode?

    private NavMeshAgent agent;
    private float timer;
    private Animator anim;
    private InteractableNPC info;
    private Transform player;

    void Start()
    {
        homePoint = transform.position;
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();
        info = GetComponent<InteractableNPC>();

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) player = playerObj.transform;

        if (alertSlider != null) alertSlider.maxValue = alertThreshold;
        if (alertCanvas != null) alertCanvas.SetActive(false);

        timer = wanderTimer;
    }

    void Update()
    {
        if (info != null && !info.canInteract)
        {
            agent.isStopped = true;
            if (anim != null) anim.SetFloat("Speed", 0f);
            if (alertCanvas != null) alertCanvas.SetActive(false);
            return;
        }

        agent.isStopped = false;
        HandleAIBehavior();

        if (anim != null)
        {
            anim.SetFloat("Speed", agent.velocity.magnitude, 0.1f, Time.deltaTime);
        }

        if (alertCanvas != null && alertCanvas.activeSelf)
        {
            alertCanvas.transform.LookAt(alertCanvas.transform.position + Camera.main.transform.forward);
        }
        if (remoteUI_Icon != null && remoteUI_Icon.activeSelf)
        {
            remoteUI_Icon.transform.LookAt(remoteUI_Icon.transform.position + Camera.main.transform.forward);
        }
    }

    public bool IsActivelyTracking()
    {
        return isChasing || isSeduced || isDrugForcedFollow;
    }

    public bool IsHostileToPlayer()
    {
        // 🌟 Check if the player is wearing it“The whole thing is provoking”Equipment
        bool globalEnrage = (InventoryManager.Instance != null && InventoryManager.Instance.HasSpecialEffect(ItemSpecialEffect.EnrageAllNPCs));
        
        return isHostile || isDynamicHostile || globalEnrage;
    }

    // 🌟 Number of vibrating acoustic props on the player (Props6、7、23)
    private int GetNoiseItemCount()
    {
        int count = 0;
        if (InventoryManager.Instance != null && InventoryManager.Instance.equippedItems != null)
        {
            foreach (var item in InventoryManager.Instance.equippedItems)
            {
                if (item != null && (item.itemId == "6" || item.itemId == "7" || item.itemId == "23"))
                {
                    count++;
                }
            }
        }
        return count;
    }

    void HandleAIBehavior()
    {
        float distanceToPlayer = player != null ? Vector3.Distance(transform.position, player.position) : float.MaxValue;

        if (isInvestigatingRemote && targetRemote != null)
        {
            float distToRemote = Vector3.Distance(transform.position, targetRemote.transform.position);
            
            if (distToRemote <= 1.5f)
            {
                agent.isStopped = true; // Go to the remote and stop watching
                
                // Watch the remote，Vigilance is rising
                currentAlertTime += Time.deltaTime * 0.8f; 
                if (alertSlider != null) alertSlider.value = currentAlertTime;

                // When the alerts rise to 50% Time，Pick up the remote！
                if (currentAlertTime >= (alertThreshold * 0.5f))
                {
                    targetRemote.PickUpByNPC(this);
                    isInvestigatingRemote = false;
                    targetRemote = null;
                    
                    // I'll pick it up and resume my routine patrols，But with the remote，It keeps giving the player pleasure
                    agent.ResetPath(); 
                }
            }
            return; // Intercept all follow-up search logic，Focus on the remote
        }

        bool globalFreeze = (InventoryManager.Instance != null) &&
                             InventoryManager.Instance.HasSpecialEffect(ItemSpecialEffect.FreezeNearbyNPCs) &&
                             distanceToPlayer <= 15f;

        if (isStunned || globalFreeze)
        {
            if (stunTimer > 0) stunTimer -= Time.deltaTime;
            else if (!globalFreeze) isStunned = false;

            agent.isStopped = true;
            if (anim != null) anim.SetFloat("Speed", 0f);
            return;
        }

        bool globalCharm = (InventoryManager.Instance != null) &&
                            InventoryManager.Instance.HasSpecialEffect(ItemSpecialEffect.ForceNPCFollow) &&
                            distanceToPlayer <= 3f;

        bool forceFollow = isDrugForcedFollow || globalCharm;

        if (forceFollow)
        {
            agent.isStopped = false;
            agent.speed = walkSpeed * 1.2f;
            agent.stoppingDistance = 1.2f; 
            agent.SetDestination(player.position);

            if (alertCanvas != null) alertCanvas.SetActive(true);
            if (alertSlider != null) alertSlider.value = alertThreshold;
            return;
        }

        PlayerController.ClothingState clothing = PlayerController.ClothingState.Dressed;
        PlayerController playerCtrl = null;

        if (player != null)
        {
            playerCtrl = player.GetComponent<PlayerController>();
            if (playerCtrl != null) clothing = playerCtrl.currentClothingState;
        }

        bool canSeePlayer = CheckLineOfSight();
        bool isHearingNoise = (Time.time - lastNoiseTime < 0.2f); 

        // 🌟 Final restoration：Absolutely not isInteracting Guess！
        // Direct Read PlayerController Lee isDoingH，To determine exactly whether the player is having sex！
        bool isHavingSex = (playerCtrl != null && playerCtrl.isDoingH);

        if (canSeePlayer && isHavingSex)
        {
            agent.isStopped = true;

            Vector3 directionToPlayer = (player.position - transform.position).normalized;
            Quaternion targetRotation = Quaternion.LookRotation(new Vector3(directionToPlayer.x, 0, directionToPlayer.z));
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 5f);

            if (alertCanvas != null) alertCanvas.SetActive(true);
            float detectionMult = (InventoryManager.Instance != null) ? InventoryManager.Instance.totalEnemyDetectionSpeedMultiplier : 1.0f;

            // Watch people do things，Vigilance is rising faster
            currentAlertTime += Time.deltaTime * detectionMult * 1.0f;
            currentAlertTime = Mathf.Min(currentAlertTime, alertThreshold);
            if (alertSlider != null) alertSlider.value = currentAlertTime;

            if (!isHostile) isDynamicHostile = true;

            return;
        }

        // 🌟 Modify：Only when you see them naked。
        // You can't write in here else Force Changeback false！It's because orgasms and derangements also provoke temporary hostility！
        if (!isHostile)
        {
            if (canSeePlayer && clothing == PlayerController.ClothingState.FullyNaked)
            {
                isDynamicHostile = true;
            }
        }

        // 🌟 Test the whole picture for anger Buff
        bool globalEnrage = (InventoryManager.Instance != null && InventoryManager.Instance.HasSpecialEffect(ItemSpecialEffect.EnrageAllNPCs));

        // If the default is a red name、Or a temporary red name、Or the player's got an irritating device，It's all hostile logic！
        if (isHostile || isDynamicHostile || globalEnrage)
        {
            HandleHostileLogic(canSeePlayer, isHearingNoise, clothing);
        }
        else
        {
            HandleFriendlyLogic(canSeePlayer, isHearingNoise, clothing);
        }
    }

    bool CheckLineOfSight()
    {
        if (player == null) return false;

        // 🌟 Core error protection：If you just turned off your backpack,/Shop UI，0.3within seconds NPC Force disregard for players！
        if (PlayerController.uiCloseProtectionTimer > 0f) return false;

        PlayerController playerCtrl = player.GetComponent<PlayerController>();

        if (playerCtrl != null && playerCtrl.isHidden)
        {
            if (!IsActivelyTracking()) return false;
        }

        float distance = Vector3.Distance(transform.position, player.position);
        if (distance > detectionRange) return false;

        bool isHavingSex = (playerCtrl != null && playerCtrl.isInteracting);

        Vector3 directionToPlayer = (player.position - transform.position).normalized;
        float angleToPlayer = Vector3.Angle(transform.forward, directionToPlayer);

        bool hasAwareness = (angleToPlayer <= viewAngle / 2f) || IsActivelyTracking() || (distance < 2f) || isHavingSex;

        if (hasAwareness)
        {
            Vector3 rayStart = transform.position + Vector3.up * 1.5f;
            Vector3 rayDirection = (player.position + Vector3.up * 1.0f) - rayStart;

            if (Physics.Raycast(rayStart, rayDirection.normalized, out RaycastHit hit, detectionRange))
            {
                if (hit.transform.CompareTag("Player"))
                {
                    return true;
                }
            }
        }
        return false;
    }

    void HandleHostileLogic(bool canSeePlayer, bool isHearingNoise, PlayerController.ClothingState clothing)
    {
        float distance = Vector3.Distance(transform.position, player.position);
        Vector3 directionToPlayer = (player.position - transform.position).normalized;

        // 1. I can see it/Can you hear me?，It's not full yet
        if ((canSeePlayer || isHearingNoise) && !isChasing)
        {
            if (alertCanvas != null) alertCanvas.SetActive(true);

            // 🌟 It's a determination
            if (InventoryManager.Instance != null && InventoryManager.Instance.ActiveSetTitle == "【The streets show upのI'll be back】" && canSeePlayer)
            {
                currentAlertTime = alertThreshold; 
                isDynamicHostile = true;          
                isChasing = true;                 
            }

            int noiseCount = GetNoiseItemCount();
            float noiseMult = (noiseCount >= 2) ? 1.1f : 1.0f;
            float detectionMult = (InventoryManager.Instance != null) ? InventoryManager.Instance.totalEnemyDetectionSpeedMultiplier : 1.0f;
            float nakedPenalty = (clothing == PlayerController.ClothingState.FullyNaked && canSeePlayer) ? 2.0f : 1.0f;
            float baseSpeed = 0.4f;

            currentAlertTime += Time.deltaTime * detectionMult * baseSpeed * noiseMult * nakedPenalty;
            currentAlertTime = Mathf.Min(currentAlertTime, alertThreshold);

            if (alertSlider != null) alertSlider.value = currentAlertTime;

            agent.isStopped = true;
            Quaternion targetRotation = Quaternion.LookRotation(new Vector3(directionToPlayer.x, 0, directionToPlayer.z));
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 5f);

            if (currentAlertTime >= alertThreshold)
            {
                isChasing = true;
                if (alertCanvas != null) alertCanvas.SetActive(false);
            }
        }
        // 2. Vigilance full，Into a mad pursuit
        else if (isChasing)
        {
            if (distance <= 1.35f)
            {
                agent.isStopped = true;
                Quaternion targetRotation = Quaternion.LookRotation(new Vector3(directionToPlayer.x, 0, directionToPlayer.z));
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 5f);
            }
            else
            {
                agent.isStopped = false;
                agent.speed = runSpeed;
                agent.stoppingDistance = 1.3f;

                agent.SetDestination(player.position);
            }

            // The escape verdict：Pull away very far，We managed to get rid of the enemy
            if (distance > detectionRange * 1.2f)
            {
                isChasing = false;
                currentAlertTime = 0;
                if (!isHostile) isDynamicHostile = false;

                agent.ResetPath();
                timer = wanderTimer;
            }
        }

        // 3. I can't see you，I'm not chasing you（Lost target），Let's start off and resume the patrol！
        else
        {
            // If we don't clear the alarm,，Enter“I'm confused”The fall phase
            if (currentAlertTime > 0)
            {
                currentAlertTime -= Time.deltaTime * 0.5f;
                if (alertSlider != null) alertSlider.value = currentAlertTime;
                
                agent.isStopped = true; // Stand still and look around

                if (currentAlertTime <= 0)
                {
                    currentAlertTime = 0;
                    // If he was just a friendly traveler,，I don't think I'll take it from you；If it's the default Reds,，It's still a red name
                    if (!isHostile) isDynamicHostile = false; 
                    if (alertCanvas != null) alertCanvas.SetActive(false);

                    agent.ResetPath();
                    timer = wanderTimer;
                }
            }
            // 🌟 When the alarm is completely cleared,，De-position，Keep doing what you gotta do
            else
            {
                if (alertCanvas != null) alertCanvas.SetActive(false);
                HandleWanderLogic(); 
            }
        }
    }

    void HandleFriendlyLogic(bool canSeePlayer, bool isHearingNoise, PlayerController.ClothingState clothing)
    {
        Vector3 directionToPlayer = (player.position - transform.position).normalized;
        PlayerController playerCtrl = player != null ? player.GetComponent<PlayerController>() : null;
        float maxSeduceAlert = alertThreshold * 0.5f; // 50% threshold

        bool isVisualSeduce = canSeePlayer && clothing == PlayerController.ClothingState.HalfNaked;

        // 🌟 It's a determination：If the current activity is activated,【TrueのOutrageous】And see the player，The alerts are full and hostile！
        if (InventoryManager.Instance != null && InventoryManager.Instance.ActiveSetTitle == "【TrueのOutrageous】" && canSeePlayer)
        {
            currentAlertTime = alertThreshold; 
            isDynamicHostile = true;          
            isChasing = true;                 
        }

        if (isVisualSeduce || isHearingNoise)
        {
            if (alertCanvas != null) alertCanvas.SetActive(true);

            // Overrider intercept
            if (!isSeduced && playerCtrl != null && playerCtrl.currentSeducedNPCs.Count >= playerCtrl.maxSeducedCount && currentAlertTime >= maxSeduceAlert - 0.1f)
            {
                agent.isStopped = true;
                Quaternion targetRotation = Quaternion.LookRotation(new Vector3(directionToPlayer.x, 0, directionToPlayer.z));
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 5f);
                return;
            }

            int noiseCount = GetNoiseItemCount();
            float noiseMult = (noiseCount >= 2) ? 1.1f : 1.0f;
            float detectionMult = (InventoryManager.Instance != null) ? InventoryManager.Instance.totalEnemyDetectionSpeedMultiplier : 1.0f;
            float baseSpeed = 0.35f;

            // 🌟 Only before they fall，I'm not allowed to go up，And up to the top 50%
            if (!isSeduced)
            {
                currentAlertTime += Time.deltaTime * detectionMult * baseSpeed * noiseMult;
                currentAlertTime = Mathf.Min(currentAlertTime, maxSeduceAlert); 

                if (currentAlertTime >= maxSeduceAlert)
                {
                    isSeduced = true; // He's officially lost his mind
                    if (playerCtrl != null && !playerCtrl.currentSeducedNPCs.Contains(this))
                    {
                        playerCtrl.currentSeducedNPCs.Add(this);
                    }
                }
            }
        }
        else if (!isSeduced)
        {
            // When you're not falling apart,，Vigilance is subdued
            currentAlertTime = Mathf.Max(0, currentAlertTime - Time.deltaTime * 0.5f);
        }
        
        // 🌟 Core rehabilitation 1：Once I'm a fool,，Vigilante's been locked down 50%！Absolutely not！
        if (isSeduced)
        {
            currentAlertTime = maxSeduceAlert; 
            
            // Unless you're out of his range 1.2 Double，He'll give up in despair
            if (Vector3.Distance(transform.position, player.position) > detectionRange * 1.2f)
            {
                RemoveSeduceState(playerCtrl);
                currentAlertTime = 0;

                agent.ResetPath();
                timer = wanderTimer;
            }
        }

        if (alertSlider != null) alertSlider.value = currentAlertTime;

        // Move Logic
        if (isSeduced)
        {
            // 🌟 Wearproof model：Go to Bohan 1.3 The rice must be stopped，I can only look at you
            if (Vector3.Distance(transform.position, player.position) <= 1.3f)
            {
                agent.isStopped = true;
                Quaternion targetRotation = Quaternion.LookRotation(new Vector3(directionToPlayer.x, 0, directionToPlayer.z));
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 5f);
            }
            else
            {
                agent.isStopped = false;
                agent.speed = walkSpeed * 1.1f;
                agent.stoppingDistance = 1.2f; 

                agent.SetDestination(player.position);
            }
        }
        else if (currentAlertTime > 0)
        {
            RemoveSeduceState(playerCtrl);
            agent.isStopped = true;
            if (canSeePlayer || isHearingNoise) 
            {
                Quaternion targetRotation = Quaternion.LookRotation(new Vector3(directionToPlayer.x, 0, directionToPlayer.z));
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 5f);
            }
        }
        else
        {
            RemoveSeduceState(playerCtrl);
            if (alertCanvas != null) alertCanvas.SetActive(false);
            HandleWanderLogic();
        }
    }
    
    void RemoveSeduceState(PlayerController playerCtrl)
    {
        isSeduced = false;
        if (playerCtrl != null && playerCtrl.currentSeducedNPCs.Contains(this))
        {
            playerCtrl.currentSeducedNPCs.Remove(this);
        }
    }

    void OnDisable()
    {
        if (isSeduced && player != null)
        {
            PlayerController playerCtrl = player.GetComponent<PlayerController>();
            if (playerCtrl != null && playerCtrl.currentSeducedNPCs.Contains(this))
            {
                playerCtrl.currentSeducedNPCs.Remove(this);
            }
        }
    }

    void HandleWanderLogic()
    {
        if (isStationary)
        {
            agent.isStopped = true;
            return;
        }

        agent.speed = walkSpeed;
        agent.stoppingDistance = 1.2f;
        timer += Time.deltaTime;

        if (timer >= wanderTimer)
        {
            Vector3 newPos = RandomNavSphere(homePoint, roamRadius, -1);
            if (float.IsInfinity(newPos.x))
            {
                newPos = homePoint;
            }

            agent.SetDestination(newPos);
            timer = 0;
        }
    }

    public static Vector3 RandomNavSphere(Vector3 origin, float dist, int layermask)
    {
        Vector3 randDirection = Random.insideUnitSphere * dist;
        randDirection += origin;
        NavMeshHit navHit;
        NavMesh.SamplePosition(randDirection, out navHit, dist, layermask);
        return navHit.position;
    }

    public void OnHearNoise(Vector3 noisePosition)
    {
        if (!IsHostileToPlayer())
        {
            lastNoiseTime = Time.time; 
        }
    }

    public void ApplyStun(float duration)
    {
        isStunned = true;
        stunTimer = duration;
    }

    public void ResetToHome()
    {
        if (agent != null)
        {
            agent.Warp(homePoint);
            agent.isStopped = true;
        }

        currentAlertTime = 0f;
        isChasing = false;
        isDynamicHostile = false;
        isSeduced = false;
        stunTimer = 0f;
        isDrugForcedFollow = false;

        if (alertSlider != null) alertSlider.value = 0f;
        if (alertCanvas != null) alertCanvas.SetActive(false);
        if (anim != null) anim.SetFloat("Speed", 0f);
    }

    public void ReceiveDrugEffect(ShopItemSO drug)
    {
        if (drug == null || drug.specialEffects == null) return;
        float duration = drug.effectDuration;

        if (drug.specialEffects.Contains(ItemSpecialEffect.FreezeNearbyNPCs))
        {
            ApplyStun(duration);
        }

        if (drug.specialEffects.Contains(ItemSpecialEffect.ForceNPCFollow))
        {
            StartCoroutine(DrugForceFollowRoutine(duration));
        }

        if (drug.specialEffects.Contains(ItemSpecialEffect.ReducePlayerVision))
        {
            StartCoroutine(DrugBlindRoutine(duration));
        }
    }

    private IEnumerator DrugForceFollowRoutine(float duration)
    {
        isDrugForcedFollow = true;
        yield return new WaitForSeconds(duration);
        isDrugForcedFollow = false;
    }

    private IEnumerator DrugBlindRoutine(float duration)
    {
        float originalDetect = detectionRange;
        float originalView = viewAngle;

        detectionRange = 0f;
        viewAngle = 0f;

        yield return new WaitForSeconds(duration);

        detectionRange = originalDetect;
        viewAngle = originalView;
    }

    public void OnWitnessPlayerOrgasm(Transform playerTarget)
    {
        if (IsHostileToPlayer()) return; 

        PlayerController pc = playerTarget.GetComponent<PlayerController>();
        if (pc == null) return;

        // An orgasm，Force Lighting UI
        if (alertCanvas != null) alertCanvas.SetActive(true);

        // 1. If it's a nutcase,，See you【Second orgasm】 -> It's a complete breakdown of reason！
        if (pc.currentSeducedNPCs.Contains(this) || isSeduced)
        {
            RemoveSeduceState(pc); 
            
            isDynamicHostile = true;     
            isChasing = true;            
            currentAlertTime = alertThreshold; // It's an instant alert 100% Pull up
            if (alertSlider != null) alertSlider.value = alertThreshold;
            
            // 🌟 Core rehabilitation 2：Give him the speed of movement of the rapist，Let him run！
            agent.isStopped = false;
            agent.speed = runSpeed;
            agent.stoppingDistance = 1.3f;
            return;
        }

        // 2. If it's innocent,，See you【First orgasm】 -> He's a fool！
        if (pc.currentSeducedNPCs.Count < pc.maxSeducedCount)
        {
            isSeduced = true;
            currentAlertTime = alertThreshold * 0.5f; // It's locked in 50%
            if (alertSlider != null) alertSlider.value = currentAlertTime;
            
            if (!pc.currentSeducedNPCs.Contains(this))
            {
                pc.currentSeducedNPCs.Add(this);
            }
        }
        else
        {
            // 3. Bohan's full，The passersby turns straight into a mob！
            isDynamicHostile = true;
            isChasing = true;
            currentAlertTime = alertThreshold;
            if (alertSlider != null) alertSlider.value = alertThreshold;
            
            agent.isStopped = false;
            agent.speed = runSpeed;
            agent.stoppingDistance = 1.0f;
        }
    }
    public void RestoreFromSave(Vector3 savedPos, Vector3 savedHomePoint, float savedAlertTime, bool savedChasing, bool savedSeduced)
    {
        if (agent == null) agent = GetComponent<NavMeshAgent>();
        agent.enabled = false;

        transform.position = savedPos;
        homePoint = savedHomePoint; 

        currentAlertTime = savedAlertTime;
        isChasing = savedChasing;
        isSeduced = savedSeduced;

        if (alertSlider != null) alertSlider.value = currentAlertTime;

        if (isSeduced)
        {
            PlayerController pc = FindObjectOfType<PlayerController>();
            if (pc != null && !pc.currentSeducedNPCs.Contains(this))
            {
                pc.currentSeducedNPCs.Add(this); 
            }
            
            isDynamicHostile = false; 
            if (alertCanvas != null) alertCanvas.SetActive(true);
        }
        else if (isChasing) 
        {
            isDynamicHostile = true;
            if (alertCanvas != null) alertCanvas.SetActive(true);
        }
        else
        {
            isDynamicHostile = false;
            if (alertCanvas != null) alertCanvas.SetActive(false);
        }

        agent.enabled = true;
        agent.Warp(savedPos);
        agent.ResetPath();
    }

    public void SetInvestigateTarget(VibratorRemote remote)
    {
        targetRemote = remote;
        isInvestigatingRemote = true;
        
        agent.isStopped = false;
        agent.speed = walkSpeed;
        agent.SetDestination(remote.transform.position); // Towards the remote
    }

    public void ShowRemoteIcon(bool show)
    {
        if (remoteUI_Icon != null) remoteUI_Icon.SetActive(show);
    }
}