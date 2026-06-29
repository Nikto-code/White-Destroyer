using UnityEngine;

public enum LootItemType
{
    HeavyWeapon,
    LightArmor,
    MagicItem,
    HeavyArmor,
    WeaponDrop,
    LightArmorDrop,
    MediumArmorDrop,
    HeavyArmorDrop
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
                LootItemType.HeavyArmor => "Белый Металл (кираса)",
                LootItemType.WeaponDrop => "Кинжал",
                LootItemType.LightArmorDrop => "Лёгкая броня",
                LootItemType.MediumArmorDrop => "Средняя броня",
                LootItemType.HeavyArmorDrop => "Тяжёлая броня",
                _ => "Item"
            };

        SetupVisual();
    }

    private void SetupVisual()
    {
        MeshRenderer meshRend = GetComponent<MeshRenderer>();
        if (meshRend != null) meshRend.enabled = false;

        Collider collider = GetComponent<Collider>();
        if (collider != null) collider.enabled = true;

        GameObject spriteObj = new GameObject("Sprite");
        spriteObj.transform.SetParent(transform, false);
        spriteObj.transform.localPosition = new Vector3(0, 1f, 0);
        spriteObj.transform.localRotation = Quaternion.identity;
        spriteObj.transform.localScale = new Vector3(1f, 1f, 1f);

        spriteObj.AddComponent<Billboard>();

        SpriteRenderer sr = spriteObj.AddComponent<SpriteRenderer>();
        sr.sortingOrder = 1;

        Color color = itemType switch
        {
            LootItemType.HeavyWeapon => new Color(0.6f, 0.2f, 0.2f),
            LootItemType.LightArmor => new Color(0.2f, 0.6f, 0.2f),
            LootItemType.MagicItem => new Color(0.3f, 0.3f, 0.8f),
            LootItemType.HeavyArmor => new Color(0.9f, 0.85f, 0.75f),
            LootItemType.WeaponDrop => new Color(0.7f, 0.5f, 0.2f),
            LootItemType.LightArmorDrop => new Color(0.4f, 0.7f, 0.4f),
            LootItemType.MediumArmorDrop => new Color(0.5f, 0.5f, 0.7f),
            LootItemType.HeavyArmorDrop => new Color(0.6f, 0.3f, 0.3f),
            _ => Color.gray
        };

        // TODO: Заменить на реальный спрайт
        Texture2D tex = new Texture2D(32, 32);
        for (int y = 0; y < 32; y++)
            for (int x = 0; x < 32; x++)
            {
                bool border = x < 1 || x >= 31 || y < 1 || y >= 31;
                tex.SetPixel(x, y, border ? Color.black : color);
            }
        tex.Apply();
        Sprite sprite = Sprite.Create(tex, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f), 32);
        sprite.name = $"Item_{itemType}";
        sr.sprite = sprite;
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
            case LootItemType.HeavyArmor:
                if (ArmorSystem.Instance != null)
                    ArmorSystem.Instance.TryEquipArmor(ArmorType.WhiteMetal);
                else
                {
                    if (aff.StrengthLevel < requiredAffinityLevel)
                    {
                        ShowMessage($"Need Strength level {requiredAffinityLevel}");
                        return false;
                    }
                    GameObject player = GameObject.FindGameObjectWithTag("Player");
                    if (player != null)
                    {
                        HealthSystem hs = player.GetComponent<HealthSystem>();
                        if (hs != null)
                        {
                            hs.SetArmor(8);
                            hs.StaminaCostMultiplier = 0.8f;
                            hs.SetMagicBlocked(true);
                        }
                    }
                    ShowMessage($"{itemName} equipped! +8 Armor (-20% stamina cost, blocks magic)");
                }
                break;
            case LootItemType.WeaponDrop:
                if (WeaponSystem.Instance != null)
                    WeaponSystem.Instance.TryEquipWeapon(WeaponType.Dagger);
                break;
            case LootItemType.LightArmorDrop:
                if (ArmorSystem.Instance != null)
                    ArmorSystem.Instance.TryEquipArmor(ArmorType.Light);
                break;
            case LootItemType.MediumArmorDrop:
                if (ArmorSystem.Instance != null)
                    ArmorSystem.Instance.TryEquipArmor(ArmorType.Medium);
                break;
            case LootItemType.HeavyArmorDrop:
                if (ArmorSystem.Instance != null)
                    ArmorSystem.Instance.TryEquipArmor(ArmorType.Heavy);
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
