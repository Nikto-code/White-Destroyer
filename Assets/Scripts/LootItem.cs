using UnityEngine;

public enum LootItemType
{
    HeavyWeapon,
    LightArmor,
    MagicItem
}

public class LootItem : MonoBehaviour
{
    public LootItemType itemType;
    public float pickupRange = 2f;
    public string itemName;
    public string lootID;
    public int requiredAffinityLevel = 3;

    private void Start()
    {
        if (string.IsNullOrEmpty(lootID))
            lootID = $"{UnityEngine.SceneManagement.SceneManager.GetActiveScene().name}_{itemType}_{transform.position.x:F1}_{transform.position.z:F1}";

        if (!string.IsNullOrEmpty(lootID) && LootTracker.CollectedLootIDs.Contains(lootID))
        {
            gameObject.SetActive(false);
            return;
        }

        if (string.IsNullOrEmpty(itemName))
            itemName = itemType switch
            {
                LootItemType.HeavyWeapon => "Heavy Weapon",
                LootItemType.LightArmor => "Light Armor",
                LootItemType.MagicItem => "Magic Staff",
                _ => "Item"
            };

        SetupVisual();
    }

    private void SetupVisual()
    {
        Renderer rend = GetComponent<Renderer>();
        if (rend == null) return;

        Color color = itemType switch
        {
            LootItemType.HeavyWeapon => new Color(0.6f, 0.2f, 0.2f),
            LootItemType.LightArmor => new Color(0.2f, 0.6f, 0.2f),
            LootItemType.MagicItem => new Color(0.3f, 0.3f, 0.8f),
            _ => Color.gray
        };

        Material mat = new Material(Shader.Find("Standard"));
        mat.color = color;
        rend.material = mat;
    }

    public bool TryPickup()
    {
        AffinitySystem aff = AffinitySystem.Instance;
        string affinityName;

        switch (itemType)
        {
            case LootItemType.HeavyWeapon:
                affinityName = "Strength";
                if (aff.StrengthLevel < requiredAffinityLevel)
                {
                    ShowMessage($"Need {affinityName} level {requiredAffinityLevel} to pick up");
                    return false;
                }
                ShowMessage($"{itemName} equipped! +3 Strength");
                aff.AddStrengthPoints(3);
                break;
            case LootItemType.LightArmor:
                affinityName = "Agility";
                if (aff.AgilityLevel < requiredAffinityLevel)
                {
                    ShowMessage($"Need {affinityName} level {requiredAffinityLevel} to pick up");
                    return false;
                }
                ShowMessage($"{itemName} equipped! +3 Agility");
                aff.AddAgilityPoints(3);
                break;
            case LootItemType.MagicItem:
                affinityName = "Magic";
                if (aff.MagicLevel < requiredAffinityLevel)
                {
                    ShowMessage($"Need {affinityName} level {requiredAffinityLevel} to pick up");
                    return false;
                }
                ShowMessage($"{itemName} equipped! +3 Magic");
                aff.AddMagicPoints(3);
                break;
        }

        if (!string.IsNullOrEmpty(lootID))
            LootTracker.CollectedLootIDs.Add(lootID);

        Destroy(gameObject);
        return true;
    }

    private void ShowMessage(string msg)
    {
        if (UIManager.Instance != null)
            UIManager.Instance.ShowMessage(msg);
    }
}
