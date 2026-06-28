using UnityEngine;
using System.Collections.Generic;

public class EnemyAI : MonoBehaviour
{
    public int gridX = 8;
    public int gridZ = 8;
    public int attackDamage = 12;
    public bool isAlive = true;

    private HealthSystem health;

    private void Awake()
    {
        health = GetComponent<HealthSystem>();
    }

    public void TakeTurn()
    {
        if (!isAlive) return;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return;

        PlayerController pc = player.GetComponent<PlayerController>();
        if (pc == null) return;

        int dx = Mathf.Abs(gridX - pc.currentX);
        int dz = Mathf.Abs(gridZ - pc.currentZ);

        if (dx + dz <= 1)
        {
            AttackPlayer(pc);
        }
        else
        {
            MoveTowardsPlayer(pc);
        }
    }

    private int GetMaxVisionRange()
    {
        AffinitySystem aff = AffinitySystem.Instance;
        int reduction = aff != null ? aff.GetEnemyVisionReduction() : 0;
        return 9 - reduction;
    }

    private bool IsPlayerInVision(PlayerController pc)
    {
        int dx = Mathf.Abs(gridX - pc.currentX);
        int dz = Mathf.Abs(gridZ - pc.currentZ);
        return dx + dz <= GetMaxVisionRange();
    }

    private void MoveTowardsPlayer(PlayerController pc)
    {
        if (!IsPlayerInVision(pc))
        {
            Debug.Log("[Enemy] Cannot see player — patrolling...");
            Patrol();
            return;
        }

        List<Vector2Int> path = FindPath(gridX, gridZ, pc.currentX, pc.currentZ);
        if (path == null || path.Count <= 1) return;

        Vector2Int next = path[1];

        if (next.x == pc.currentX && next.y == pc.currentZ)
        {
            AttackPlayer(pc);
            return;
        }

        if (GridManager.IsValidMove(next.x, next.y))
        {
            gridX = next.x;
            gridZ = next.y;
            transform.position = GridManager.GetWorldPosition(gridX, gridZ);
        }
    }

    private void Patrol()
    {
        int[] dirs = { 1, -1, 0, 0 };
        for (int i = 0; i < 4; i++)
        {
            int nx = gridX + dirs[i];
            int nz = gridZ + dirs[(i + 2) % 4];
            if (GridManager.IsValidMove(nx, nz))
            {
                gridX = nx;
                gridZ = nz;
                transform.position = GridManager.GetWorldPosition(gridX, gridZ);
                return;
            }
        }
    }

    private void AttackPlayer(PlayerController pc)
    {
        if (CombatManager.Instance != null && CombatManager.Instance.RollEvasion())
        {
            Debug.Log("[Enemy] Player evaded the attack!");
            return;
        }

        int dmg = attackDamage;
        if (health != null && health.HasWeaken)
            dmg = Mathf.RoundToInt(dmg * 0.5f);
        pc.TakeDamage(dmg);
        Debug.Log($"[Enemy] Attacks player for {dmg}!");
    }

    public void TakeDamage(int amount)
    {
        if (!isAlive) return;
        health.TakeDamage(amount);
        if (health.Health <= 0)
        {
            isAlive = false;
            gameObject.SetActive(false);
        }
    }

    public void SnapToGrid()
    {
        if (GridManager.Instance != null)
        {
            Vector3 local = GridManager.Instance.transform.InverseTransformPoint(transform.position);
            gridX = Mathf.Clamp(Mathf.RoundToInt(local.x), 0, 9);
            gridZ = Mathf.Clamp(Mathf.RoundToInt(local.z), 0, 9);
        }
        else
        {
            gridX = Mathf.Clamp(Mathf.RoundToInt(transform.position.x), 0, 9);
            gridZ = Mathf.Clamp(Mathf.RoundToInt(transform.position.z), 0, 9);
        }
        transform.position = GridManager.GetWorldPosition(gridX, gridZ);
    }

    private List<Vector2Int> FindPath(int startX, int startZ, int targetX, int targetZ)
    {
        int[] dirX = { 1, -1, 0, 0 };
        int[] dirZ = { 0, 0, 1, -1 };

        bool[,] visited = new bool[GridManager.Size, GridManager.Size];
        Vector2Int[,] parent = new Vector2Int[GridManager.Size, GridManager.Size];
        Queue<Vector2Int> queue = new Queue<Vector2Int>();

        Vector2Int start = new Vector2Int(startX, startZ);

        queue.Enqueue(start);
        visited[startX, startZ] = true;

        while (queue.Count > 0)
        {
            Vector2Int current = queue.Dequeue();

            for (int i = 0; i < 4; i++)
            {
                int nx = current.x + dirX[i];
                int nz = current.y + dirZ[i];

                if (GridManager.IsValidMove(nx, nz) && !visited[nx, nz])
                {
                    visited[nx, nz] = true;
                    parent[nx, nz] = current;
                    if (nx == targetX && nz == targetZ)
                    {
                        queue.Clear();
                        break;
                    }
                    queue.Enqueue(new Vector2Int(nx, nz));
                }
            }
        }

        if (!visited[targetX, targetZ]) return null;

        List<Vector2Int> path = new List<Vector2Int>();
        Vector2Int step = new Vector2Int(targetX, targetZ);
        while (step != start)
        {
            path.Add(step);
            step = parent[step.x, step.y];
        }
        path.Reverse();
        return path;
    }
}
