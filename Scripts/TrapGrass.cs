using UnityEngine;

public class TrapGrass : MonoBehaviour
{
    [Header("--- 👁️ Capability removal settings (Culling) ---")]
    [Tooltip("At this distance，Special grass will stop rendering (Units: Rice)")]
    public float cullDistance = 60f;
    
    [Tooltip("How often do you check the distance?？(sec) Recommendations0.5sec")]
    public float checkInterval = 0.5f;

    private Renderer grassRenderer;
    private Transform camTransform;
    private float cullDistanceSq;

    void Start()
    {
        // ==========================================
        // 1. Initialization Dismantling System
        // ==========================================
        grassRenderer = GetComponent<Renderer>();
        
        if (Camera.main != null) 
            camTransform = Camera.main.transform;

        cullDistanceSq = cullDistance * cullDistance;

        if (grassRenderer != null && camTransform != null)
        {
            InvokeRepeating(nameof(CheckRenderDistance), Random.Range(0f, checkInterval), checkInterval);
        }
    }

    void CheckRenderDistance()
    {
        if (camTransform == null || grassRenderer == null) return;
        
        float distSq = (transform.position - camTransform.position).sqrMagnitude;
        grassRenderer.enabled = (distSq < cullDistanceSq);
    }

    // ==========================================
    // 2. 🔞 Reverse submersible system (A trap)
    // ==========================================
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerController pc = other.GetComponent<PlayerController>();
            if (pc != null)
            {
                // 1. Force Exposure：They'll see you in there
                pc.isHidden = false;

                // 2. Deprivation of Player Perceptions（“I can't see anyone”）：Force the upper left corner to shut down the hazardous sensor radar！
                if (pc.alertWarningText != null) 
                    pc.alertWarningText.enabled = false;

                Debug.Log("<color=red>⚠️ Into a trap！Fully exposed，And dangerous radars are blinded！</color>");
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerController pc = other.GetComponent<PlayerController>();
            if (pc != null)
            {
                // 1. Recovering invisibility：Meet you“Not outside the grassnpcYeah”Needs
                pc.isHidden = true;

                // 2. Resume danger sensor radar
                if (pc.alertWarningText != null) 
                    pc.alertWarningText.enabled = true;

                Debug.Log("<color=green>🍃 Get out of the trap，Back to security，Radar recovery！</color>");
            }
        }
    }
}