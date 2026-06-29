using UnityEngine;

public enum SpellEffect
{
    None,
    Burn,
    Weaken,
    Freeze,
    Heal,
    Empower
}

public struct SpellData
{
    public string name;
    public string description;
    public int damage;
    public int hpCost;
    public int staminaCost;
    public SpellEffect effect;
    public Color color;
}

public static class SpellDatabase
{
    public static SpellData[] Spells = new SpellData[]
    {
        new SpellData { name = "Fire",    description = "25 dmg, burn 5/turn 3 turns", damage = 25, hpCost = 10, staminaCost = 15, effect = SpellEffect.Burn,    color = new Color(1f, 0.2f, 0f) },
        new SpellData { name = "Water",   description = "10 dmg, weaken -50% 2 turns", damage = 10, hpCost =  0, staminaCost = 10, effect = SpellEffect.Weaken,  color = new Color(0.1f, 0.4f, 1f) },
        new SpellData { name = "Freeze",  description = "20 dmg, wet→skip 2 turns",    damage = 20, hpCost = 15, staminaCost = 15, effect = SpellEffect.Freeze,  color = new Color(0.7f, 0.9f, 1f) },
        new SpellData { name = "Heal",    description = "Restore 30 HP",               damage =  0, hpCost =  0, staminaCost = 25, effect = SpellEffect.Heal,    color = new Color(0.2f, 1f, 0.3f) },
        new SpellData { name = "Empower", description = "+35% dmg 1 turn",              damage =  0, hpCost =  0, staminaCost = 20, effect = SpellEffect.Empower, color = new Color(1f, 0.8f, 0f) }
    };
}
