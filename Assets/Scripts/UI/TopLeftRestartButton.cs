using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class TopLeftRestartButton : MonoBehaviour
{
    [Header("Optional")]
    public Button button;                 
    public float delaySeconds = 0.2f;     
    GameRulesManager rules;
    void Awake()
    {
        if (!button) button = GetComponent<Button>();
        if (button) button.onClick.AddListener(OnRestartClicked);
        gameObject.SetActive(false);   
        rules = FindObjectOfType<GameRulesManager>(true);
    }
    public void ShowAfterServe(){gameObject.SetActive(true);if (button) button.interactable = true; }

    public void OnRestartClicked()
    {
        if (button) button.interactable = false; 
        Time.timeScale = 1f;
        AudioListener.pause = false;
        StartCoroutine(RestartFlow());
    }

    IEnumerator RestartFlow()
    {
        yield return new WaitForSecondsRealtime(delaySeconds);
        if (rules != null)
        {
            rules.SoftRestartFromUIButton();
        }
        else
        {
            Scene scene = SceneManager.GetActiveScene();
            SceneManager.LoadScene(scene.name);
        }
    }
}
