using UnityEngine;
using UnityEngine.SceneManagement;

public class LIGHTMenuManager : MonoBehaviour
{
    public static LIGHTMenuManager Instance { get; private set; }

    [Header("Scene Names")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";
    [SerializeField] private string gameplaySceneName = "MAIN SCENE";

    [Header("UI Panels")]
    [SerializeField] private CanvasGroup mainMenuPanel;
    [SerializeField] private CanvasGroup pausePanel;
    [SerializeField] private CanvasGroup gameCompletedPanel;

    [Header("Runtime")]
    [SerializeField] private bool lockCursorDuringGameplay = true;

    private bool isPaused;
    private bool isCompleted;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        SetPanel(mainMenuPanel, IsCurrentScene(mainMenuSceneName));
        SetPanel(pausePanel, false);
        SetPanel(gameCompletedPanel, false);

        isPaused = false;
        isCompleted = false;
        Time.timeScale = 1f;

        if (lockCursorDuringGameplay && IsCurrentScene(gameplaySceneName))
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    private void OnEnable()
    {
        LIGHTUIEvents.OnMissionComplete += HandleMissionComplete;
    }

    private void OnDisable()
    {
        LIGHTUIEvents.OnMissionComplete -= HandleMissionComplete;
    }

    private void Update()
    {
        if (!IsCurrentScene(gameplaySceneName) || isCompleted)
            return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    public void StartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(gameplaySceneName);
    }

    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f;
        SetPanel(pausePanel, true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;
        SetPanel(pausePanel, false);

        if (lockCursorDuringGameplay)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }

    public void ExitGame()
    {
        Time.timeScale = 1f;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void ShowGameCompleted()
    {
        isCompleted = true;
        Time.timeScale = 0f;
        SetPanel(gameCompletedPanel, true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void HandleMissionComplete()
    {
        ShowGameCompleted();
    }

    private static void SetPanel(CanvasGroup panel, bool visible)
    {
        if (panel == null)
            return;

        panel.alpha = visible ? 1f : 0f;
        panel.interactable = visible;
        panel.blocksRaycasts = visible;
    }

    private static bool IsCurrentScene(string sceneName)
    {
        return SceneManager.GetActiveScene().name == sceneName;
    }
}
