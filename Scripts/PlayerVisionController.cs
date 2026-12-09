using UnityEngine;
using UnityEngine.UI;

public class PlayerVisionController : MonoBehaviour
{
    [Header("Core Reference")]
    public Light playerPointLight;       
    public Light mainDirectionalLight;   
    public Image vignetteImage;          

    [Header("【Normal】Parameters")]
    public float normalAmbientIntensity = 1.0f; 
    public float normalSunIntensity = 1.0f; 
    public float normalFogStart = 20f;      
    public float normalFogEnd = 100f;       
    public Color normalFogColor = new Color(0.5f, 0.6f, 0.7f); 
    public float normalPointLightIntensity = 0f; 
    public float normalVignetteAlpha = 0f;       

    [Header("【Put on a blindfold/Blinding】Parameters")]
    public float blindAmbientIntensity = 0f;    
    public float blindSunIntensity = 0f;          
    public float blindFogStart = 1f;              
    public float blindFogEnd = 4f;                
    public Color blindFogColor = Color.black;     
    public float blindPointLightIntensity = 2f;   
    public float blindPointLightRange = 5f;       
    public float blindVignetteAlpha = 1f;         

    [Header("System Settings")]
    public float transitionSpeed = 3f;            

    // ============ Add：Sky Box Dynamic Control Variable ============
    private Material dynamicSkybox;
    private bool hasExposure = false;
    private bool hasTint = false;
    private float normalSkyExposure = 1f;
    private Color normalSkyTint = Color.gray;

    private void Start()
    {
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;

        // 1. Example current sky box material (Very important：Prevents the blacking of project source files due to direct code changes)
        if (RenderSettings.skybox != null)
        {
            dynamicSkybox = Instantiate(RenderSettings.skybox);
            RenderSettings.skybox = dynamicSkybox;

            // 2. Automatically recognize sky box type，And record the initial brightness/Colours
            // UnityThe auto-routed sky box uses _Exposure Properties
            if (dynamicSkybox.HasProperty("_Exposure"))
            {
                hasExposure = true;
                normalSkyExposure = dynamicSkybox.GetFloat("_Exposure");
            }
            // Part of the hexadecahedron skyscrapers are used _Tint Properties
            if (dynamicSkybox.HasProperty("_Tint"))
            {
                hasTint = true;
                normalSkyTint = dynamicSkybox.GetColor("_Tint");
            }
        }
    }

    private void Update()
    {
        // 1. Get global view state (It's for you InventoryManager)
        bool isBlind = InventoryManager.Instance.HasSpecialEffect(ItemSpecialEffect.ReducePlayerVision);

        // 2. Determination of target values
        float targetAmbientIntensity = isBlind ? blindAmbientIntensity : normalAmbientIntensity; 
        float targetSun = isBlind ? blindSunIntensity : normalSunIntensity;
        float targetFogStart = isBlind ? blindFogStart : normalFogStart;
        float targetFogEnd = isBlind ? blindFogEnd : normalFogEnd;
        Color targetFogColor = isBlind ? blindFogColor : normalFogColor;
        float targetPointIntensity = isBlind ? blindPointLightIntensity : normalPointLightIntensity;
        float targetPointRange = isBlind ? blindPointLightRange : playerPointLight.range;
        float targetVignetteAlpha = isBlind ? blindVignetteAlpha : normalVignetteAlpha;

        // 3. Implementation 3D The world is smooth and smooth
        RenderSettings.ambientIntensity = Mathf.Lerp(RenderSettings.ambientIntensity, targetAmbientIntensity, Time.deltaTime * transitionSpeed);
        RenderSettings.fogColor = Color.Lerp(RenderSettings.fogColor, targetFogColor, Time.deltaTime * transitionSpeed);
        RenderSettings.fogStartDistance = Mathf.Lerp(RenderSettings.fogStartDistance, targetFogStart, Time.deltaTime * transitionSpeed);
        RenderSettings.fogEndDistance = Mathf.Lerp(RenderSettings.fogEndDistance, targetFogEnd, Time.deltaTime * transitionSpeed);

        if (mainDirectionalLight != null)
        {
            mainDirectionalLight.intensity = Mathf.Lerp(mainDirectionalLight.intensity, targetSun, Time.deltaTime * transitionSpeed);
        }

        if (playerPointLight != null)
        {
            playerPointLight.intensity = Mathf.Lerp(playerPointLight.intensity, targetPointIntensity, Time.deltaTime * transitionSpeed);
            playerPointLight.range = Mathf.Lerp(playerPointLight.range, targetPointRange, Time.deltaTime * transitionSpeed);
        }

        // 4. Implementation 2D Screen UI Black Side Smooth Transition
        if (vignetteImage != null)
        {
            Color currentVignetteColor = vignetteImage.color;
            currentVignetteColor.a = Mathf.Lerp(currentVignetteColor.a, targetVignetteAlpha, Time.deltaTime * transitionSpeed);
            vignetteImage.color = currentVignetteColor;
        }

        // ============ Add：Execute Sky Box Smooth to Dark ============
        if (dynamicSkybox != null)
        {
            // If the sky box supports exposure adjustment，Smooth down to0
            if (hasExposure)
            {
                float targetExposure = isBlind ? 0f : normalSkyExposure;
                dynamicSkybox.SetFloat("_Exposure", Mathf.Lerp(dynamicSkybox.GetFloat("_Exposure"), targetExposure, Time.deltaTime * transitionSpeed));
            }
            
            // If the sky box supports dye adjustment，Smooth to pure black
            if (hasTint)
            {
                Color targetTint = isBlind ? Color.black : normalSkyTint;
                dynamicSkybox.SetColor("_Tint", Color.Lerp(dynamicSkybox.GetColor("_Tint"), targetTint, Time.deltaTime * transitionSpeed));
            }
        }
    }
}