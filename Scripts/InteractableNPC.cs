using UnityEngine;

public class InteractableNPC : MonoBehaviour
{
    public string enemyID;        // To distinguish between different enemy animations
    public bool canInteract = true; // Add：Default as true，Set after interactive as false

    // Get enemy forward vector
    public Vector3 GetForward() => transform.forward;
}