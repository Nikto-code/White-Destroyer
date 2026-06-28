using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Система чекпоинтов для сохранения прогресса в игре White Destroyer
/// </summary>
public class CheckpointSystem : MonoBehaviour
{
    [Header("Настройки сохранения")]
    [SerializeField] private bool autoSaveOnCheckpoint = true;
    [SerializeField] private bool restoreHealthAndStamina = true;
    [SerializeField] private float restoreHealthAmount = 100f;
    [SerializeField] private float restoreStaminaAmount = 100f;

    [Header("Референсы")]
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private PlayerStamina playerStamina;

    private Vector3 lastCheckpointPosition;
    private bool hasCheckpoint = false;

    private static CheckpointSystem instance;

    /// <summary>
    /// Singleton экземпляр CheckpointSystem
    /// </summary>
    public static CheckpointSystem Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindAnyObjectByType<CheckpointSystem>();
                if (instance == null)
                {
                    GameObject obj = new GameObject("CheckpointSystem");
                    instance = obj.AddComponent<CheckpointSystem>();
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

        // Загрузка последней позиции чекпоинта
        LoadCheckpointPosition();
    }

    private void Start()
    {
        // Если есть сохраненная позиция, перемещаем игрока туда
        if (hasCheckpoint && playerHealth != null)
        {
            playerHealth.transform.position = lastCheckpointPosition;
        }
    }

    /// <summary>
    /// Активировать чекпоинт
    /// </summary>
    /// <param name="position">Позиция чекпоинта</param>
    public void ActivateCheckpoint(Vector3 position)
    {
        lastCheckpointPosition = position;
        hasCheckpoint = true;

        Debug.Log($"Чекпоинт активирован на позиции: {position}");

        // Авто-сохранение
        if (autoSaveOnCheckpoint)
        {
            SaveCheckpointPosition();
        }

        // Восстановление HP и Stamina
        if (restoreHealthAndStamina && playerHealth != null)
        {
            playerHealth.RestoreHealth(restoreHealthAmount);
        }

        if (restoreHealthAndStamina && playerStamina != null)
        {
            playerStamina.RestoreStamina(restoreStaminaAmount);
        }

        // Уведомление подписчиков
        OnCheckpointActivated?.Invoke(position);
    }

    /// <summary>
    /// Сохранить позицию чекпоинта в PlayerPrefs
    /// </summary>
    private void SaveCheckpointPosition()
    {
        PlayerPrefs.SetFloat("CheckpointX", lastCheckpointPosition.x);
        PlayerPrefs.SetFloat("CheckpointY", lastCheckpointPosition.y);
        PlayerPrefs.SetFloat("CheckpointZ", lastCheckpointPosition.z);
        PlayerPrefs.SetInt("HasCheckpoint", hasCheckpoint ? 1 : 0);
        PlayerPrefs.Save();

        Debug.Log("Позиция чекпоинта сохранена");
    }

    /// <summary>
    /// Загрузить позицию чекпоинта из PlayerPrefs
    /// </summary>
    private void LoadCheckpointPosition()
    {
        if (PlayerPrefs.HasKey("HasCheckpoint") && PlayerPrefs.GetInt("HasCheckpoint") == 1)
        {
            float x = PlayerPrefs.GetFloat("CheckpointX");
            float y = PlayerPrefs.GetFloat("CheckpointY");
            float z = PlayerPrefs.GetFloat("CheckpointZ");

            lastCheckpointPosition = new Vector3(x, y, z);
            hasCheckpoint = true;

            Debug.Log($"Загружена позиция чекпоинта: {lastCheckpointPosition}");
        }
        else
        {
            Debug.Log("Нет сохраненной позиции чекпоинта");
        }
    }

    /// <summary>
    /// Удалить все сохраненные чекпоинты
    /// </summary>
    public void ClearCheckpoints()
    {
        hasCheckpoint = false;
        PlayerPrefs.DeleteKey("CheckpointX");
        PlayerPrefs.DeleteKey("CheckpointY");
        PlayerPrefs.DeleteKey("CheckpointZ");
        PlayerPrefs.DeleteKey("HasCheckpoint");
        PlayerPrefs.Save();

        Debug.Log("Все чекпоинты удалены");
    }

    /// <summary>
    /// Проверить, есть ли активный чекпоинт
    /// </summary>
    /// <returns>true - есть активный чекпоинт</returns>
    public bool HasActiveCheckpoint()
    {
        return hasCheckpoint;
    }

    /// <summary>
    /// Получить позицию последнего чекпоинта
    /// </summary>
    /// <returns>Позиция чекпоинта</returns>
    public Vector3 GetLastCheckpointPosition()
    {
        return lastCheckpointPosition;
    }

    /// <summary>
    /// Событие активации чекпоинта
    /// </summary>
    public event System.Action<Vector3> OnCheckpointActivated;


}

/// <summary>
/// Класс для хранения данных игрока (заглушка, замените на ваш реальный класс)
/// </summary>
[System.Serializable]
public class PlayerHealth
{
    public Transform transform;

    public void RestoreHealth(float amount)
    {
        // Реализация восстановления здоровья
        Debug.Log($"Восстановлено здоровья: {amount}");
    }
}

/// <summary>
/// Класс для хранения данных выносливости игрока (заглушка, замените на ваш реальный класс)
/// </summary>
[System.Serializable]
public class PlayerStamina
{
    public Transform transform;

    public void RestoreStamina(float amount)
    {
        // Реализация восстановления выносливости
        Debug.Log($"Восстановлено выносливости: {amount}");
    }
}
