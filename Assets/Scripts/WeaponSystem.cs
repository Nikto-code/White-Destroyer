using UnityEngine;

public enum WeaponType
{
    Fists,
    Dagger,
    Sword,
    Hammer
}

public struct WeaponData
{
    public WeaponType type;
    public string name;
    public int damage;
    public int requiredStrength;
}

public class WeaponSystem : MonoBehaviour
{
    public static WeaponSystem Instance { get; private set; }

    public WeaponType currentWeapon = WeaponType.Fists;

    private static readonly WeaponData[] Weapons = new WeaponData[]
    {
        new WeaponData { type = WeaponType.Fists,  name = "Кулаки",    damage = 5,  requiredStrength = 0 },
        new WeaponData { type = WeaponType.Dagger, name = "Кинжал",    damage = 8,  requiredStrength = 1 },
        new WeaponData { type = WeaponType.Sword,  name = "Меч",       damage = 15, requiredStrength = 3 },
        new WeaponData { type = WeaponType.Hammer, name = "Молот",     damage = 25, requiredStrength = 5 }
    };

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); return; }
        Instance = this;
    }

    public WeaponData GetWeaponData()
    {
        foreach (var w in Weapons)
            if (w.type == currentWeapon)
                return w;
        return Weapons[0];
    }

    public bool TryEquipWeapon(WeaponType type)
    {
        AffinitySystem aff = AffinitySystem.Instance;
        if (aff == null) return false;

        foreach (var w in Weapons)
        {
            if (w.type == type)
            {
                if (aff.StrengthLevel >= w.requiredStrength)
                {
                    currentWeapon = type;
                    string msg = $"Экипировано: {w.name} (атк. +{w.damage})";
                    if (UIManager.Instance != null) UIManager.Instance.ShowMessage(msg);
                    Debug.Log($"[WeaponSystem] {msg}");
                    return true;
                }
                else
                {
                    string msg = $"Требуется Strength Lv.{w.requiredStrength} для {w.name}";
                    if (UIManager.Instance != null) UIManager.Instance.ShowMessage(msg);
                    Debug.Log($"[WeaponSystem] {msg}");
                    return false;
                }
            }
        }
        return false;
    }

    public int GetAttackDamage()
    {
        WeaponData w = GetWeaponData();
        int affinityBonus = AffinitySystem.Instance != null ? AffinitySystem.Instance.GetAttackDamageBonus() : 0;
        return w.damage + affinityBonus;
    }

    public string GetWeaponName()
    {
        return GetWeaponData().name;
    }
}
