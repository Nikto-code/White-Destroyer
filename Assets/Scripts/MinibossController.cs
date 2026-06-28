using UnityEngine;

public class MinibossController : MonoBehaviour
{
    public string bossId = "";
    public int locationIndex = 0;
    public int bossMaxHP = 50;
    public int bossAttackDamage = 10;

    private bool _isDefeated = false;

    private void Start()
    {
        if (LocationManager.Instance != null &&
            LocationManager.Instance.IsMinibossDefeated(locationIndex))
        {
            _isDefeated = true;
            gameObject.SetActive(false);
            return;
        }

        MinibossDef def = MinibossDatabase.GetForLocation(locationIndex);
        if (string.IsNullOrEmpty(bossId))
        {
            bossId = def.id;
            bossMaxHP = def.maxHP;
            bossAttackDamage = def.attackDamage;
        }

        Renderer rend = GetComponent<Renderer>();
        if (rend != null)
        {
            Material mat = rend.material;
            mat.color = def.color;
            if (mat.HasProperty("_EmissionColor"))
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", def.color * 0.3f);
            }
        }

        var hs = GetComponent<HealthSystem>();
        if (hs == null) hs = gameObject.AddComponent<HealthSystem>();
        hs.SetHealthDirect(bossMaxHP);
        hs.OnDeath += OnBossDeath;
    }

    public void OnBossDeath()
    {
        if (_isDefeated) return;
        _isDefeated = true;

        if (LocationManager.Instance != null)
            LocationManager.Instance.MarkMinibossDefeated(locationIndex);

        Debug.Log($"[Miniboss] Searching for portals requiring location {locationIndex}...");
        PortalController[] portals = FindObjectsByType<PortalController>();
        Debug.Log($"[Miniboss] Found {portals.Length} portal(s) in scene");
        foreach (var portal in portals)
        {
            Debug.Log($"[Miniboss] Portal requiresLocation={portal.requiresLocation}, targetLocation={portal.targetLocation}");
            if (portal.requiresLocation == locationIndex)
            {
                portal.Activate();
                Debug.Log($"[Miniboss] Portal to {portal.targetLocation} activated!");
            }
        }

        HealthSystem hs = GetComponent<HealthSystem>();
        if (hs != null)
            hs.OnDeath -= OnBossDeath;

        Debug.Log($"[Miniboss] {bossId} at location {locationIndex} defeated!");
    }

    private void OnDestroy()
    {
        HealthSystem hs = GetComponent<HealthSystem>();
        if (hs != null)
            hs.OnDeath -= OnBossDeath;
    }
}
