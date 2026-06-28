using UnityEngine;

[System.Serializable]
public struct MinibossDef
{
    public string name;
    public string id;
    public int maxHP;
    public int attackDamage;
    public Color color;
    public int locationIndex;
}

public static class MinibossDatabase
{
    public static MinibossDef[] Minibosses = new MinibossDef[]
    {
        new MinibossDef { name = "Guardian",     id = "Guardian",    maxHP = 50,  attackDamage = 10, color = new Color(0.8f, 0.3f, 0.2f), locationIndex = 0 },
        new MinibossDef { name = "Forest Beast", id = "ForestBeast", maxHP = 70,  attackDamage = 12, color = new Color(0.2f, 0.8f, 0.3f), locationIndex = 1 },
        new MinibossDef { name = "Rotten Knight",id = "RottenKnight",maxHP = 90,  attackDamage = 15, color = new Color(0.5f, 0.5f, 0.5f), locationIndex = 2 },
        new MinibossDef { name = "Desert Mutant",id = "DesertMutant",maxHP = 80,  attackDamage = 14, color = new Color(0.6f, 0.3f, 0.8f), locationIndex = 3 },
        new MinibossDef { name = "Arcane Guard", id = "ArcaneGuard", maxHP = 100, attackDamage = 18, color = new Color(0.3f, 0.4f, 1f),   locationIndex = 4 }
    };

    public static MinibossDef GetForLocation(int locationIndex)
    {
        foreach (var mb in Minibosses)
            if (mb.locationIndex == locationIndex)
                return mb;
        return Minibosses[0];
    }
}
