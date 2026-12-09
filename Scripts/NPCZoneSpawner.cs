using UnityEngine;
using UnityEngine.AI;
using System.Collections;
using System.Collections.Generic;

public class NPCZoneSpawner : MonoBehaviour
{
    [Header("--- Brush prefabricated configuration ---")]
    public GameObject[] npcPrefabs;      // It can be painted NPC Prefabricated list
    public Transform npcParent;          // Painted NPC Under which parent object?

    [Header("--- Regional and quantitative rules ---")]
    public BoxCollider spawnArea;        // Brush the weird areas（From the area BoxCollider Drag it in）
    public int maxNPCCount = 5;          // The biggest simultaneous survival in the region NPC Number
    public float respawnInterval = 5f;   // When quantities are insufficient，The cooling time of the blame（sec）

    [Header("--- Roads and safe places ---")]
    public float navMeshSampleDistance = 1f; // Sample Radius（1I'm not gonna cross the border）

    // Internal records of current area survival NPC List
    private List<GameObject> activeNPCList = new List<GameObject>();
    private float timer = 0f;

    void Start()
    {
        // If no manual drag in，Automatically retrieves a self-mounted BoxCollider
        if (spawnArea == null) spawnArea = GetComponent<BoxCollider>();

        // 🌟 At the beginning of the game，I'm going to use the co-ordinated batch to brush the monster out，In case it gets stuck
        StartCoroutine(InitialSpawnRoutine());
    }

    void Update()
    {
        // 🌟 Optimizing restoration：Use reverse loop instead RemoveAll，We'll destroy every single frame GC Memory Distribution！
        for (int i = activeNPCList.Count - 1; i >= 0; i--)
        {
            if (activeNPCList[i] == null)
            {
                activeNPCList.RemoveAt(i);
            }
        }

        // 2. If current survival is less than maximum，Turn on the timer patch
        if (activeNPCList.Count < maxNPCCount)
        {
            timer += Time.deltaTime;
            if (timer >= respawnInterval)
            {
                timer = 0f;
                SpawnSingleNPC();
            }
        }
    }

    /// <summary>
    /// Buffer Generation：One by one，Never born at the same time，The beginnings are smooth
    /// </summary>
    IEnumerator InitialSpawnRoutine()
    {
        for (int i = 0; i < maxNPCCount; i++)
        {
            SpawnSingleNPC();
            yield return new WaitForSeconds(0.2f); // Rest 0.2 The second one
        }
    }

    // 🌟 Core：Refresh individual NPC
    public void SpawnSingleNPC()
    {
        if (npcPrefabs == null || npcPrefabs.Length == 0 || spawnArea == null) return;

        Vector3 randomPoint = GetRandomPointInZone();

        NavMeshHit hit;
        if (NavMesh.SamplePosition(randomPoint, out hit, navMeshSampleDistance, NavMesh.AllAreas))
        {
            Vector3 finalSpawnPosition = hit.position;

            GameObject selectedPrefab = npcPrefabs[Random.Range(0, npcPrefabs.Length)];
            Quaternion randomRotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);

            GameObject newNPC = Instantiate(selectedPrefab, finalSpawnPosition, randomRotation, npcParent);

            // ==========================================
            // 👇 It's your godly idea：Allocation of vacancy number
            // ==========================================
            int assignedID = 1;
            
            // Through 1 Present 99，Find a number not currently used
            for (int i = 1; i <= maxNPCCount + 10; i++) 
            {
                bool isUsed = false;
                foreach (var existingNPC in activeNPCList)
                {
                    // If someone's already on the list with this tail,，Skip
                    if (existingNPC != null && existingNPC.name.EndsWith("_" + i))
                    {
                        isUsed = true; 
                        break;
                    }
                }
                
                // If nobody uses it，That's it！
                if (!isUsed)
                {
                    assignedID = i;
                    break;
                }
            }

            // 🌟 Give him a unique regional identity. Evidence（For example:：MiCangZone_NPC_1）
            newNPC.name = $"{gameObject.name}_NPC_{assignedID}";
            // ==========================================

            NavMeshAgent agent = newNPC.GetComponent<NavMeshAgent>();
            if (agent != null)
            {
                agent.Warp(finalSpawnPosition);
            }

            activeNPCList.Add(newNPC);
        }
        else
        {
            Debug.LogWarning($"【It's a weird system】{gameObject.name} Sample NavMesh Failed，The random dots are not on the search grid，Waiting for the next attempt。");
        }
    }

    private Vector3 GetRandomPointInZone()
    {
        Bounds bounds = spawnArea.bounds;
        float randomX = Random.Range(bounds.min.x, bounds.max.x);
        float randomZ = Random.Range(bounds.min.z, bounds.max.z);

        // 🌟 Core rehabilitation：No center，Direct Box Bottom (min.y)，It's the right place to watch！
        float spawnY = bounds.min.y;

        return new Vector3(randomX, spawnY, randomZ);
    }

    void OnDrawGizmosSelected()
    {
        if (spawnArea != null)
        {
            Gizmos.color = new Color(0f, 1f, 0f, 0.3f);
            Gizmos.DrawCube(spawnArea.bounds.center, spawnArea.bounds.size);
        }
    }
}