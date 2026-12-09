using UnityEngine;
using Cinemachine; 

public class CameraSwitcher : MonoBehaviour
{
    [Header("--- Camera Reference ---")]
    public CinemachineFreeLook thirdPersonCam;   
    public CinemachineVirtualCamera firstPersonCam; 

    [Header("--- Scanning camera parameters (Strengthening the sense of oppression) ---")]
    public float crouchHeightOffset = -0.5f; // How much did the camera drop when you were down?
    public float crouchRadiusOffset = -1.2f; // How close is the camera when you get down?
    public float crouchFovOffset = -8f;      // When you get down, FOV Close（It's getting narrower，More peeping）

    private bool isFirstPerson = false;
    private PlayerController playerCtrl;

    // Record original camera parameters，So that when you get up, you can recover
    private float defaultMidHeight;
    private float defaultMidRadius;
    private float defaultFov;

    void Start()
    {
        playerCtrl = GetComponent<PlayerController>();
        SetCameraPriority();

        // The default parameter for the opening record camera
        if (thirdPersonCam != null)
        {
            // CinemachineFreeLook Split Top(0)、Medium(1)、Down(2)Three tracks。Usually the main view distance depends on the middle track。
            defaultMidHeight = thirdPersonCam.m_Orbits[1].m_Height;
            defaultMidRadius = thirdPersonCam.m_Orbits[1].m_Radius;
            defaultFov = thirdPersonCam.m_Lens.FieldOfView;
        }
    }

    void Update()
    {
        // 🌟 Dynamic camera smoothing close/Move logic down（Effective only in third person）
        if (thirdPersonCam != null && playerCtrl != null && !isFirstPerson)
        {
            bool isCrouching = playerCtrl.isCrouching;

            // 1. Determination of target parameters (If you get down, add Offset，Or use original)
            float targetMidHeight = isCrouching ? (defaultMidHeight + crouchHeightOffset) : defaultMidHeight;
            float targetMidRadius = isCrouching ? (defaultMidRadius + crouchRadiusOffset) : defaultMidRadius;
            float targetFov = isCrouching ? (defaultFov + crouchFovOffset) : defaultFov;

            // 2. Use Lerp It's a film-class silk transition (6f The speed of transition)
            thirdPersonCam.m_Orbits[1].m_Height = Mathf.Lerp(thirdPersonCam.m_Orbits[1].m_Height, targetMidHeight, Time.deltaTime * 6f);
            thirdPersonCam.m_Orbits[1].m_Radius = Mathf.Lerp(thirdPersonCam.m_Orbits[1].m_Radius, targetMidRadius, Time.deltaTime * 6f);
            thirdPersonCam.m_Lens.FieldOfView = Mathf.Lerp(thirdPersonCam.m_Lens.FieldOfView, targetFov, Time.deltaTime * 6f);
        }
    }

    void SetCameraPriority()
    {
        if (isFirstPerson)
        {
            if (thirdPersonCam != null) thirdPersonCam.Priority = 10;
            if (firstPersonCam != null) firstPersonCam.Priority = 20;
            if (playerCtrl != null) playerCtrl.isFirstPerson = true;
            Debug.Log("Switched to：First");
        }
        else
        {
            if (thirdPersonCam != null) thirdPersonCam.Priority = 20;
            if (firstPersonCam != null) firstPersonCam.Priority = 10;
            if (playerCtrl != null) playerCtrl.isFirstPerson = false;
            Debug.Log("Switched to：Third");
        }
    }
    
    public bool GetIsFirstPerson()
    {
        return isFirstPerson;
    }

    public void SetIsFirstPerson(bool value)
    {
        isFirstPerson = value;
        SetCameraPriority(); 
    }
}