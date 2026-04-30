using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager instance;

    public TextMeshProUGUI interactionText;

    void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);

        HideText();
    }

    public void ShowText(string msg)
    {
        interactionText.text = msg;
        interactionText.enabled = true;
        LIGHTUIEvents.OnInteractionPrompt?.Invoke(msg, true);
    }

    public void HideText()
    {
        interactionText.text = "";
        interactionText.enabled = false;
        LIGHTUIEvents.OnInteractionPrompt?.Invoke(string.Empty, false);
    }
}
