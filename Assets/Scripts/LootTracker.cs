using System.Collections.Generic;

public static class LootTracker
{
    public static HashSet<string> CollectedLootIDs { get; } = new HashSet<string>();

    public static void SaveToGameData(GameData data)
    {
        data.collectedLoot = new List<string>(CollectedLootIDs);
    }

    public static void LoadFromGameData(GameData data)
    {
        CollectedLootIDs.Clear();
        if (data.collectedLoot != null)
        {
            foreach (string id in data.collectedLoot)
                CollectedLootIDs.Add(id);
        }
    }
}
