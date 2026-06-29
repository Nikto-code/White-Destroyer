using UnityEngine;

public class FireReptileAI : EnemyAI
{
    [Header("Fire Reptile")]
    public int fireballDamage = 15;
    public int fireballRange = 3;
    public int fireballStaminaCost = 15;
    public int fireballHpCost = 5;

    private int _reptileStamina = 30;
    private const int MaxReptileStamina = 30;
    private const int StaminaRegen = 3;

    private void Start()
    {
        attackDamage = 12;

        HealthSystem hs = GetComponent<HealthSystem>();
        if (hs != null && hs.Health > 60)
            hs.SetHealthDirect(60);

        Renderer rend = GetComponent<Renderer>();
        if (rend != null)
        {
            Material mat = rend.material;
            if (mat != null)
            {
                mat.color = new Color(0.9f, 0.3f, 0f);
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", new Color(0.9f, 0.3f, 0f) * 0.25f);
            }
        }
    }

    public override void TakeTurn()
    {
        if (!isAlive) return;

        _reptileStamina = Mathf.Min(MaxReptileStamina, _reptileStamina + StaminaRegen);

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return;

        PlayerController pc = player.GetComponent<PlayerController>();
        if (pc == null) return;

        int dx = Mathf.Abs(gridX - pc.currentX);
        int dz = Mathf.Abs(gridZ - pc.currentZ);
        int dist = dx + dz;

        if (dist <= 1)
        {
            AttackPlayer(pc);
            return;
        }

        if (dist <= fireballRange && _reptileStamina >= fireballStaminaCost)
        {
            HealthSystem hs = GetComponent<HealthSystem>();
            if (hs != null && hs.Health > fireballHpCost)
            {
                _reptileStamina -= fireballStaminaCost;
                hs.TakeDamage(fireballHpCost);
                Debug.Log($"[FireReptile] Fires fireball for {fireballDamage}! (stamina: {_reptileStamina})");

                CombatManager.Instance.EnemyCastProjectile(
                    player.transform.position + Vector3.up * 1.5f,
                    fireballDamage
                );
                return;
            }
        }

        MoveTowardsPlayer(pc);
    }
}
