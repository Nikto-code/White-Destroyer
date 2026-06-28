using System.Collections.Generic;
using System.IO;
using UnityEngine;

[System.Serializable]
public class GameData
{
    public float playerX, playerY, playerZ;
    public int playerHP, playerStamina;
    public int playerBurnTurns, playerWeakenTurns, playerFrozenTurns, playerEmpowerTurns;
    public bool playerIsWet;

    public float enemyX, enemyY, enemyZ;
    public int enemyHP;
    public bool enemyExists, enemyAlive;

    public string sceneName;
    public string combatState;

    public int affinityStrength;
    public int affinityMagic;
    public int affinityAgility;
    public int affinityTactics;

    public int locationProgress;
    public int defeatedMinibosses;

    public string endingType;
    public bool angelDefeated;

    public List<string> collectedLoot = new List<string>();
}

public static class SaveSystem
{
    private static string SavePath => Path.Combine(Application.persistentDataPath, "save.sav");

    public static bool SaveExists()
    {
        return File.Exists(SavePath);
    }

    public static void SaveGame(GameData data)
    {
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(SavePath, json);
        Debug.Log("[SaveSystem] Game saved");
    }

    public static GameData LoadGame()
    {
        if (!File.Exists(SavePath))
        {
            Debug.LogWarning("[SaveSystem] No save file found");
            return null;
        }
        string json = File.ReadAllText(SavePath);
        GameData data = JsonUtility.FromJson<GameData>(json);
        Debug.Log("[SaveSystem] Game loaded");
        return data;
    }

    public static void DeleteSave()
    {
        if (File.Exists(SavePath))
            File.Delete(SavePath);
    }
}
