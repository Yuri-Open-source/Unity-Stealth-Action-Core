using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Light))] // Disturbing design：Force mount in Light On the object
public class LightOptimizer : MonoBehaviour
{
    [Tooltip("How many meters from the hostess to turn on the light?？(Recommendations 30-40)")]
    public float cullDistance = 30f;
    
    private Transform player;
    private Light myLight;
    private bool isLightOn = true;

    void Start()
    {
        // Automatically looking for hostess (Use what you've set up Player Label)
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;

        myLight = GetComponent<Light>();

        // Open low frequency detection cycle
        StartCoroutine(CullingRoutine());
    }

    IEnumerator CullingRoutine()
    {
        // 🌟 Advanced optimization techniques：Wrong Peak Start！
        // If it's on the map, 500 A light，Not in this business，They calculate distance at the same time，It creates an instant carton。
        // Plus the line，They will 0 Present 0.5 Randomly staggered test time in seconds，Perfectly distributed CPU Pressure！
        yield return new WaitForSeconds(Random.Range(0f, 0.5f));

        while (true)
        {
            // Every 0.5 One second，It doesn't fall off the frame at all
            yield return new WaitForSeconds(0.5f);
            
            if (player == null || myLight == null) continue;

            // Square and range，Avoid extremely time-consuming start-up calculations
            float sqrDist = (player.position - transform.position).sqrMagnitude;
            bool shouldBeOn = sqrDist <= (cullDistance * cullDistance);

            if (shouldBeOn != isLightOn)
            {
                isLightOn = shouldBeOn;
                
                // Core：Direct Switch Light Component，It's not just the light，Even calculations with real-time shadows stopped！
                myLight.enabled = isLightOn;
            }
        }
    }
}