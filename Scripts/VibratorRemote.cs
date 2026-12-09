using UnityEngine;

public class VibratorRemote : MonoBehaviour
{
    [Header("--- 📳 Remote control settings ---")]
    public float attractRadius = 8f; // 🌟 Sound Range（Suggested as8~10About rice）
    public Transform floatIcon;      // 🌟 Drag into the new suspension you just built Sprite Icon
    public LayerMask npcLayer;       // 🌟 Pick you up on the panel NPC Layer（Like Enemy）

    private bool hasAttracted = false; // Did you catch some bad luck?

void Start()
    {
        // Force the code to lock the detection level into a name "NPC" Layer（Please change to the level you actually use）
        npcLayer = LayerMask.GetMask("NPC"); 
    }
    
    void Update()
    {
        if (transform.position.y < -40f)
        {
            Debug.LogWarning("<color=yellow>【Drop-proof system】The remote dropped out of the map，Autorecovered returned to its owner！</color>");
            Reclaim(); // Call the perfect recycling method you wrote before
            return;    // Direct termination of subsequent logic
        }

        // 1. Let the suspended icon face the player camera forever，It'll never turn into a flat line
        if (floatIcon != null)
        {
            floatIcon.LookAt(floatIcon.position + Camera.main.transform.forward);
        }

        // 2. 🌟 Core：If you haven't caught a fish,，It'll be distributed on an ongoing basis“Sound”，Check if anyone's in the trap！
        if (!hasAttracted)
        {
            // Scan with a physical sphere，It's full，It's definitely only in the sound range！
            Collider[] hitColliders = Physics.OverlapSphere(transform.position, attractRadius, npcLayer);
            NPCMovement nearest = null;
            float minDist = float.MaxValue;

            foreach (var hit in hitColliders)
            {
                NPCMovement npc = hit.GetComponent<NPCMovement>();
                // It only attracts people on regular patrols
                if (npc != null && !npc.isChasing && !npc.isSeduced)
                {
                    float d = Vector3.Distance(transform.position, npc.transform.position);
                    if (d < minDist)
                    {
                        minDist = d;
                        nearest = npc;
                    }
                }
            }

            // Once someone's in the sound range,，Lock him now！
            if (nearest != null)
            {
                hasAttracted = true; // Locked to death，No more attraction
                nearest.SetInvestigateTarget(this);
                Debug.Log($"[Remote control trap] The prey is in the sound range！Attracting: {nearest.gameObject.name}");
            }
        }
    }

    public void PickUpByNPC(NPCMovement npc)
    {
        gameObject.SetActive(false); // Hide physical and floating icons on the ground
        PlayerController pc = FindObjectOfType<PlayerController>();
        
        if (pc != null)
        {
            pc.npcHoldingRemote = npc; 
        }
        
        npc.ShowRemoteIcon(true); 
    }

    public void Reclaim()
    {
        PlayerController pc = FindObjectOfType<PlayerController>();
        if (pc != null)
        {
            pc.isRemoteDeployed = false;
            pc.npcHoldingRemote = null;
        }
        Destroy(gameObject); 
    }

    // 🌟 Accessibility：Draws a red circle of sound range in the editor，It'll help you fine-tune the numbers！
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, attractRadius);
    }
}