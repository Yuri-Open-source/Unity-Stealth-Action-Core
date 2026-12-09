using UnityEngine;

public class HidingSpot : MonoBehaviour
{
    [Header("--- 👁️ Capability removal settings (Culling) ---")]
    [Tooltip("At this distance，The lemon tree will stop rendering (Units: Rice)")]
    public float cullDistance = 60f;
    
    [Tooltip("How often do you check the distance?？(sec) Recommendations0.5sec")]
    public float checkInterval = 0.5f;

    private Renderer treeRenderer;
    private Transform camTransform;
    private float cullDistanceSq;

    void Start()
    {
        // ==========================================
        // 1. Initialization Dismantling System
        // ==========================================
        treeRenderer = GetComponent<Renderer>();
        
        if (Camera.main != null) 
            camTransform = Camera.main.transform;

        // Precalculate Square，It saves the cost of the large performance of the source
        cullDistanceSq = cullDistance * cullDistance;

        // Start low frequency timer
        if (treeRenderer != null && camTransform != null)
        {
            InvokeRepeating(nameof(CheckRenderDistance), Random.Range(0f, checkInterval), checkInterval);
        }
    }

    void CheckRenderDistance()
    {
        if (camTransform == null || treeRenderer == null) return;
        
        // Real-time calculation of the square distance of the camera and the tree
        float distSq = (transform.position - camTransform.position).sqrMagnitude;
        
        // If within the distance，Open Render；Beyond distance，Close render directly
        treeRenderer.enabled = (distSq < cullDistanceSq);
    }

    // ==========================================
    // 2. Scramble covert system (The original logic is perfect)
    // ==========================================
    private void OnTriggerEnter(Collider other)
    {
        // Make sure your lead label is.. "Player"
        if (other.CompareTag("Player"))
        {
            PlayerController pc = other.GetComponent<PlayerController>();
            if (pc != null)
            {
                pc.isHidden = true; // Open the invisibility[cite: 17]
                Debug.Log("<color=green>🌿 Into the bush，It's completely hidden！</color>");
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
                pc.isHidden = false; // Uninvisibility[cite: 17]
                Debug.Log("<color=orange>🍂 Get out of the bush，Exposure in sight！</color>");
            }
        }
    }
}