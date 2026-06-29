using UnityEngine;
using System.Collections.Generic;

public class EnemyAI : MonoBehaviour
{
    // --- Combat (existing) ---
    public int gridX = 8;
    public int gridZ = 8;
    public int attackDamage = 12;
    public bool isAlive = true;

    // --- Overworld patrol & detection ---
    [Header("Overworld AI")]
    public float visionRadius = 10f;
    public float combatTriggerDistance = 4f;
    public float patrolRadius = 5f;
    public float moveSpeed = 2f;
    public float patrolPauseMin = 1f;
    public float patrolPauseMax = 3f;
    public bool showVisionGizmo = true;

    protected HealthSystem health;
    private Vector3 patrolTarget;
    private bool hasPatrolTarget;
    private float pauseTimer;
    private Transform cachedPlayer;
    private bool playerCached;
    protected SpriteDirectionController _spriteDir;

    // ============================================================
    // Unity lifecycle
    // ============================================================

    private void Awake()
    {
        health = GetComponent<HealthSystem>();
        SetupSprite();
    }

    private void SetupSprite()
    {
        Renderer meshRend = GetComponent<Renderer>();
        if (meshRend != null) meshRend.enabled = false;

        GameObject spriteObj = new GameObject("Sprite");
        spriteObj.transform.SetParent(transform, false);
        spriteObj.transform.localPosition = new Vector3(0, 1f, 0);
        spriteObj.transform.localRotation = Quaternion.identity;
        spriteObj.transform.localScale = new Vector3(1.5f, 1.5f, 1f);

        _spriteDir = spriteObj.AddComponent<SpriteDirectionController>();

        SpriteRenderer sr = spriteObj.GetComponent<SpriteRenderer>();
        sr.sortingOrder = 0;
    }

    private void Update()
    {
        if (!isAlive) return;
        if (CombatManager.Instance == null) return;
        if (CombatManager.Instance.state != CombatState.Idle) return;

        UpdateOverworld();
    }

    // ============================================================
    // Overworld AI
    // ============================================================

    private void UpdateOverworld()
    {
        Transform player = GetPlayer();
        if (player == null) return;

        if (CanSeePlayer(player))
        {
            ChasePlayer(player);
            return;
        }

        // Patrol logic
        if (!hasPatrolTarget)
        {
            if (pauseTimer > 0f)
            {
                pauseTimer -= Time.deltaTime;
                return;
            }
            PickPatrolTarget();
        }

        MoveToward(patrolTarget, moveSpeed * 0.4f);
    }

    private Transform GetPlayer()
    {
        if (playerCached && cachedPlayer != null)
            return cachedPlayer;

        GameObject go = GameObject.FindGameObjectWithTag("Player");
        if (go != null)
        {
            cachedPlayer = go.transform;
            playerCached = true;
            return cachedPlayer;
        }

        playerCached = false;
        return null;
    }

    private bool CanSeePlayer(Transform player)
    {
        Vector3 toPlayer = player.position - transform.position;
        toPlayer.y = 0f;

        if (toPlayer.magnitude > visionRadius) return false;

        if (Vector3.Angle(transform.forward, toPlayer.normalized) > 60f)
            return false;

        Vector3 origin = transform.position + Vector3.up * 0.5f;
        Vector3 dir = (player.position + Vector3.up * 0.5f) - origin;

        if (Physics.Raycast(origin, dir.normalized, out RaycastHit hit, visionRadius))
        {
            if (hit.transform.CompareTag("Player") || hit.transform.IsChildOf(player))
                return true;
        }

        return false;
    }

    private void ChasePlayer(Transform player)
    {
        float dist = Vector3.Distance(transform.position, player.position);

        if (dist <= combatTriggerDistance)
        {
            Debug.Log("[Enemy] Player spotted — initiating combat!");
            CombatManager.Instance.SetEnemyObject(gameObject);
            CombatManager.Instance.TriggerCombat();
            return;
        }

        MoveToward(player.position, moveSpeed);
    }

    private void PickPatrolTarget()
    {
        Vector2 offset = Random.insideUnitCircle * patrolRadius;
        patrolTarget = transform.position + new Vector3(offset.x, 0f, offset.y);
        hasPatrolTarget = true;
    }

    private void MoveToward(Vector3 destination, float speed)
    {
        Vector3 dir = destination - transform.position;
        dir.y = 0f;

        if (dir.magnitude < 0.5f)
        {
            hasPatrolTarget = false;
            pauseTimer = Random.Range(patrolPauseMin, patrolPauseMax);
            if (_spriteDir != null)
                _spriteDir.UpdateIdleDirection(transform.position);
            return;
        }

        dir.Normalize();
        transform.position += dir * speed * Time.deltaTime;

        if (_spriteDir != null)
            _spriteDir.SetDirection(dir);
    }

    // ============================================================
    // Combat AI (unchanged from original)
    // ============================================================

    public virtual void TakeTurn()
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

    protected int GetMaxVisionRange()
    {
        AffinitySystem aff = AffinitySystem.Instance;
        int reduction = aff != null ? aff.GetEnemyVisionReduction() : 0;
        return 9 - reduction;
    }

    protected bool IsPlayerInVision(PlayerController pc)
    {
        int dx = Mathf.Abs(gridX - pc.currentX);
        int dz = Mathf.Abs(gridZ - pc.currentZ);
        return dx + dz <= GetMaxVisionRange();
    }

    protected void MoveTowardsPlayer(PlayerController pc)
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
            if (_spriteDir != null)
            {
                Vector3 worldTarget = GridManager.GetWorldPosition(gridX, gridZ);
                Vector3 moveDir = worldTarget - transform.position;
                moveDir.y = 0f;
                if (moveDir.magnitude > 0.01f)
                    _spriteDir.SetDirection(moveDir.normalized);
            }
        }
    }

    protected void Patrol()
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
                if (_spriteDir != null)
                    _spriteDir.UpdateIdleDirection(transform.position);
                return;
            }
        }
    }

    protected virtual void AttackPlayer(PlayerController pc)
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

    protected List<Vector2Int> FindPath(int startX, int startZ, int targetX, int targetZ)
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

    // ============================================================
    // Editor visualisation
    // ============================================================

    private void OnDrawGizmosSelected()
    {
        if (!showVisionGizmo) return;

        Gizmos.color = new Color(0f, 0.5f, 1f, 0.15f);
        Gizmos.DrawWireSphere(transform.position, visionRadius);

        Gizmos.color = new Color(0f, 0.5f, 1f, 0.08f);
        Vector3 pos = transform.position + Vector3.up * 0.25f;
        Vector3 fwd = transform.forward * visionRadius;
        int segments = 16;
        Vector3 prevLeft = pos + Quaternion.Euler(0, -60f, 0) * fwd;
        Vector3 prevRight = pos + Quaternion.Euler(0, 60f, 0) * fwd;
        Gizmos.DrawLine(pos, prevLeft);
        Gizmos.DrawLine(pos, prevRight);
        for (int i = 1; i <= segments; i++)
        {
            float t = (float)i / segments;
            float angle = Mathf.Lerp(-60f, 60f, t);
            Vector3 pt = pos + Quaternion.Euler(0, angle, 0) * fwd;
            Gizmos.DrawLine(prevLeft, pt);
            prevLeft = pt;
        }

        Gizmos.color = new Color(1f, 0.3f, 0.1f, 0.3f);
        Gizmos.DrawWireSphere(transform.position, combatTriggerDistance);
    }
}
