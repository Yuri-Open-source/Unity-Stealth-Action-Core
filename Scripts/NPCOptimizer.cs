using UnityEngine;
using System.Collections;

public class NPCCuller : MonoBehaviour
{
    [Tooltip("How many meters away from the player，Stop rendering and animation calculations？(Recommendations 30)")]
    public float cullDistance = 30f;
    
    private Transform player;
    private Renderer[] allRenderers;
    private Animator anim;
    private bool isVisible = true;

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;

        // Capture NPC All the mosaic grids and animators
        allRenderers = GetComponentsInChildren<Renderer>();
        anim = GetComponent<Animator>();

        // Turn on low-frequency radar（Every 0.5 One second，It doesn't fall off the frame at all）
        StartCoroutine(CullingRoutine());
    }

    IEnumerator CullingRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(0.5f);
            if (player == null) continue;

            // Calculate the square of distance（Save the openings）
            float sqrDist = (player.position - transform.position).sqrMagnitude;
            bool shouldBeVisible = sqrDist <= (cullDistance * cullDistance);

            if (shouldBeVisible != isVisible)
            {
                isVisible = shouldBeVisible;
                
                // Core：Close Render，GPU Emancipation in an instant！
                foreach (var r in allRenderers) if (r != null) r.enabled = isVisible;
                
                // Core：Close Animation，CPU Emancipation in an instant！
                if (anim != null) anim.enabled = isVisible;
            }
        }
    }
}