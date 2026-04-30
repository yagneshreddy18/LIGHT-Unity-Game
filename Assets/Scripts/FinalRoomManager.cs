using UnityEngine;

public class FinalRoomManager : MonoBehaviour
{
    public RoomLightController room2Lights;
    public Light intelLight;
    public GameObject intelObject;
    public GameObject[] enemiesToActivate;

    private bool activated = false;

    void Start()
    {
        if (intelLight != null)
            intelLight.enabled = false;

        if (intelObject != null)
            intelObject.SetActive(false);

        if (enemiesToActivate != null)
        {
            foreach (GameObject enemy in enemiesToActivate)
            {
                if (enemy != null)
                    enemy.SetActive(false);
            }
        }
    }

    void Update()
    {
        if (!activated && room2Lights != null && room2Lights.AreLightsOff())
        {
            ActivateFinalIntel();
        }
    }

    public void ActivateFinalIntel()
    {
        if (activated)
            return;

        activated = true;

        if (intelLight != null)
            intelLight.enabled = true;

        if (intelObject != null)
            intelObject.SetActive(true);

        if (enemiesToActivate != null)
        {
            foreach (GameObject enemy in enemiesToActivate)
            {
                if (enemy != null)
                    enemy.SetActive(true);
            }
        }

        if (GameGuide.instance != null)
            GameGuide.instance.ShowText("Lights out. Grab the intel");
    }
}
