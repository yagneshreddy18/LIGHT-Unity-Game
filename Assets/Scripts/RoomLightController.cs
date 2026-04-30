using UnityEngine;

public class RoomLightController : MonoBehaviour
{
    private Light[] roomLights;

    [Header("Exclude (Intel Room Lights)")]
    public Light[] excludedLights;

    void Start()
    {
        roomLights = GetComponentsInChildren<Light>();
    }

    // ✅ OLD (Room 1)
    public void TurnOffLights()
    {
        foreach (Light l in roomLights)
            l.enabled = false;
    }

    // ✅ OLD (Room 1)
    public void TurnOnLights()
    {
        foreach (Light l in roomLights)
            l.enabled = true;
    }

    // ✅ NEW (Room 2)
    public void TurnOffLightsExceptIntel()
    {
        foreach (Light l in roomLights)
        {
            if (IsExcluded(l)) continue;
            l.enabled = false;
        }
    }

    // ✅ CHECK CONDITION (IMPORTANT)
    public bool AreLightsOff()
    {
        foreach (Light l in roomLights)
        {
            if (IsExcluded(l)) continue;

            if (l.enabled)
                return false;
        }
        return true;
    }

    bool IsExcluded(Light l)
    {
        foreach (Light ex in excludedLights)
        {
            if (l == ex)
                return true;
        }
        return false;
    }
}