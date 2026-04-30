using System.Collections.Generic;
using UnityEngine;

public class KeyInventory : MonoBehaviour
{
    public static KeyInventory instance;

    private readonly HashSet<string> keys = new HashSet<string>();

    void Awake()
    {
        instance = this;
        keys.Clear();
        LIGHTUIEvents.OnKeyCountChanged?.Invoke(keys.Count);
    }

    public void AddKey(string keyID)
    {
        if (keys.Add(keyID))
            LIGHTUIEvents.OnKeyCountChanged?.Invoke(keys.Count);
    }

    public bool HasKey(string keyID)
    {
        return keys.Contains(keyID);
    }
}
