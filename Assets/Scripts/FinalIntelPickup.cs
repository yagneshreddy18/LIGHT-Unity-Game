using UnityEngine;

public class FinalIntelPickup : MonoBehaviour
{
    public bool requireKeyPress = true;
    public float interactionDistance = 2.5f;

    private bool playerNear;
    private bool triggerPlayerNear;
    private Transform player;

    void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
            player = playerObject.transform;
    }

    void Update()
    {
        bool distanceNear = false;
        if (player != null)
            distanceNear = Vector3.Distance(player.position, transform.position) <= interactionDistance;

        bool wasNear = playerNear;
        playerNear = triggerPlayerNear || distanceNear;

        if (playerNear && !wasNear && requireKeyPress && GameGuide.instance != null)
            GameGuide.instance.ShowText("Press E to collect intel");

        if (!requireKeyPress || !playerNear)
            return;

        if (Input.GetKeyDown(KeyCode.E))
            CollectIntel();
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        triggerPlayerNear = true;
        playerNear = true;

        if (requireKeyPress)
        {
            if (GameGuide.instance != null)
                GameGuide.instance.ShowText("Press E to collect intel");
        }
        else
        {
            CollectIntel();
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        triggerPlayerNear = false;
    }

    void CollectIntel()
    {
        if (GameManager.instance != null)
            GameManager.instance.CompleteGame();

        Destroy(gameObject);
    }
}
