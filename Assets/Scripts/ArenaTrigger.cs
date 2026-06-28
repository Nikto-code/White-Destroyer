using UnityEngine;
using System.Collections.Generic;

public class ArenaTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        CombatManager cm = CombatManager.Instance;
        if (cm == null) return;

        EnemyAI[] enemies = FindObjectsByType<EnemyAI>();
        List<EnemyAI> aliveList = new List<EnemyAI>();
        foreach (EnemyAI e in enemies)
        {
            if (e.isAlive && e.gameObject.activeInHierarchy) aliveList.Add(e);
        }

        if (aliveList.Count == 0)
        {
            Debug.Log("[Arena] No enemies remain.");
            return;
        }

        if (cm.IsInCombat) return;

        cm.StartCombat();
        cm.SetArenaEnemies(aliveList);
    }
}
