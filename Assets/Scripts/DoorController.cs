using UnityEngine;

public class DoorController : MonoBehaviour
{
    public Transform door;
    public float openHeight = 3f;
    public float speed = 2f;

    public string requiredKey = "Silver";
    public int doorID = 0;

    public RoomLightController nextRoomLights;

    private bool playerNear = false;
    private bool isOpen = false;

    private Vector3 closedPos;
    private Vector3 openPos;

    void Start()
    {
        closedPos = door.position;
        openPos = door.position + new Vector3(0, openHeight, 0);
    }

    void Update()
    {
        if (playerNear && Input.GetKeyDown(KeyCode.E))
        {
            if (!KeyInventory.instance.HasKey(requiredKey))
            {
                Debug.Log("🔒 Need key: " + requiredKey);
                return;
            }

            isOpen = !isOpen;

            if (isOpen)
            {
                Debug.Log("Door Opened");

                // 🔥 POWER RESET
                GameManager.instance.TurnOnPower();

                // 🔥 Lights ON next room
                if (nextRoomLights != null)
                    nextRoomLights.TurnOnLights();

                // 🔥 Enemy2 activate
                if (GameManager.instance != null && doorID == 1)
                {
                    GameManager.instance.ActivateEnemy2();
                }

                // ✅ GUIDE TEXT (STEP 6)
                GameGuide.instance.ShowText("Go to Light Panel");
            }
        }

        if (isOpen)
            door.position = Vector3.Lerp(door.position, openPos, Time.deltaTime * speed);
        else
            door.position = Vector3.Lerp(door.position, closedPos, Time.deltaTime * speed);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNear = true;

            // ✅ GUIDE TEXT (when near door)
            GameGuide.instance.ShowText("Press E to Open Door");
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNear = false;
        }
    }
}