using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    [Header("UI")]
    public GameObject panel;      
    public Text reasonText;     
    public Button restartButton;
    public Button exitButton;

    [Header("Config")]
    public string mainMenuSceneName = "MainMenu";

    bool isGameOver;
    bool timerActive;
    float timerLeft;

    void Awake()
    {
        if (panel) panel.SetActive(false);
        if (restartButton) restartButton.onClick.AddListener(Restart);
        if (exitButton) exitButton.onClick.AddListener(Exit);
    }

    void Update()
    {
        if (!timerActive || isGameOver) return;
        timerLeft -= Time.unscaledDeltaTime; 
        if (timerLeft <= 0f) Trigger("Time’s up (30s)!");
    }

    public void StartTimer(float seconds)
    {
        timerActive = true;
        timerLeft = seconds;
    }

    public void StopTimer()
    {
        timerActive = false;
    }

    public void Trigger(string reason)
    {
        if (isGameOver) return;
        isGameOver = true;
        timerActive = false;

        if (panel) panel.SetActive(true);
        if (reasonText) reasonText.text = reason;

        Time.timeScale = 0f;
        AudioListener.pause = true;
    }

    void Restart()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void Exit()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        SceneManager.LoadScene(mainMenuSceneName);
    }
}
