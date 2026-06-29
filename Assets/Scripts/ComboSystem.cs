using UnityEngine;

public static class ComboSystem
{
    public enum ComboResult
    {
        None,
        Fireball,
        Wash
    }

    public static ComboResult CheckCombo(int spellIndex, bool hasEmpower)
    {
        if (!hasEmpower) return ComboResult.None;

        if (spellIndex == 0) return ComboResult.Fireball;      // Fire + Empower
        if (spellIndex == 1) return ComboResult.Wash;           // Water + Empower

        return ComboResult.None;
    }

    public static void ExecuteCombo(ComboResult combo, HealthSystem playerHealth, HealthSystem enemyHealth, PlayerController player)
    {
        switch (combo)
        {
            case ComboResult.Fireball:
                int hpCost = 20;
                int staminaCost = 20;

                if (playerHealth.Health <= hpCost)
                {
                    Debug.Log("[Combo] Not enough HP for Fireball!");
                    return;
                }
                if (playerHealth.Stamina < staminaCost)
                {
                    Debug.Log("[Combo] Not enough Stamina for Fireball!");
                    return;
                }

                playerHealth.TakeDamage(hpCost);
                playerHealth.SpendStamina(staminaCost);
                enemyHealth.TakeDamage(50);

                if (UIManager.Instance != null)
                    UIManager.Instance.ShowMessage("ОГНЕННЫЙ ШАР! 50 урона!");

                Debug.Log("[Combo] FIREBALL! 50 damage for 20 HP + 20 Stamina");
                break;

            case ComboResult.Wash:
                enemyHealth.ApplyWeaken(2);
                enemyHealth.SetWet(true);

                if (player != null)
                {
                    int pushX = Mathf.Clamp(player.currentX + 1, 0, 9);
                    int pushZ = Mathf.Clamp(player.currentZ + 1, 0, 9);
                    if (GridManager.IsValidMove(pushX, pushZ))
                    {
                        CombatManager combat = CombatManager.Instance;
                        if (combat != null && combat.enemyObject != null)
                        {
                            EnemyAI enemyAI = combat.enemyObject.GetComponent<EnemyAI>();
                            if (enemyAI != null)
                            {
                                enemyAI.gridX = pushX;
                                enemyAI.gridZ = pushZ;
                                combat.enemyObject.transform.position = GridManager.GetWorldPosition(pushX, pushZ);
                            }
                        }
                    }
                }

                if (UIManager.Instance != null)
                    UIManager.Instance.ShowMessage("СМЫВ! Враг ослаблен и отброшен!");

                Debug.Log("[Combo] WASH! Enemy weakened + pushed back");
                break;
        }
    }
}
