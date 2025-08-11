using UnityEngine;
using System.Collections;

public class GameRulesManager : MonoBehaviour
{
    [Header("Station")]
    public CoffeeStationController station; 

    [Header("Round Flow")]
    public NPCSpawner spawner;        
    public CanvasGroup fadeOverlay;   
    public float preFadePause = 0.35f;
    public float fadeTime = 0.25f;
    public float nextSpawnDelay = 1.0f;

    void Awake()
    {
        if (!station)  station  = FindObjectOfType<CoffeeStationController>(true);
        if (!spawner)  spawner  = FindObjectOfType<NPCSpawner>(true);
    }

    public void SoftRestartFromUIButton()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;

        StartCoroutine(RestartRoundFlow());
    }

    IEnumerator RestartRoundFlow()
    {
        yield return new WaitForSeconds(preFadePause);

        yield return StartCoroutine(FadeTo(1f, fadeTime));

        if (spawner) spawner.SetEnabled(false);
        if (spawner) spawner.DespawnAll();

        if (station)
        {
            station.OpenStation(false);
            station.ResetCup();         
        }

        if (spawner) yield return StartCoroutine(spawner.SpawnAfterDelay(nextSpawnDelay));
        if (spawner) spawner.SetEnabled(true);

        yield return StartCoroutine(FadeTo(0f, fadeTime));
    }

    IEnumerator FadeTo(float target, float duration)
    {
        if (!fadeOverlay) yield break;
        fadeOverlay.blocksRaycasts = true;

        float start = fadeOverlay.alpha;
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(t / duration);
            fadeOverlay.alpha = Mathf.Lerp(start, target, k);
            yield return null;
        }

        fadeOverlay.alpha = target;
        fadeOverlay.blocksRaycasts = target >= 0.99f;
    }
}
