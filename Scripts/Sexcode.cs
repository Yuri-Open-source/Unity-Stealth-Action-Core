using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class SimpleBattle : MonoBehaviour
{
    [Header("--- UI Connections ---")]
    public Slider winSlider;    
    public Slider riskSlider;   
    [HideInInspector] public float earnedReward = 0f; 
    public Image riskFillImage;
    public TextMeshProUGUI multiplierText;

    [Header("--- 🛡️ He fought back/Locking mechanism ---")]
    [HideInInspector] public bool isMaleResisting = false; // Are you locking in?
    private float maleResistTimer = 0f;                   // Endurance duration
    private float nextResistCooldown = 4f;                // The cooling of the next patience
    public CanvasGroup resistVignetteGroup;
    
    [Header("--- Animation Speed Settings ---")]
    public Animator[] animators;     
    public float minSpeed = 0.5f;  
    public float maxSpeed = 2f;  

    [Header("--- Core Stats ---")]
    public float winProgress = 50f;
    public float climaxValue = 0f;

    [Header("--- Endurance Settings ---")]
    public float endureAnimSpeed = 0.2f;

    [Header("--- Difficulty & Balance ---")]
    public float decaySpeed = 6.5f;    
    public float winGain = 4.5f;        
    public float riskGain = 6f;      
    public float endureSpeed = 15f;   
    public bool isGameOver = false;

    [Header("--- Squeeze Settings ---")]
    public TextMeshProUGUI semenUIText;       
    public float minSemenReward = 3f;  
    public float maxSemenReward = 15f; 

    [Header("--- 🪑 Furniture Punishment Mode ---")]
    public bool isPunishmentMode = false; 
    public float passiveRiskSpeed = 10f;  

    [HideInInspector] public bool isVictory = false;

    private bool _isReallyPunishment;
    private bool wasR2BottomedOut = false; 

    void Start()
    {
        _isReallyPunishment = isPunishmentMode || (winSlider == null);

        if (!_isReallyPunishment && winProgress <= 0)
        {
            Debug.LogWarning("<color=yellow>[System] Start progress is 0! Forced to 50 to prevent instant defeat!</color>");
            winProgress = 50f; 
        }

        if (winSlider != null) winSlider.maxValue = 100;
        if (riskSlider != null) riskSlider.maxValue = 100;
        
        UpdateSemenDisplay();

        Debug.Log($"<color=white>[H-System Started] Punishment Mode: {_isReallyPunishment} | Male Progress: {winProgress} | Female Climax: {climaxValue}</color>");
    }

    void Update()
    {
        if (isGameOver) return;
        // ==========================================
        // 👇 🌟 Core Add：Men's random triggers“Lock and hold”Game State
        // ==========================================
        if (!_isReallyPunishment)
        {
            if (isMaleResisting)
            {
                maleResistTimer -= Time.deltaTime;
                if (maleResistTimer <= 0f)
                {
                    isMaleResisting = false;
                    nextResistCooldown = Random.Range(4f, 8f); // We're gonna break it，4 ~ 8 Try to defend again in seconds
                }
            }
            else
            {
                nextResistCooldown -= Time.deltaTime;
                if (nextResistCooldown <= 0f)
                {
                    isMaleResisting = true;
                    maleResistTimer = Random.Range(2.5f, 4.0f); // Every time the lock goes on, 2.5 ~ 4 sec
                    
                    // 🎮 Trigger short silt vibrating，Remind handlers“It's working！”
                    PlayerController pc = GetComponentInParent<PlayerController>();
                    if (pc != null) pc.TriggerRumble(0.6f, 0f, 0.2f);
                }
            }
        }

        bool isEnduring = Input.GetKey(KeyCode.D) || (Gamepad.current != null && Gamepad.current.leftTrigger.isPressed);

        bool r2PressedThisFrame = false;
        if (Gamepad.current != null)
        {
            float r2Value = Gamepad.current.rightTrigger.ReadValue();
            
            if (r2Value < 0.3f) 
            {
                wasR2BottomedOut = false;
            }
            else if (r2Value >= 0.5f && !wasR2BottomedOut)
            {
                r2PressedThisFrame = true;
                wasR2BottomedOut = true; 
            }
        }
        
        bool isActiveStroke = Input.GetKeyDown(KeyCode.A) || r2PressedThisFrame;

        if (_isReallyPunishment)
        {
            if (winSlider != null && winSlider.gameObject.activeSelf) winSlider.gameObject.SetActive(false);
            winProgress = 0f;

            climaxValue += passiveRiskSpeed * Time.deltaTime;

            if (isEnduring) 
            {
                climaxValue -= endureSpeed * Time.deltaTime;
            }

            climaxValue = Mathf.Clamp(climaxValue, 0, 100);
            if (riskSlider != null) riskSlider.value = climaxValue;

            if (animators != null && animators.Length > 0)
            {
                foreach (var anim in animators)
                {
                    if (anim == null) continue;
                    anim.speed = isEnduring ? endureAnimSpeed : Mathf.Lerp(minSpeed, maxSpeed, climaxValue / 100f); 
                }
            }

            CheckStatus();
            return; 
        }

        if (winProgress > 0)
        {
            winProgress -= decaySpeed * Time.deltaTime;
        }

        if (isActiveStroke)
        {
            float winMod = (InventoryManager.Instance != null) ? InventoryManager.Instance.totalWinProgressModifier : 1.0f;
            float sensMod = (InventoryManager.Instance != null) ? InventoryManager.Instance.totalSensitivityGainMultiplier : 1.0f;

            // 1. Edge Test Trigger Rate
            float edgeMultiplier = 1.0f;
            if (climaxValue >= 85f) edgeMultiplier = 2.0f;
            else if (climaxValue >= 60f) edgeMultiplier = 1.5f;
            else if (climaxValue >= 35f) edgeMultiplier = 1.0f;
            else edgeMultiplier = 0.4f;

            // ==========================================
            // 👇 2. 🌟 Core Game：He's got a double hit on his defense！
            // ==========================================
            float maleResistWinMult = 1.0f;
            float maleResistRiskMult = 1.0f;

            if (isMaleResisting)
            {
                maleResistWinMult = 0.15f; // Blind spotting：Winning gains fell to the bottom 0.15 Double（The shaving in the shaving）
                maleResistRiskMult = 1.8f;  // Blind spotting：Forced friction increases the woman's pleasure 1.8 Double（It's an instant defeat）
            }

            // Final progress and pleasure
            winProgress += (winGain * winMod * edgeMultiplier * maleResistWinMult);
            climaxValue += (riskGain * sensMod * maleResistRiskMult); 
        }

        if (isEnduring) 
        {
            if (climaxValue > 0)
            {
                climaxValue -= endureSpeed * Time.deltaTime;
            }
        }
        
        winProgress = Mathf.Clamp(winProgress, 0, 100);
        climaxValue = Mathf.Clamp(climaxValue, 0, 100);

        if (winSlider != null) winSlider.value = winProgress;
        if (riskSlider != null) riskSlider.value = climaxValue;

        if (animators != null && animators.Length > 0)
        {
            foreach (var anim in animators)
            {
                if (anim == null) continue;
                anim.speed = isEnduring ? endureAnimSpeed : Mathf.Lerp(minSpeed, maxSpeed, climaxValue / 100f); 
            }
        }

        // ==========================================
        // 👇 🌟 H Fight UI：Synchronization of colours with multipliers
        // ==========================================
        Color currentColor = Color.white;
        string currentMultStr = "x0.4";

        if (climaxValue >= 85f) 
        {
            currentColor = Color.red; 
            currentMultStr = "x2";
        }
        else if (climaxValue >= 60f) 
        {
            currentColor = new Color(1f, 0.5f, 0f); // Orange
            currentMultStr = "x1.5";
        }
        else if (climaxValue >= 35f) 
        {
            currentColor = Color.yellow; 
            currentMultStr = "x1.0";
        }

        // Apply Colour to Fill Bar
        if (riskFillImage != null) riskFillImage.color = currentColor;

        // Apply multiplication numbers and colours to text
        if (multiplierText != null)
        {
            multiplierText.text = currentMultStr;
            multiplierText.color = currentColor; // Keep the text color in line with the article
        }
        // ==========================================
        // 👇 🌟 Core Add：♪ When he's patient ♪ Out
        // ==========================================
        if (resistVignetteGroup != null)
        {
            // When you're patient alpha Target is 1 (Full Show)，Usually 0 (Hide completely)
            float targetAlpha = (isMaleResisting && !_isReallyPunishment) ? 1f : 0f;
            
            // Use Lerp Sliding，10f This represents the rate of gradient
            resistVignetteGroup.alpha = Mathf.Lerp(resistVignetteGroup.alpha, targetAlpha, Time.deltaTime * 10f);
        }

        CheckStatus(); // Your original ending
    }

    void CheckStatus()
    {
        if (isGameOver) return;

        if (climaxValue >= 100)
        {
            isGameOver = true;
            isVictory = true;
            
            PlayerController.sexCount++;     
            PlayerController.climaxCount++;  
            PlayerController.failCount++;    
            
            if (_isReallyPunishment)
                Debug.Log("<color=red>[Climax Overload] Furniture trap triggered, go to dungeon!</color>");
            else
                Debug.Log("<color=red>[Climax Overload] Female surrendered first, defeat!</color>");
        }
        else if (winProgress <= 0 && !_isReallyPunishment)
        {
            isGameOver = true;
            isVictory = true;
            
            PlayerController.sexCount++;     
            PlayerController.failCount++;    

            Debug.Log("<color=blue>[Total Loss of Interest] Male lost interest, defeat!</color>");
        }
        else if (winProgress >= 100 && !_isReallyPunishment)
        {
            isGameOver = true;
            isVictory = false;
            
            PlayerController.sexCount++;     
            PlayerController.successCount++; 

            float baseReward = Random.Range(minSemenReward, maxSemenReward);
            
            float semenMod = (InventoryManager.Instance != null) ? InventoryManager.Instance.totalSemenGainMultiplier : 1.0f;
            float semenFlat = (InventoryManager.Instance != null) ? InventoryManager.Instance.totalSemenFlatBonus : 0f;

            earnedReward = (baseReward * semenMod) + semenFlat; 
            
            Debug.Log($"<color=yellow>[Squeeze Success] Reward: +{earnedReward:F0}ml (Base:{baseReward:F0} * Multiplier:{semenMod} + Bonus:{semenFlat})</color>");
        }
    }

    void UpdateSemenDisplay(float bonus = 0f)
    {
        if (semenUIText != null)
        {
            if (bonus > 0f)
                semenUIText.text = $"Total Semen: {PlayerController.totalSemen:F0} ml (<color=yellow>+{bonus:F0} ml</color>)";
            else
                semenUIText.text = $"Total Semen: {PlayerController.totalSemen:F0} ml";
        }
    }
}