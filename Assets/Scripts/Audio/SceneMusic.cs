using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneMusic : MonoBehaviour
{
    public static SceneMusic Instance;

    [Header("Scene names")]
    public string mainMenuScene = "MainMenu";
    public string gameplayScene = "SampleScene";

    [Header("Clips")]
    public AudioClip mainMenuClip;
    public AudioClip gameplayClip;

    [Header("Settings")]
    public float masterVolume = 1f;   
    public float fadeSeconds = 0.75f;  

    AudioSource src;
    string currentScene = "";

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        src = gameObject.AddComponent<AudioSource>();
        src.loop = true;
        src.playOnAwake = false;
        src.volume = 0f;

        currentScene = SceneManager.GetActiveScene().name;
        PlayForScene(currentScene, instant:true);

        SceneManager.activeSceneChanged += OnActiveSceneChanged;
    }

    void OnDestroy()
    {
        if (Instance == this) SceneManager.activeSceneChanged -= OnActiveSceneChanged;
    }

    void OnActiveSceneChanged(Scene oldScene, Scene newScene)
    {
        currentScene = newScene.name;
        PlayForScene(currentScene, instant:false);
    }

    void PlayForScene(string sceneName, bool instant)
    {
        AudioClip target = null;

        if (sceneName == mainMenuScene)      target = mainMenuClip;
        else if (sceneName == gameplayScene) target = gameplayClip;
        else                                  target = null;

        if (target == src.clip)
        {
            if (!src.isPlaying) src.Play();
            StopAllCoroutines();
            StartCoroutine(FadeTo(masterVolume, instant ? 0f : fadeSeconds));
            return;
        }

        StopAllCoroutines();
        StartCoroutine(SwapClip(target, instant ? 0f : fadeSeconds));
    }

    IEnumerator SwapClip(AudioClip newClip, float fadeTime)
    {
        yield return FadeTo(0f, fadeTime);

        if (newClip == null)
        {
            src.Stop();
            src.clip = null;
            yield break;
        }

        src.clip = newClip;
        src.Play();

        
        yield return FadeTo(masterVolume, fadeTime);
    }

    IEnumerator FadeTo(float target, float time)
    {
        if (time <= 0f) { src.volume = target; yield break; }

        float start = src.volume;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.unscaledDeltaTime / time; 
            src.volume = Mathf.Lerp(start, target, t);
            yield return null;
        }
        src.volume = target;
    }
}
