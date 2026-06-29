using UnityEngine;

public enum AffinityType
{
    Strength,
    Magic,
    Agility,
    Tactics
}

public class AffinitySystem : MonoBehaviour
{
    private static AffinitySystem _instance;
    public static AffinitySystem Instance
    {
        get
        {
            if (_instance == null)
            {
                GameObject go = new GameObject("AffinitySystem");
                _instance = go.AddComponent<AffinitySystem>();
            }
            return _instance;
        }
    }

    [Header("Affinity Points")]
    public int strengthPoints;
    public int magicPoints;
    public int agilityPoints;
    public int tacticsPoints;

    [Header("Thresholds per level")]
    public int[] levelThresholds = new int[] { 11, 16, 23, 33, 48 };

    public int StrengthLevel => GetLevel(strengthPoints);
    public int MagicLevel => GetLevel(magicPoints);
    public int AgilityLevel => GetLevel(agilityPoints);
    public int TacticsLevel => GetLevel(tacticsPoints);

    public int StrengthPoints => strengthPoints;
    public int MagicPoints => magicPoints;
    public int AgilityPoints => agilityPoints;
    public int TacticsPoints => tacticsPoints;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(this);
            return;
        }
        _instance = this;
    }

    private void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
            transform.SetParent(player.transform);
    }

    private int GetLevel(int points)
    {
        int level = 0;
        foreach (int threshold in levelThresholds)
        {
            if (points >= threshold)
                level++;
            else
                break;
        }
        return level;
    }

    public void AddStrengthPoints(int amount) { strengthPoints += amount; }
    public void AddMagicPoints(int amount) { magicPoints += amount; }
    public void AddAgilityPoints(int amount) { agilityPoints += amount; }
    public void AddTacticsPoints(int amount) { tacticsPoints += amount; }

    public void OnAttack() { strengthPoints++; agilityPoints += 2; }
    public void OnHeavyAttack() { strengthPoints += 3; agilityPoints += 2; }
    public void OnMove() { agilityPoints++; }
    public void OnMagicCast() { magicPoints += 2; }
    public void OnFlee() { tacticsPoints += 3; }

    public int GetMaxHealthBonus()
    {
        if (StrengthLevel >= 5) return 15;
        if (StrengthLevel >= 3) return 5;
        return 0;
    }

    public int GetAttackDamageBonus()
    {
        if (StrengthLevel >= 5) return 5;
        if (StrengthLevel >= 3) return 2;
        return 0;
    }

    public bool CanWearHeavyArmor() { return StrengthLevel >= 3; }

    public int GetSpellHpReduction()
    {
        if (MagicLevel >= 5) return 5;
        if (MagicLevel >= 3) return 3;
        return 0;
    }

    public float GetMagicDamageMultiplier() { return MagicLevel >= 5 ? 1.1f : 1f; }
    public int GetSpellRangeBonus() { return MagicLevel >= 5 ? 1 : 0; }

    public int GetMaxStaminaBonus()
    {
        int bonus = 0;
        if (AgilityLevel >= 5) bonus += 20;
        else if (AgilityLevel >= 3) bonus += 10;
        if (TacticsLevel >= 5) bonus += 20;
        else if (TacticsLevel >= 3) bonus += 10;
        return bonus;
    }

    public float GetCritChance() { return AgilityLevel >= 5 ? 0.3f : AgilityLevel >= 3 ? 0.15f : 0f; }
    public float GetAgilityDoubleTurnChance() { return AgilityLevel >= 5 ? 0.25f : 0f; }
    public float GetEvasionChance() { return AgilityLevel >= 5 ? 0.15f : 0f; }

    public float GetSpeedBonus() { return TacticsLevel >= 3 ? 1f : 0f; }
    public float GetTacticsDoubleTurnChance() { return TacticsLevel >= 5 ? 0.25f : 0f; }
    public bool HasFirstStrike() { return TacticsLevel >= 5; }
    public int GetEnemyVisionReduction() { return TacticsLevel >= 5 ? 1 : 0; }

    public int GetLevelForType(AffinityType type)
    {
        return type switch
        {
            AffinityType.Strength => StrengthLevel,
            AffinityType.Magic => MagicLevel,
            AffinityType.Agility => AgilityLevel,
            AffinityType.Tactics => TacticsLevel,
            _ => 0
        };
    }

    public int GetPointsForType(AffinityType type)
    {
        return type switch
        {
            AffinityType.Strength => strengthPoints,
            AffinityType.Magic => magicPoints,
            AffinityType.Agility => agilityPoints,
            AffinityType.Tactics => tacticsPoints,
            _ => 0
        };
    }

    public string GetProgressText(AffinityType type)
    {
        int points = GetPointsForType(type);
        int level = GetLevelForType(type);
        int nextThreshold = level < levelThresholds.Length ? levelThresholds[level] : levelThresholds[levelThresholds.Length - 1];
        int prevThreshold = level > 0 ? levelThresholds[level - 1] : 0;
        int progress = points - prevThreshold;
        int needed = nextThreshold - prevThreshold;
        return $"Lv.{level} [{progress}/{needed}]";
    }
}
