using System.Collections;
using UnityEngine;

public class MainMenuIntroDelay : MonoBehaviour
{
    [SerializeField] private CanvasGroup menuPanel;
    [SerializeField] private float showAfterSeconds = 5f;

    private void Start()
    {
        StartCoroutine(ShowMenu());
    }

    private IEnumerator ShowMenu()
    {
        yield return new WaitForSeconds(showAfterSeconds);
        menuPanel.alpha = 1f;
        menuPanel.interactable = true;
        menuPanel.blocksRaycasts = true;
    }
}
