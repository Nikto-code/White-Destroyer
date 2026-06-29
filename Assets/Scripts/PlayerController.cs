using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float baseSpeed = 5f;
    public float rotationSpeed = 10f;

    [Header("Animation")]
    public RuntimeAnimatorController playerAnimatorController;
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
    private SpriteDirectionController _spriteDir;
    private Animator _animator;

    public float moveDuration = 0.2f;
    public float maxDistance = 5f;
    private Vector3 targetPosition;
    private float _lastSpeed = -1f;
    private bool _wasMovingInput = false;

    public int currentX = 0;
    public int currentZ = 0;

    private bool isMoving = false;
    private float footstepTimer = 0f;
    private const float footstepInterval = 0.5f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null) rb = gameObject.AddComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        health = GetComponent<HealthSystem>();
        if (health == null) health = gameObject.AddComponent<HealthSystem>();

        SetupSprite();
    }

    private void SetupSprite()
    {
        Renderer meshRend = GetComponent<Renderer>();
        if (meshRend != null) meshRend.enabled = false;

        Transform existingSprite = transform.Find("Sprite");
        if (existingSprite != null)
        {
            _spriteDir = existingSprite.GetComponent<SpriteDirectionController>();
            if (_spriteDir == null)
                _spriteDir = existingSprite.gameObject.AddComponent<SpriteDirectionController>();

            _animator = existingSprite.GetComponent<Animator>();
            if (_animator == null)
                _animator = existingSprite.gameObject.AddComponent<Animator>();
        }
        else
        {
            _spriteDir = GetComponent<SpriteDirectionController>();
            if (_spriteDir == null)
            {
                GameObject spriteObj = new GameObject("Sprite");
                spriteObj.transform.SetParent(transform, false);
                spriteObj.transform.localPosition = new Vector3(0, 1f, 0);
                spriteObj.transform.localRotation = Quaternion.identity;
                spriteObj.transform.localScale = new Vector3(1.5f, 1.5f, 1f);
                _spriteDir = spriteObj.AddComponent<SpriteDirectionController>();
            }

            _animator = _spriteDir.GetComponent<Animator>();
            if (_animator == null)
                _animator = _spriteDir.gameObject.AddComponent<Animator>();
        }

        SpriteRenderer sr = _spriteDir.GetComponent<SpriteRenderer>();
        if (sr == null) sr = _spriteDir.gameObject.AddComponent<SpriteRenderer>();
        sr.sortingOrder = 0;

        if (_animator.runtimeAnimatorController == null && playerAnimatorController != null)
            _animator.runtimeAnimatorController = playerAnimatorController;
    }

    private void Start()
    {
        camCtrl = FindAnyObjectByType<CameraController>();
        SnapToGrid();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        if (DialogueManager.Instance != null && DialogueManager.Instance.IsDialogueActive) return;

        if (camCtrl != null)
        {
            Vector3 camDir = -camCtrl.GetForwardDirection();
            if (camDir.sqrMagnitude > 0.001f)
            {
                Quaternion targetRot = Quaternion.LookRotation(camDir);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
            }
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            if (TryStartDialogue()) return;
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

                FireReptileAI fireReptile = FindAnyObjectByType<FireReptileAI>();
                if (fireReptile != null && fireReptile.isAlive)
                {
                    float d = Vector3.Distance(transform.position, fireReptile.transform.position);
                    if (d <= 2.5f)
                    {
                        CombatManager.Instance.SetEnemyObject(fireReptile.gameObject);
                        CombatManager.Instance.TriggerCombat();
                        return;
                    }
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

    private bool TryStartDialogue()
    {
        NPC npc = FindNearestNPC();
        if (npc != null && DialogueManager.Instance != null)
        {
            DialogueManager.Instance.StartDialogue(npc);
            return true;
        }
        return false;
    }

    private NPC FindNearestNPC()
    {
        NPC nearest = null;
        float nearestDist = float.MaxValue;
        NPC[] npcs = FindObjectsByType<NPC>();
        foreach (NPC npc in npcs)
        {
            if (!npc.gameObject.activeInHierarchy) continue;
            float dist = Vector3.Distance(transform.position, npc.transform.position);
            if (dist <= npc.interactionRadius && dist < nearestDist)
            {
                nearest = npc;
                nearestDist = dist;
            }
        }
        return nearest;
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
            float speedVal = Input.GetKey(KeyCode.LeftShift) ? 1f : 0.5f;
            if (_animator != null)
            {
                _animator.SetFloat("Speed", speedVal);
                if (Mathf.Abs(speedVal - _lastSpeed) > 0.01f)
                {
                    _lastSpeed = speedVal;
                    if (_spriteDir != null) _spriteDir.RestartAnimation();
                }
            }

            if (_spriteDir != null && !_wasMovingInput)
            {
                _spriteDir.SetDirection(move, forward, right);
                _wasMovingInput = true;
            }

            // TODO: Заменить заглушку на реальный звук
            footstepTimer -= Time.fixedDeltaTime;
            if (footstepTimer <= 0f)
            {
                if (AudioManager.Instance != null) AudioManager.Instance.PlayStepSound();
                footstepTimer = footstepInterval;
            }

            rb.MovePosition(rb.position + move);
            UpdateGridPosition();
        }
        else
        {
            if (_wasMovingInput)
            {
                _wasMovingInput = false;
                if (_spriteDir != null) _spriteDir.ApplyLastDirection();
            }
            if (_animator != null)
            {
                _animator.SetFloat("Speed", 0f);
                if (Mathf.Abs(0f - _lastSpeed) > 0.01f)
                {
                    _lastSpeed = 0f;
                    if (_spriteDir != null) _spriteDir.RestartAnimation();
                }
            }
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
        if (health != null) health.SpendStamina(1);

        Vector3 target = GridManager.GetWorldPosition(x, z);
        Vector3 dir = target - transform.position;
        dir.y = 0f;
        if (_spriteDir != null && dir.magnitude > 0.01f)
            _spriteDir.SetDirection(dir.normalized, GetCameraForward(), GetCameraRight());

        if (_animator != null)
        {
            _animator.SetFloat("Speed", 0.5f);
            _lastSpeed = 0.5f;
            if (_spriteDir != null) _spriteDir.RestartAnimation();
        }
        // TODO: Заменить заглушку на реальный звук
        if (AudioManager.Instance != null) AudioManager.Instance.PlayStepSound();
        currentX = x;
        currentZ = z;
        targetPosition = target;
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
        if (_animator != null)
        {
            _animator.SetFloat("Speed", 0f);
            _lastSpeed = 0f;
            if (_spriteDir != null) _spriteDir.RestartAnimation();
        }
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

    public void ReassignAnimator()
    {
        if (_animator == null)
        {
            Transform spriteChild = transform.Find("Sprite");
            if (spriteChild != null)
                _animator = spriteChild.GetComponent<Animator>();
        }
        if (_animator != null && playerAnimatorController != null)
            _animator.runtimeAnimatorController = playerAnimatorController;
    }
}
