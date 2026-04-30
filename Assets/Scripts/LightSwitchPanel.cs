using System.Collections;
using UnityEngine;

public class LightSwitchPanel : MonoBehaviour
{
    public RoomLightController room;

    public AudioSource audioSource;
    public AudioClip switchSound;

    private bool playerNear = false;
    private bool hasShown = false;

    void Update()
    {
        if (playerNear && !hasShown)
        {
            GameGuide.instance.ShowText("Press E to toggle lights");
            hasShown = true;
        }

        if (playerNear && Input.GetKeyDown(KeyCode.E))
        {
            StartCoroutine(FlickerLights());
        }
    }

    IEnumerator FlickerLights()
    {
        if (audioSource != null && switchSound != null)
            audioSource.PlayOneShot(switchSound);

        // Flicker
        for (int i = 0; i < 5; i++)
        {
            room.TurnOffLights();
            yield return new WaitForSeconds(Random.Range(0.05f, 0.2f));

            room.TurnOnLights();
            yield return new WaitForSeconds(Random.Range(0.05f, 0.2f));
        }

        // Turn OFF lights
        room.TurnOffLights();
        GameManager.instance.TurnOffPower();

        bool hasKey1 = KeyInventory.instance.HasKey("Gold");
        bool hasKey2 = KeyInventory.instance.HasKey("Silver");

        // 🔥 FIRST PHASE
        if (!hasKey1 || !hasKey2)
        {
            GameGuide.instance.ShowText("Find the key");
        }
        else
        {
            // 🔥 SECOND PHASE → ONLY ACTIVATE DOOR
            GameManager.instance.ActivateFinalDoor();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNear = true;
            hasShown = false;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNear = false;
            hasShown = false;
        }
    }
}