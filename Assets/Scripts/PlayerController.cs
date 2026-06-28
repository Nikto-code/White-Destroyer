using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float baseSpeed = 5f;
    public float rotationSpeed = 10f;
    public float Speed
    {
        get
        {
            AffinitySystem aff = AffinitySystem.Instance;
            float speedBonus = aff != null ? aff.GetSpeedBonus() : 0f;
            return baseSpeed + speedBonus;
        }
    }

    private Rigidbody rb;
    private CameraController camCtrl;
    private HealthSystem health;

    public float moveDuration = 0.2f;
    public float maxDistance = 5f;
    private Vector3 targetPosition;

    public int currentX = 0;
    public int currentZ = 0;

    private bool isMoving = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null) rb = gameObject.AddComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        health = GetComponent<HealthSystem>();
        if (health == null) health = gameObject.AddComponent<HealthSystem>();
    }

    private void Start()
    {
        camCtrl = FindAnyObjectByType<CameraController>();
        SnapToGrid();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            TryPickupLoot();
            if (CombatManager.Instance != null && CombatManager.Instance.state == CombatState.Idle)
            {
                GameObject enemy = GameObject.Find("Enemy");
                if (enemy != null)
                {
                    float dist = Vector3.Distance(transform.position, enemy.transform.position);
                    if (dist <= 2.5f)
                        CombatManager.Instance.TriggerCombat();
                }

                MinibossController[] bosses = FindObjectsByType<MinibossController>();
                foreach (var boss in bosses)
                {
                    if (!boss.gameObject.activeInHierarchy) continue;
                    float d = Vector3.Distance(transform.position, boss.transform.position);
                    if (d <= 2.5f)
                    {
                        StartCombatWithMiniboss(boss);
                        return;
                    }
                }
            }
        }
    }

    private void TryPickupLoot()
    {
        LootItem[] items = FindObjectsByType<LootItem>();
        foreach (LootItem item in items)
        {
            float dist = Vector3.Distance(transform.position, item.transform.position);
            if (dist <= item.pickupRange)
            {
                item.TryPickup();
                return;
            }
        }
    }

    private void StartCombatWithMiniboss(MinibossController boss)
    {
        if (CombatManager.Instance == null) return;
        CombatManager.Instance.SetEnemyObject(boss.gameObject);
        EnemyAI ai = boss.GetComponent<EnemyAI>();
        if (ai == null) ai = boss.gameObject.AddComponent<EnemyAI>();
        ai.attackDamage = boss.bossAttackDamage;
        ai.isAlive = true;

        HealthSystem hs = boss.GetComponent<HealthSystem>();
        if (hs == null) hs = boss.gameObject.AddComponent<HealthSystem>();
        hs.SetHealthDirect(boss.bossMaxHP);

        CombatManager.Instance.TriggerCombat();
    }

    private void FixedUpdate()
    {
        if (isMoving) return;
        bool inCombat = CombatManager.Instance != null && CombatManager.Instance.state != CombatState.Idle;
        if (inCombat) return;

        if (rb.isKinematic) rb.isKinematic = false;

        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        if (camCtrl == null) return;

        Vector3 forward = camCtrl.GetForwardDirection();
        Vector3 right = camCtrl.GetRightDirection();

        Vector3 move = (forward * v + right * h).normalized * Speed * Time.fixedDeltaTime;

        if (move != Vector3.zero)
        {
            rb.MovePosition(rb.position + move);
            Quaternion targetRot = Quaternion.LookRotation(move.normalized, Vector3.up);
            rb.MoveRotation(Quaternion.Slerp(rb.rotation, targetRot, rotationSpeed * Time.fixedDeltaTime));
            UpdateGridPosition();
        }
    }

    private void UpdateGridPosition()
    {
        if (GridManager.Instance != null)
        {
            Vector3 local = GridManager.Instance.transform.InverseTransformPoint(transform.position);
            currentX = Mathf.RoundToInt(local.x);
            currentZ = Mathf.RoundToInt(local.z);
        }
        else
        {
            currentX = Mathf.RoundToInt(transform.position.x);
            currentZ = Mathf.RoundToInt(transform.position.z);
        }
        currentX = Mathf.Clamp(currentX, 0, 9);
        currentZ = Mathf.Clamp(currentZ, 0, 9);
    }

    public void SnapToGrid()
    {
        if (WorldHasGrid())
        {
            if (GridManager.Instance != null)
            {
                Vector3 local = GridManager.Instance.transform.InverseTransformPoint(transform.position);
                currentX = Mathf.Clamp(Mathf.RoundToInt(local.x), 0, 9);
                currentZ = Mathf.Clamp(Mathf.RoundToInt(local.z), 0, 9);
            }
            else
            {
                currentX = Mathf.Clamp(Mathf.RoundToInt(transform.position.x), 0, 9);
                currentZ = Mathf.Clamp(Mathf.RoundToInt(transform.position.z), 0, 9);
            }
            rb.position = GridManager.GetWorldPosition(currentX, currentZ);
            rb.rotation = Quaternion.identity;
        }
    }

    public void CombatMoveTo(int x, int z)
    {
        if (!WorldHasGrid() || isMoving) return;
        currentX = x;
        currentZ = z;
        targetPosition = GridManager.GetWorldPosition(x, z);
        StartCoroutine(MoveRoutine());
    }

    private System.Collections.IEnumerator MoveRoutine()
    {
        isMoving = true;
        float startTime = Time.time;
        while (Time.time < startTime + moveDuration)
        {
            transform.position = Vector3.Lerp(transform.position, targetPosition,
                                            (Time.time - startTime) / moveDuration);
            yield return null;
        }
        transform.position = targetPosition;
        isMoving = false;
    }

    public bool IsMoving()
    {
        return isMoving;
    }

    public Vector3 GetCameraForward()
    {
        if (camCtrl == null) return Vector3.forward;
        return camCtrl.GetForwardDirection();
    }

    public Vector3 GetCameraRight()
    {
        if (camCtrl == null) return Vector3.right;
        return camCtrl.GetRightDirection();
    }

    public void TakeDamage(int amount)
    {
        if (health != null) health.TakeDamage(amount);
    }

    public Vector2Int GetCurrentPosition()
    {
        return new Vector2Int(currentX, currentZ);
    }

    private void OnMouseDown()
    {
        Camera mainCam = Camera.main;
        if (mainCam == null) return;
        Ray ray = mainCam.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            Vector3 hp = hit.point;
            int hx = Mathf.RoundToInt(hp.x);
            int hz = Mathf.RoundToInt(hp.z);
            if (WorldHasGrid() && GridManager.IsValidMove(hx, hz))
            {
                MoveToSection(hx, hz);
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name == "Enemy" || collision.gameObject.GetComponent<EnemyAI>() != null)
        {
            if (CombatManager.Instance != null)
                CombatManager.Instance.TriggerCombat();
        }
    }

    public void MoveToSection(int x, int z)
    {
        if (!WorldHasGrid() || isMoving) return;
        Vector3 desiredPosition = GridManager.GetWorldPosition(x, z);
        if (Vector3.Distance(transform.position, desiredPosition) <= maxDistance)
        {
            currentX = x;
            currentZ = z;
            targetPosition = desiredPosition;
            StartCoroutine(MoveRoutine());
        }
    }

    private bool WorldHasGrid()
    {
        return typeof(GridManager) != null;
    }
}
