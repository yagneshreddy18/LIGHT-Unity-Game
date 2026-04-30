using UnityEngine;

public class FinalDoorController : MonoBehaviour
{
    public Transform door;

    public float openHeight = 3f;
    public float speed = 2f;

    public string key1 = "Gold";
    public string key2 = "Silver";

    public Light doorLight;

    private bool playerNear = false;
    private bool isOpen = false;
    private bool hasShown = false;

    private Vector3 closedPos;
    private Vector3 openPos;

    void Start()
    {
        closedPos = door.localPosition;
        openPos = closedPos + new Vector3(0, openHeight, 0);

        if (doorLight != null)
            doorLight.enabled = false;
    }

    void Update()
    {
        if (!GameManager.instance.finalDoorActivated)
        {
            if (doorLight != null)
                doorLight.enabled = false;
            return;
        }

        // 💡 Glow ON
        if (doorLight != null)
            doorLight.enabled = true;

        // 🔥 SHOW TEXT WHEN PLAYER NEAR
        if (playerNear && !hasShown)
        {
            GameGuide.instance.ShowText("Room to next door");
            hasShown = true;
        }

        if (!playerNear) return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            bool hasKey1 = KeyInventory.instance.HasKey(key1);
            bool hasKey2 = KeyInventory.instance.HasKey(key2);

            if (!hasKey1 || !hasKey2)
            {
                GameGuide.instance.ShowText("Need 2 keys");
                return;
            }

            isOpen = !isOpen;

            if (isOpen)
                GameGuide.instance.ShowText("Door Opened");
            else
                GameGuide.instance.ShowText("Door Closed");
        }

        if (isOpen)
            door.localPosition = Vector3.Lerp(door.localPosition, openPos, Time.deltaTime * speed);
        else
            door.localPosition = Vector3.Lerp(door.localPosition, closedPos, Time.deltaTime * speed);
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