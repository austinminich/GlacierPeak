using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    [SerializeField] private AudioMixerGroup _master, _sfx, _music, _dialogue, _ambient;

    private const float DEFAULT_VOLUME = 0.5f;

    public static SettingsManager Instance { get; private set; }

    void Awake()
    {
        if (Instance != null) {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(this);
    }

    void Start()
    {
        LoadAudioSettings();
        LoadGraphicSettings();
    }

    public void LoadAudioSettings()
    {
        // Load from PlayerPrefs
        float master = PlayerPrefs.GetFloat("MasterVolume", DEFAULT_VOLUME);
        float sfx = PlayerPrefs.GetFloat("SFXVolume", DEFAULT_VOLUME);
        float music = PlayerPrefs.GetFloat("MusicVolume", DEFAULT_VOLUME);
        float dialogue = PlayerPrefs.GetFloat("DialogueVolume", DEFAULT_VOLUME);
        float ambient = PlayerPrefs.GetFloat("AmbientVolume", DEFAULT_VOLUME);

        ApplyAudioSettings(master, sfx, music, dialogue, ambient);
    }

    public void SaveAudioSettings(float master, float sfx, float music, float dialogue, float ambient)
    {
        PlayerPrefs.SetFloat("MasterVolume", master);
        PlayerPrefs.SetFloat("SFXVolume", sfx);
        PlayerPrefs.SetFloat("MusicVolume", music);
        PlayerPrefs.SetFloat("DialogueVolume", dialogue);
        PlayerPrefs.SetFloat("AmbientVolume", ambient);
        PlayerPrefs.Save();
        Debug.Log("Saved Audio settings.");
    }

    public void ApplyAudioSettings(float master, float sfx, float music, float dialogue, float ambient)
    {
        AudioManager.Instance.SetGrpVolume("MasterVolume", master);
        AudioManager.Instance.SetGrpVolume("SFXVolume", sfx);
        AudioManager.Instance.SetGrpVolume("MusicVolume", music);
        AudioManager.Instance.SetGrpVolume("DialogueVolume", dialogue);
        AudioManager.Instance.SetGrpVolume("AmbientVolume", ambient);
        Debug.Log("Applied player audio settings.");
    }

    public void LoadGraphicSettings()
    {
        // TODO: 
        // quality
        // resolution
        // window type (borderless window, fullscreen, windowed)
        // Any additional settings?
    }

    public void ApplyGraphicSettings()
    {

    }

    public void SaveGraphicSettings(int resOption, int qualityOption, int windowMode)
    {
        PlayerPrefs.SetInt("ResolutionIndex", resOption);
        PlayerPrefs.SetInt("QualityIndex", qualityOption);
        PlayerPrefs.SetInt("DisplayModeIndex", windowMode);
        PlayerPrefs.Save();
    }
}
