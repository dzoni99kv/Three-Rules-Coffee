using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PauseMenuController : MonoBehaviour
{
    [Header("Assign in Inspector")]
    public GameObject menuPanel;  
    public Button pauseButton;
    public Button resumeButton;
    public Button tutorialButton;
    public Button exitButton;

    [Header("Settings")]
    public string mainMenuSceneName = "MainMenu"; 
    public GameObject tutorialPanelInScene; 
    public KeyCode toggleKey = KeyCode.Escape;

    bool isPaused = false;
    float prevTimeScale = 1f;

    void Awake()
    {
        if (pauseButton)    pauseButton.onClick.AddListener(TogglePause);
        if (resumeButton)   resumeButton.onClick.AddListener(Resume);
        if (tutorialButton) tutorialButton.onClick.AddListener(ToggleTutorial);
        if (exitButton)     exitButton.onClick.AddListener(ExitToMainMenu);
        HideMenu();
        if (tutorialPanelInScene) tutorialPanelInScene.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(toggleKey))
        {
            if (isPaused && tutorialPanelInScene && tutorialPanelInScene.activeSelf)
            {
                ToggleTutorial();
            }
            else
            {
                TogglePause();
            }
        }
    }

    public void TogglePause()
    {
        if (isPaused) Resume();
        else Pause();
    }

    public void Pause()
    {
        if (isPaused) return;
        isPaused = true;
        prevTimeScale = Time.timeScale;
        Time.timeScale = 0f;
        AudioListener.pause = true;
        ShowMenu();
    }

    public void Resume()
    {
        if (!isPaused) return;
        isPaused = false;
        Time.timeScale = prevTimeScale <= 0f ? 1f : prevTimeScale;
        AudioListener.pause = false;
        HideMenu();
        if (tutorialPanelInScene) tutorialPanelInScene.SetActive(false);
    }
    public void ToggleTutorial()
    {
        if (!tutorialPanelInScene) return;

        bool newState = !tutorialPanelInScene.activeSelf;
        tutorialPanelInScene.SetActive(newState);
        if (newState)
        {
            if (!isPaused) Pause(); 
        }
    }

    public void ExitToMainMenu()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        if (tutorialPanelInScene) tutorialPanelInScene.SetActive(false);
        SceneManager.LoadScene(mainMenuSceneName);
    }

    void ShowMenu()
    {
        if (menuPanel) menuPanel.SetActive(true);
    }

    void HideMenu()
    {
        if (menuPanel) menuPanel.SetActive(false);
    }
}
