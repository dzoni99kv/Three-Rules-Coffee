using UnityEngine;
using UnityEngine.Audio;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    [Header("Optional: use an AudioMixer")]
    public AudioMixer mixer;                  
    public string exposedParam = "MasterVol";  

    const string PREF_KEY = "master_volume";  
    float _volume = 1f;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        _volume = PlayerPrefs.GetFloat(PREF_KEY, 0.8f);
        ApplyVolume(_volume);
    }

    public float GetVolume() => _volume;

    public void SetVolume(float v)     
    {
        _volume = Mathf.Clamp01(v);
        PlayerPrefs.SetFloat(PREF_KEY, _volume);
        ApplyVolume(_volume);
    }

    void ApplyVolume(float v)
    {
        if (mixer != null)
        {
            float dB = (v > 0.0001f) ? Mathf.Log10(v) * 20f : -80f;
            mixer.SetFloat(exposedParam, dB);
        }
        else
        {
            AudioListener.volume = v;
        }
    }
}
