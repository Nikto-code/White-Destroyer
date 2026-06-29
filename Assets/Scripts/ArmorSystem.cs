using UnityEngine;

public enum ArmorType
{
    None,
    Light,
    Medium,
    Heavy,
    WhiteMetal
}

public struct ArmorData
{
    public ArmorType type;
    public string name;
    public int defense;
    public int requiredStrength;
    public float staminaCostMultiplier;
    public bool blocksMagic;
}

public class ArmorSystem : MonoBehaviour
{
    public static ArmorSystem Instance { get; private set; }

    public ArmorType currentArmor = ArmorType.None;

    private static readonly ArmorData[] Armors = new ArmorData[]
    {
        new ArmorData { type = ArmorType.None,       name = "Нет",          defense = 0,  requiredStrength = 0, staminaCostMultiplier = 1f,  blocksMagic = false },
        new ArmorData { type = ArmorType.Light,      name = "Лёгкая броня",  defense = 3,  requiredStrength = 1, staminaCostMultiplier = 1f,  blocksMagic = false },
        new ArmorData { type = ArmorType.Medium,     name = "Средняя броня", defense = 6,  requiredStrength = 2, staminaCostMultiplier = 1f,  blocksMagic = false },
        new ArmorData { type = ArmorType.Heavy,      name = "Тяжёлая броня", defense = 10, requiredStrength = 3, staminaCostMultiplier = 1.1f, blocksMagic = false },
        new ArmorData { type = ArmorType.WhiteMetal, name = "Белый Металл",  defense = 8,  requiredStrength = 3, staminaCostMultiplier = 0.8f, blocksMagic = true  }
    };

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); return; }
        Instance = this;
    }

    public ArmorData GetArmorData()
    {
        foreach (var a in Armors)
            if (a.type == currentArmor)
                return a;
        return Armors[0];
    }

    public bool TryEquipArmor(ArmorType type)
    {
        AffinitySystem aff = AffinitySystem.Instance;
        if (aff == null) return false;

        foreach (var a in Armors)
        {
            if (a.type == type)
            {
                if (aff.StrengthLevel >= a.requiredStrength)
                {
                    currentArmor = type;
                    ApplyArmorStats();
                    string msg = $"Экипировано: {a.name} (защ. +{a.defense})";
                    if (UIManager.Instance != null) UIManager.Instance.ShowMessage(msg);
                    Debug.Log($"[ArmorSystem] {msg}");
                    return true;
                }
                else
                {
                    string msg = $"Требуется Strength Lv.{a.requiredStrength} для {a.name}";
                    if (UIManager.Instance != null) UIManager.Instance.ShowMessage(msg);
                    Debug.Log($"[ArmorSystem] {msg}");
                    return false;
                }
            }
        }
        return false;
    }

    private void ApplyArmorStats()
    {
        ArmorData a = GetArmorData();
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return;

        HealthSystem hs = player.GetComponent<HealthSystem>();
        if (hs == null) return;

        hs.SetArmor(a.defense);
        hs.StaminaCostMultiplier = a.staminaCostMultiplier;
        hs.SetMagicBlocked(a.blocksMagic);
    }

    public int GetDefense()
    {
        return GetArmorData().defense;
    }

    public string GetArmorName()
    {
        return GetArmorData().name;
    }

    public bool IsMagicBlocked()
    {
        return GetArmorData().blocksMagic;
    }
}
