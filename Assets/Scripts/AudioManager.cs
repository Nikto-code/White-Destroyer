using UnityEngine;
using UnityEngine.Audio;

/// <summary>
/// Система управления звуком и музыкой в игре White Destroyer
/// </summary>
public class AudioManager : MonoBehaviour
{
    [Header("Audio Mixer")]
    [SerializeField] private AudioMixer audioMixer;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource effectsSource;

    [Header("Звуковые эффекты")]
    [SerializeField] private AudioClip attackSound;
    [SerializeField] private AudioClip magicSound;
    [SerializeField] private AudioClip stepSound;
    [SerializeField] private AudioClip escapeSound;

    [Header("Музыка для локаций")]
    [SerializeField] private AudioClip[] locationMusics;

    private int currentMusicIndex = -1;
    private static AudioManager instance;

    /// <summary>
    /// Singleton экземпляр AudioManager
    /// </summary>
    public static AudioManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindAnyObjectByType<AudioManager>();
                if (instance == null)
                {
                    GameObject obj = new GameObject("AudioManager");
                    instance = obj.AddComponent<AudioManager>();
                }
            }
            return instance;
        }
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        // Инициализация громкости по умолчанию
        SetMasterVolume(PlayerPrefs.GetFloat("MasterVolume", 1f));
        SetMusicVolume(PlayerPrefs.GetFloat("MusicVolume", 0.7f));
        SetEffectsVolume(PlayerPrefs.GetFloat("EffectsVolume", 0.8f));
    }

    /// <summary>
    /// Воспроизвести звук атаки
    /// </summary>
    public void PlayAttackSound()
    {
        if (attackSound != null && effectsSource != null)
        {
            effectsSource.PlayOneShot(attackSound);
        }
    }

    /// <summary>
    /// Воспроизвести звук магии
    /// </summary>
    public void PlayMagicSound()
    {
        if (magicSound != null && effectsSource != null)
        {
            effectsSource.PlayOneShot(magicSound);
        }
    }

    /// <summary>
    /// Воспроизвести звук шагов
    /// </summary>
    public void PlayStepSound()
    {
        if (stepSound != null && effectsSource != null)
        {
            effectsSource.PlayOneShot(stepSound);
        }
    }

    /// <summary>
    /// Воспроизвести звук побега
    /// </summary>
    public void PlayEscapeSound()
    {
        if (escapeSound != null && effectsSource != null)
        {
            effectsSource.PlayOneShot(escapeSound);
        }
    }

    /// <summary>
    /// Переключить музыку для указанной локации
    /// </summary>
    /// <param name="locationIndex">Индекс локации (0-4)</param>
    public void ChangeMusicForLocation(int locationIndex)
    {
        if (locationIndex < 0 || locationIndex >= locationMusics.Length)
        {
            Debug.LogWarning("Неверный индекс локации!");
            return;
        }

        // Если уже играет эта музыка, ничего не делаем
        if (currentMusicIndex == locationIndex && musicSource.isPlaying)
        {
            return;
        }

        currentMusicIndex = locationIndex;

        if (musicSource != null && locationMusics[locationIndex] != null)
        {
            musicSource.clip = locationMusics[locationIndex];
            musicSource.Play();
        }
    }

    /// <summary>
    /// Установить громкость мастера
    /// </summary>
    /// <param name="volume">Значение громкости (0-1)</param>
    public void SetMasterVolume(float volume)
    {
        if (audioMixer != null)
        {
            audioMixer.SetFloat("MasterVolume", Mathf.Log10(volume) * 20);
            PlayerPrefs.SetFloat("MasterVolume", volume);
        }
    }

    /// <summary>
    /// Установить громкость музыки
    /// </summary>
    /// <param name="volume">Значение громкости (0-1)</param>
    public void SetMusicVolume(float volume)
    {
        if (audioMixer != null)
        {
            audioMixer.SetFloat("MusicVolume", Mathf.Log10(volume) * 20);
            PlayerPrefs.SetFloat("MusicVolume", volume);
        }
    }

    /// <summary>
    /// Установить громкость эффектов
    /// </summary>
    /// <param name="volume">Значение громкости (0-1)</param>
    public void SetEffectsVolume(float volume)
    {
        if (audioMixer != null)
        {
            audioMixer.SetFloat("EffectsVolume", Mathf.Log10(volume) * 20);
            PlayerPrefs.SetFloat("EffectsVolume", volume);
        }
    }

    /// <summary>
    /// Получить текущую громкость мастера
    /// </summary>
    /// <returns>Значение громкости (0-1)</returns>
    public float GetMasterVolume()
    {
        if (audioMixer != null)
        {
            audioMixer.GetFloat("MasterVolume", out float volume);
            return Mathf.Pow(10, volume / 20);
        }
        return 1f;
    }

    /// <summary>
    /// Получить текущую громкость музыки
    /// </summary>
    /// <returns>Значение громкости (0-1)</returns>
    public float GetMusicVolume()
    {
        if (audioMixer != null)
        {
            audioMixer.GetFloat("MusicVolume", out float volume);
            return Mathf.Pow(10, volume / 20);
        }
        return 0.7f;
    }

    /// <summary>
    /// Получить текущую громкость эффектов
    /// </summary>
    /// <returns>Значение громкости (0-1)</returns>
    public float GetEffectsVolume()
    {
        if (audioMixer != null)
        {
            audioMixer.GetFloat("EffectsVolume", out float volume);
            return Mathf.Pow(10, volume / 20);
        }
        return 0.8f;
    }

    /// <summary>
    /// Пауза/возобновление музыки
    /// </summary>
    /// <param name="isPaused">true - пауза, false - возобновление</param>
    public void SetMusicPaused(bool isPaused)
    {
        if (musicSource != null)
        {
            if (isPaused)
            {
                musicSource.Pause();
            }
            else
            {
                musicSource.UnPause();
            }
        }
    }

    /// <summary>
    /// Остановить все звуки
    /// </summary>
    public void StopAllSounds()
    {
        if (musicSource != null) musicSource.Stop();
        if (effectsSource != null) effectsSource.Stop();
    }
}
