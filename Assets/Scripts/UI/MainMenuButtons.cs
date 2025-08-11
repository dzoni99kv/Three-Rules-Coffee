using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    [Header("Scenes")]
    public string playSceneName = "SampleScene";

    [Header("UI")]
    public GameObject tutorialPanel;
    public GameObject soundPanel;
    public Slider volumeSlider;

    void Start()
    {
        if (volumeSlider)
        {
            float v = SoundManager.Instance ? SoundManager.Instance.GetVolume() : 0.8f;
            volumeSlider.minValue = 0f;
            volumeSlider.maxValue = 1f;
            volumeSlider.value = v;
            volumeSlider.onValueChanged.AddListener(OnSliderChanged);
        }

        if (soundPanel) soundPanel.SetActive(false);
        if (tutorialPanel) tutorialPanel.SetActive(false);
    }

    public void OnPlay()
    {
        var bgMusic = FindObjectOfType<BackgroundMusic>();
        if (bgMusic != null)
            Destroy(bgMusic.gameObject);
        if (!string.IsNullOrEmpty(playSceneName))
            SceneManager.LoadScene(playSceneName);
    }

    public void OnTutorial()
    {
        if (!tutorialPanel) return;

        bool newState = !tutorialPanel.activeSelf;
        tutorialPanel.SetActive(newState);

        if (newState && soundPanel) soundPanel.SetActive(false);
    }

    public void OnSound()
    {
        if (!soundPanel) return;
        bool newState = !soundPanel.activeSelf;
        soundPanel.SetActive(newState);
        if (newState && tutorialPanel) tutorialPanel.SetActive(false);
    }


    public void OnExit()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    void OnSliderChanged(float v)
    {
        if (SoundManager.Instance)
            SoundManager.Instance.SetVolume(v);
    }
}
