using UnityEngine;
using System.Collections.Generic;

public class AchievementSystem : MonoBehaviour
{
    public static AchievementSystem Instance { get; private set; }

    private HashSet<string> _unlocked = new HashSet<string>();

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        LoadUnlocked();
    }

    public bool IsUnlocked(string id) => _unlocked.Contains(id);

    public void TryUnlock(string id, string name)
    {
        if (_unlocked.Contains(id)) return;
        _unlocked.Add(id);
        SaveUnlocked();

        string msg = $"Достижение получено: {name}!";
        Debug.Log($"[Achievement] {msg}");
        if (UIManager.Instance != null)
            UIManager.Instance.ShowMessage(msg, 5f);
    }

    public void CheckFirstVictory(StatsManager stats)
    {
        if (stats.wins >= 1) TryUnlock("novice", "Новичок");
    }

    public void CheckWarrior(StatsManager stats)
    {
        if (stats.totalDamageDealt >= 1000) TryUnlock("warrior", "Воин");
    }

    public void CheckMage(StatsManager stats)
    {
        if (stats.totalSpellsCast >= 50) TryUnlock("mage", "Маг");
    }

    public void CheckFugitive(StatsManager stats)
    {
        if (stats.totalFlees >= 10) TryUnlock("fugitive", "Беглец");
    }

    public void CheckLegend(StatsManager stats)
    {
        if (stats.locationsCompleted >= 5) TryUnlock("legend", "Легенда");
    }

    private void SaveUnlocked()
    {
        string data = string.Join(",", _unlocked);
        PlayerPrefs.SetString("Achievements", data);
        PlayerPrefs.Save();
    }

    private void LoadUnlocked()
    {
        string data = PlayerPrefs.GetString("Achievements", "");
        if (string.IsNullOrEmpty(data)) return;
        foreach (string id in data.Split(','))
            if (!string.IsNullOrEmpty(id))
                _unlocked.Add(id);
    }

    public string[] GetAllUnlocked()
    {
        return new List<string>(_unlocked).ToArray();
    }
}
