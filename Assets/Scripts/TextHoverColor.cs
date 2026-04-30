using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class TextHoverColor : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private TextMeshProUGUI targetText;
    [SerializeField] private Color normalColor = new Color32(255, 201, 74, 255);   // #FFC94A
    [SerializeField] private Color hoverColor = new Color32(127, 255, 212, 255);   // #7FFFD4

    private void Reset()
    {
        if (targetText == null)
            targetText = GetComponentInChildren<TextMeshProUGUI>();
    }

    private void Start()
    {
        if (targetText != null)
            targetText.color = normalColor;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (targetText != null)
            targetText.color = hoverColor;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (targetText != null)
            targetText.color = normalColor;
    }
}
