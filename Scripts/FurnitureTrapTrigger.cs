using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;

public class FurnitureTrapTrigger : MonoBehaviour
{
    [Header("Tied interactive prefabricated")]
    public GameObject punishmentPrefab;

    [Header("Keytip UI")]
    public GameObject promptUI;

    private bool isPlayerInZone = false;
    private PlayerController player;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInZone = true;
            player = other.GetComponent<PlayerController>();
            if (promptUI != null) promptUI.SetActive(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInZone = false;
            player = null;
            if (promptUI != null) promptUI.SetActive(false);
        }
    }

    void Update()
    {
        // 🎮 Match handles：Block Key (Square)
        bool interactPressed = Input.GetKeyDown(KeyCode.F) || (Gamepad.current != null && Gamepad.current.squareButton.wasPressedThisFrame);

        if (isPlayerInZone && interactPressed && player != null && !player.isInteracting)
        {
            if (promptUI != null) promptUI.SetActive(false);
            
            // Let's send the Concord to the player
            player.StartCoroutine(HandleFurnitureSwap(player, this.gameObject, punishmentPrefab, transform));
        }
    }

    private static IEnumerator HandleFurnitureSwap(PlayerController player, GameObject furnitureObj, GameObject prefab, Transform snapPoint)
    {
        // 1. Notify player system to start interaction，Generation of prefabricated body
        player.StartFurnitureInteraction(prefab, snapPoint);

        // 2. Wait 0.5 sec，Make the initial blackscreen dilution effective
        yield return new WaitForSeconds(0.5f);

        // 3. While the screen is dark，It's a complete blackout of the map's furniture
        furnitureObj.SetActive(false);

        // 4. 🌟 Waiting for the interaction to really begin（Camera take over，Priority It will be created as 30）
        yield return new WaitUntil(() => player != null && player.interactionVcam != null && player.interactionVcam.Priority > 0);

        // 5. 🌟 Core rehabilitation：Keep an eye on the priority of the interactive camera！
        // Yes PlayerController At settlement，As long as it's all black，Camera Priority They'll be replaced immediately 0
        yield return new WaitUntil(() => player == null || player.interactionVcam == null || player.interactionVcam.Priority == 0);

        // 6. This is definitely a black state with no fingers，Take the opportunity to restore the furniture undetected！
        if (furnitureObj != null)
        {
            furnitureObj.SetActive(true);
        }
    }
}