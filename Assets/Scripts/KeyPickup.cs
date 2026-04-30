using UnityEngine;

public class KeyPickup : MonoBehaviour
{
    public string keyID = "Gold";

    private bool playerNear = false;

    private SpriteRenderer rend;
    private Collider col;

    void Start()
    {
        rend = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider>();

        rend.enabled = false;
        col.enabled = false;
    }

    void Update()
    {
        if (GameManager.instance == null) return;

        if (GameManager.instance.powerOff)
        {
            rend.enabled = true;
            col.enabled = true;
        }
        else
        {
            rend.enabled = false;
            col.enabled = false;
        }

        if (playerNear && Input.GetKeyDown(KeyCode.E))
        {
            KeyInventory.instance.AddKey(keyID);
            Debug.Log("Key Collected: " + keyID);

            GameManager.instance.TurnOnPower();

            // 🔥 STEP 5
            GameGuide.instance.ShowText("Go to Door");

            Destroy(gameObject);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNear = true;
            Debug.Log("Press E to pick key");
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