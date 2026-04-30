using UnityEngine;

public class Room2LightPanel : MonoBehaviour
{
    public RoomLightController room;
    public FinalRoomManager finalRoomManager;

    public AudioSource audioSource;
    public AudioClip switchSound;

    private bool playerNear = false;
    private bool used = false;

    void Update()
    {
        if (playerNear && !used)
        {
            GameGuide.instance.ShowText("Press E to cut power");
        }

        if (playerNear && Input.GetKeyDown(KeyCode.E) && !used)
        {
            ActivatePanel();
        }
    }

    void ActivatePanel()
    {
        used = true;

        if (audioSource != null && switchSound != null)
            audioSource.PlayOneShot(switchSound);

        room.TurnOffLightsExceptIntel();

        if (finalRoomManager != null)
            finalRoomManager.ActivateFinalIntel();

        GameGuide.instance.ShowText("Lights out. Find the intel");
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            playerNear = true;
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            playerNear = false;
    }
}
