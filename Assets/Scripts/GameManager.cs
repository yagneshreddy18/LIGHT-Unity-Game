using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public bool powerOff = false;
    public bool finalDoorActivated = false;
    public bool gameCompleted = false;

    [Header("Enemy Control")]
    public GameObject enemy2;

    void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        if (enemy2 != null)
            enemy2.SetActive(false);

        LIGHTUIEvents.OnPowerChanged?.Invoke(powerOff);
        LIGHTUIEvents.OnObjectiveChanged?.Invoke("Infiltrate and search for the control route.");
    }

    public void TurnOffPower()
    {
        powerOff = true;
        LIGHTUIEvents.OnPowerChanged?.Invoke(powerOff);
        LIGHTUIEvents.OnObjectiveChanged?.Invoke("Power disabled. Reach the final door.");
    }

    public void TurnOnPower()
    {
        powerOff = false;
        LIGHTUIEvents.OnPowerChanged?.Invoke(powerOff);
    }

    public void ActivateFinalDoor()
    {
        finalDoorActivated = true;
        LIGHTUIEvents.OnObjectiveChanged?.Invoke("Final door unlocked. Extract now.");
        Debug.Log("FINAL DOOR ACTIVATED");
    }

    public void ActivateEnemy2()
    {
        if (enemy2 != null)
            enemy2.SetActive(true);
    }

    public void GameOver()
    {
        if (gameCompleted)
            return;

        Debug.Log("GAME OVER");
        Time.timeScale = 0f;
        LIGHTUIEvents.OnGameOver?.Invoke();
    }

    public void CompleteGame()
    {
        if (gameCompleted)
            return;

        gameCompleted = true;
        if (GameGuide.instance != null)
            GameGuide.instance.ShowText("Intel secured. Mission complete");

        Debug.Log("MISSION COMPLETE");
        Time.timeScale = 0f;
        LIGHTUIEvents.OnMissionComplete?.Invoke();
    }
}
