using System.Collections;
using UnityEngine;
using TMPro;

public class GameGuide : MonoBehaviour
{
    public static GameGuide instance;

    [Header("UI")]
    public TextMeshProUGUI objectiveText;
    public CanvasGroup canvasGroup;

    [Header("Timing")]
    public float startDelay = 3f;   // âœ… NEW
    public float fadeSpeed = 3f;
    public float showTime = 3f;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip changeSound;

    [Header("Flicker Effect")]
    public int flickerCount = 3;
    public float flickerSpeed = 0.05f;

    private Coroutine currentRoutine;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        canvasGroup.alpha = 0;

        // âœ… WAIT BEFORE FIRST OBJECTIVE
        StartCoroutine(StartDelayRoutine());
    }

    IEnumerator StartDelayRoutine()
    {
        yield return new WaitForSeconds(startDelay);

        ShowText("Go to Light Panel");
    }

    public void ShowText(string message)
    {
        if (currentRoutine != null)
            StopCoroutine(currentRoutine);

        // ðŸ”Š SOUND
        if (audioSource != null && changeSound != null)
            audioSource.PlayOneShot(changeSound);

        currentRoutine = StartCoroutine(ShowRoutine(message));
    }

    IEnumerator ShowRoutine(string message)
    {
        objectiveText.text = message;

        // Show instantly
        canvasGroup.alpha = 1;

        // Flicker effect
        yield return StartCoroutine(Flicker());

        // Stay visible
        yield return new WaitForSeconds(showTime);

        // Fade OUT
        yield return StartCoroutine(Fade(1, 0));
    }

    IEnumerator Flicker()
    {
        for (int i = 0; i < flickerCount; i++)
        {
            canvasGroup.alpha = 0;
            yield return new WaitForSeconds(flickerSpeed);

            canvasGroup.alpha = 1;
            yield return new WaitForSeconds(flickerSpeed);
        }
    }

    IEnumerator Fade(float start, float end)
    {
        float t = 0;

        while (t < 1)
        {
            t += Time.deltaTime * fadeSpeed;

            canvasGroup.alpha = Mathf.Lerp(start, end, t);

            objectiveText.transform.localScale = Vector3.Lerp(
                Vector3.one * 0.95f,
                Vector3.one,
                t
            );

            yield return null;
        }

        canvasGroup.alpha = end;
    }
}
