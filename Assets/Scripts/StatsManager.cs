using UnityEngine;

public class StatsManager : MonoBehaviour
{
    public static StatsManager Instance { get; private set; }

    public int wins;
    public int deaths;
    public int totalSpellsCast;
    public int totalDamageDealt;
    public int totalFlees;
    public int locationsCompleted;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        LoadStats();
    }

    public void AddWin() { wins++; SaveStats(); }
    public void AddDeath() { deaths++; SaveStats(); }
    public void AddSpellCast() { totalSpellsCast++; SaveStats(); }
    public void AddDamageDealt(int amount) { totalDamageDealt += amount; SaveStats(); }
    public void AddFlee() { totalFlees++; SaveStats(); }
    public void AddLocationCompleted() { locationsCompleted++; SaveStats(); }

    private void SaveStats()
    {
        PlayerPrefs.SetInt("Stats_Wins", wins);
        PlayerPrefs.SetInt("Stats_Deaths", deaths);
        PlayerPrefs.SetInt("Stats_Spells", totalSpellsCast);
        PlayerPrefs.SetInt("Stats_Damage", totalDamageDealt);
        PlayerPrefs.SetInt("Stats_Flees", totalFlees);
        PlayerPrefs.SetInt("Stats_Locations", locationsCompleted);
        PlayerPrefs.Save();
    }

    private void LoadStats()
    {
        wins = PlayerPrefs.GetInt("Stats_Wins", 0);
        deaths = PlayerPrefs.GetInt("Stats_Deaths", 0);
        totalSpellsCast = PlayerPrefs.GetInt("Stats_Spells", 0);
        totalDamageDealt = PlayerPrefs.GetInt("Stats_Damage", 0);
        totalFlees = PlayerPrefs.GetInt("Stats_Flees", 0);
        locationsCompleted = PlayerPrefs.GetInt("Stats_Locations", 0);
    }

    public void ResetStats()
    {
        wins = 0;
        deaths = 0;
        totalSpellsCast = 0;
        totalDamageDealt = 0;
        totalFlees = 0;
        locationsCompleted = 0;
        SaveStats();
    }
}
