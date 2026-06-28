using UnityEngine;
using UnityEngine.Audio;

public class SettingsManager : MonoBehaviour
{
    public static SettingsManager Instance { get; private set; }

    public AudioMixer audioMixer;

    [Header("Audio")]
    public float masterVolume = 1f;
    public float musicVolume = 0.8f;
    public float sfxVolume = 0.8f;

    [Header("Graphics")]
    public int resolutionWidth = 1920;
    public int resolutionHeight = 1080;
    public bool fullscreen = true;
    public int qualityLevel = 2;
    public bool vsyncEnabled = false;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        LoadSettings();
    }

    public void LoadSettings()
    {
        masterVolume = PlayerPrefs.GetFloat("MasterVolume", 1f);
        musicVolume = PlayerPrefs.GetFloat("MusicVolume", 0.8f);
        sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 0.8f);
        fullscreen = PlayerPrefs.GetInt("Fullscreen", 1) == 1;
        qualityLevel = PlayerPrefs.GetInt("QualityLevel", 2);
        vsyncEnabled = PlayerPrefs.GetInt("VSync", 0) == 1;

        resolutionWidth = PlayerPrefs.GetInt("ResolutionWidth", Screen.currentResolution.width);
        resolutionHeight = PlayerPrefs.GetInt("ResolutionHeight", Screen.currentResolution.height);

        ApplySettings();
    }

    public void SaveSettings()
    {
        PlayerPrefs.SetFloat("MasterVolume", masterVolume);
        PlayerPrefs.SetFloat("MusicVolume", musicVolume);
        PlayerPrefs.SetFloat("SFXVolume", sfxVolume);
        PlayerPrefs.SetInt("Fullscreen", fullscreen ? 1 : 0);
        PlayerPrefs.SetInt("QualityLevel", qualityLevel);
        PlayerPrefs.SetInt("VSync", vsyncEnabled ? 1 : 0);
        PlayerPrefs.SetInt("ResolutionWidth", resolutionWidth);
        PlayerPrefs.SetInt("ResolutionHeight", resolutionHeight);
        PlayerPrefs.Save();
    }

    public void ApplySettings()
    {
        ApplyVolume();
        ApplyGraphics();
    }

    public void ApplyVolume()
    {
        if (audioMixer == null) return;
        audioMixer.SetFloat("MasterVolume", Mathf.Log10(Mathf.Max(masterVolume, 0.0001f)) * 20);
        audioMixer.SetFloat("MusicVolume", Mathf.Log10(Mathf.Max(musicVolume, 0.0001f)) * 20);
        audioMixer.SetFloat("SFXVolume", Mathf.Log10(Mathf.Max(sfxVolume, 0.0001f)) * 20);
    }

    public void ApplyGraphics()
    {
        QualitySettings.SetQualityLevel(qualityLevel, false);
        QualitySettings.vSyncCount = vsyncEnabled ? 1 : 0;
        Screen.SetResolution(resolutionWidth, resolutionHeight, fullscreen);
    }

    public void SetMasterVolume(float value)
    {
        masterVolume = Mathf.Clamp01(value);
        if (audioMixer != null)
            audioMixer.SetFloat("MasterVolume", Mathf.Log10(Mathf.Max(masterVolume, 0.0001f)) * 20);
        PlayerPrefs.SetFloat("MasterVolume", masterVolume);
    }

    public void SetMusicVolume(float value)
    {
        musicVolume = Mathf.Clamp01(value);
        if (audioMixer != null)
            audioMixer.SetFloat("MusicVolume", Mathf.Log10(Mathf.Max(musicVolume, 0.0001f)) * 20);
        PlayerPrefs.SetFloat("MusicVolume", musicVolume);
    }

    public void SetSFXVolume(float value)
    {
        sfxVolume = Mathf.Clamp01(value);
        if (audioMixer != null)
            audioMixer.SetFloat("SFXVolume", Mathf.Log10(Mathf.Max(sfxVolume, 0.0001f)) * 20);
        PlayerPrefs.SetFloat("SFXVolume", sfxVolume);
    }

    public void SetResolution(int width, int height)
    {
        resolutionWidth = width;
        resolutionHeight = height;
        Screen.SetResolution(width, height, fullscreen);
        PlayerPrefs.SetInt("ResolutionWidth", width);
        PlayerPrefs.SetInt("ResolutionHeight", height);
    }

    public void SetFullscreen(bool value)
    {
        fullscreen = value;
        Screen.SetResolution(resolutionWidth, resolutionHeight, value);
        PlayerPrefs.SetInt("Fullscreen", value ? 1 : 0);
    }

    public void SetQualityLevel(int level)
    {
        qualityLevel = Mathf.Clamp(level, 0, 3);
        QualitySettings.SetQualityLevel(qualityLevel, false);
        PlayerPrefs.SetInt("QualityLevel", qualityLevel);
    }

    public void SetVSync(bool enabled)
    {
        vsyncEnabled = enabled;
        QualitySettings.vSyncCount = enabled ? 1 : 0;
        PlayerPrefs.SetInt("VSync", enabled ? 1 : 0);
    }
}
