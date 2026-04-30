using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LIGHTUIController : MonoBehaviour
{
    [Header("Branding")]
    [SerializeField] private string gameTitle = "LIGHT";

    [Header("HUD")]
    [SerializeField] private CanvasGroup hudGroup;
    [SerializeField] private Slider healthSlider;
    [SerializeField] private Image healthFill;
    [SerializeField] private Gradient healthGradient;
    [SerializeField] private TextMeshProUGUI healthValueText;
    [SerializeField] private TextMeshProUGUI keyCountText;
    [SerializeField] private TextMeshProUGUI objectiveText;
    [SerializeField] private TextMeshProUGUI powerStatusText;
    [SerializeField] private TextMeshProUGUI missionTimerText;
    [SerializeField] private float healthLerpSpeed = 8f;

    [Header("Prompt")]
    [SerializeField] private CanvasGroup promptGroup;
    [SerializeField] private TextMeshProUGUI promptText;
    [SerializeField] private float promptFadeSpeed = 12f;

    [Header("Overlays")]
    [SerializeField] private CanvasGroup pauseOverlay;
    [SerializeField] private TextMeshProUGUI pauseTitleText;
    [SerializeField] private CanvasGroup gameOverOverlay;
    [SerializeField] private CanvasGroup missionCompleteOverlay;

    private float targetHealthValue = 100f;
    private float maxHealthValue = 100f;
    private bool promptVisible;
    private bool isPaused;
    private bool runTimer = true;
    private float missionElapsedTime;

    private void OnEnable()
    {
        LIGHTUIEvents.OnHealthChanged += HandleHealthChanged;
        LIGHTUIEvents.OnKeyCountChanged += HandleKeyCountChanged;
        LIGHTUIEvents.OnObjectiveChanged += HandleObjectiveChanged;
        LIGHTUIEvents.OnPowerChanged += HandlePowerChanged;
        LIGHTUIEvents.OnInteractionPrompt += HandlePrompt;
        LIGHTUIEvents.OnPauseChanged += HandlePause;
        LIGHTUIEvents.OnGameOver += HandleGameOver;
        LIGHTUIEvents.OnMissionComplete += HandleMissionComplete;
    }

    private void OnDisable()
    {
        LIGHTUIEvents.OnHealthChanged -= HandleHealthChanged;
        LIGHTUIEvents.OnKeyCountChanged -= HandleKeyCountChanged;
        LIGHTUIEvents.OnObjectiveChanged -= HandleObjectiveChanged;
        LIGHTUIEvents.OnPowerChanged -= HandlePowerChanged;
        LIGHTUIEvents.OnInteractionPrompt -= HandlePrompt;
        LIGHTUIEvents.OnPauseChanged -= HandlePause;
        LIGHTUIEvents.OnGameOver -= HandleGameOver;
        LIGHTUIEvents.OnMissionComplete -= HandleMissionComplete;
    }

    private void Start()
    {
        HandleObjectiveChanged("Infiltrate the facility and restore LIGHT control.");
        HandlePowerChanged(false);
        HandleKeyCountChanged(0);
        HandlePrompt(string.Empty, false);
        SetOverlayState(pauseOverlay, false);
        SetOverlayState(gameOverOverlay, false);
        SetOverlayState(missionCompleteOverlay, false);

        if (pauseTitleText != null)
        {
            pauseTitleText.text = gameTitle + " | PAUSED";
        }
    }

    private void Update()
    {
        UpdateHealthBar();
        UpdatePromptFade();
        UpdateTimer();
        HandlePauseInput();
    }

    private void HandlePauseInput()
    {
        if (!Input.GetKeyDown(KeyCode.Escape))
            return;

        if (gameOverOverlay != null && gameOverOverlay.alpha > 0.9f)
            return;

        if (missionCompleteOverlay != null && missionCompleteOverlay.alpha > 0.9f)
            return;

        LIGHTUIEvents.OnPauseChanged?.Invoke(!isPaused);
    }

    private void UpdateTimer()
    {
        if (!runTimer)
            return;

        missionElapsedTime += Time.unscaledDeltaTime;

        if (missionTimerText == null)
            return;

        int totalSeconds = Mathf.FloorToInt(missionElapsedTime);
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;
        missionTimerText.text = $"TIME  {minutes:00}:{seconds:00}";
    }

    private void UpdateHealthBar()
    {
        if (healthSlider == null)
            return;

        healthSlider.value = Mathf.Lerp(healthSlider.value, targetHealthValue, Time.unscaledDeltaTime * healthLerpSpeed);
        float ratio = Mathf.Clamp01(healthSlider.maxValue > 0f ? healthSlider.value / healthSlider.maxValue : 0f);

        if (healthFill != null)
            healthFill.color = healthGradient.Evaluate(ratio);

        if (healthValueText != null)
            healthValueText.text = $"HP {Mathf.CeilToInt(healthSlider.value)}";
    }

    private void UpdatePromptFade()
    {
        if (promptGroup == null)
            return;

        float target = promptVisible ? 1f : 0f;
        promptGroup.alpha = Mathf.MoveTowards(promptGroup.alpha, target, promptFadeSpeed * Time.unscaledDeltaTime);
        promptGroup.blocksRaycasts = promptGroup.alpha > 0.01f;
        promptGroup.interactable = promptGroup.alpha > 0.99f;
    }

    private void HandleHealthChanged(float current, float maximum)
    {
        maxHealthValue = Mathf.Max(1f, maximum);
        targetHealthValue = Mathf.Clamp(current, 0f, maxHealthValue);

        if (healthSlider == null)
            return;

        if (!Mathf.Approximately(healthSlider.maxValue, maxHealthValue))
            healthSlider.maxValue = maxHealthValue;

        if (Mathf.Approximately(healthSlider.value, 0f))
            healthSlider.value = targetHealthValue;
    }

    private void HandleKeyCountChanged(int count)
    {
        if (keyCountText != null)
            keyCountText.text = $"KEYS  {count:00}";
    }

    private void HandleObjectiveChanged(string objective)
    {
        if (objectiveText != null)
            objectiveText.text = objective;
    }

    private void HandlePowerChanged(bool powerOff)
    {
        if (powerStatusText == null)
            return;

        powerStatusText.text = powerOff ? "POWER  OFFLINE" : "POWER  ONLINE";
        powerStatusText.color = powerOff ? new Color(1f, 0.45f, 0.4f) : new Color(0.45f, 1f, 0.6f);
    }

    private void HandlePrompt(string message, bool visible)
    {
        promptVisible = visible;
        if (promptText != null)
            promptText.text = message;
    }

    private void HandlePause(bool paused)
    {
        isPaused = paused;
        SetOverlayState(pauseOverlay, paused);

        Time.timeScale = paused ? 0f : 1f;
        Cursor.lockState = paused ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = paused;
    }

    private void HandleGameOver()
    {
        runTimer = false;
        SetOverlayState(gameOverOverlay, true);
        if (hudGroup != null)
            hudGroup.alpha = 0.7f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void HandleMissionComplete()
    {
        runTimer = false;
        SetOverlayState(missionCompleteOverlay, true);
        if (hudGroup != null)
            hudGroup.alpha = 0.7f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private static void SetOverlayState(CanvasGroup group, bool active)
    {
        if (group == null)
            return;

        group.alpha = active ? 1f : 0f;
        group.blocksRaycasts = active;
        group.interactable = active;
    }
}
