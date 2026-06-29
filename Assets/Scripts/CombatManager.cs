using UnityEngine;
using System.Collections.Generic;

public enum CombatState
{
    Idle,
    PlayerTurn,
    EnemyTurn,
    Victory,
    Defeat
}

public class CombatManager : MonoBehaviour
{
    public static CombatManager Instance { get; private set; }

    public CombatState state = CombatState.Idle;

    public GameObject playerObject;
    public GameObject enemyObject;

    private PlayerController player;
    private EnemyAI enemy;
    private HealthSystem playerHealth;
    private HealthSystem enemyHealth;

    private GameObject battleGrid;
    private bool _playerInRedZone;
    private bool _extraTurn;
    private bool _combatDisabled;

    public bool IsInCombat { get; set; }

    public bool IsPlayerInRedZone() => _playerInRedZone;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        FindReferences();
    }

    private void FindReferences()
    {
        if (playerObject == null)
            playerObject = GameObject.FindGameObjectWithTag("Player");
        if (enemyObject == null)
            enemyObject = GameObject.Find("Enemy");

        if (playerObject != null)
        {
            player = playerObject.GetComponent<PlayerController>();
            playerHealth = playerObject.GetComponent<HealthSystem>();
        }
        if (enemyObject != null)
        {
            enemy = enemyObject.GetComponent<EnemyAI>();
            enemyHealth = enemyObject.GetComponent<HealthSystem>();
        }
    }

    private void Update()
    {
        if (state == CombatState.PlayerTurn)
            HandlePlayerInput();
    }

    private void HandlePlayerInput()
    {
        if (player == null || player.IsMoving()) return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log("[Combat] Player fled!");
            if (AffinitySystem.Instance != null)
                AffinitySystem.Instance.OnFlee();
            EndBattle(VictoryOrDefeat.Escape);
            return;
        }

        for (int i = 0; i < 5; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i) || Input.GetKeyDown(KeyCode.Keypad1 + i))
            {
                CastSpell(i);
                return;
            }
        }

        if (Input.GetKeyDown(KeyCode.Q) && enemy != null && enemy.isAlive && IsPlayerAdjacentToEnemy())
        {
            HeavyAttack();
            return;
        }

        if (Input.GetKeyDown(KeyCode.Space) && enemy != null && enemy.isAlive && IsPlayerAdjacentToEnemy())
        {
            PlayerAttackEnemy();
            return;
        }

        int dx = 0, dz = 0;
        if (Input.GetKeyDown(KeyCode.W)) dz = 1;
        else if (Input.GetKeyDown(KeyCode.S)) dz = -1;
        else if (Input.GetKeyDown(KeyCode.A)) dx = -1;
        else if (Input.GetKeyDown(KeyCode.D)) dx = 1;
        else return;

        Vector3 fwd = player.GetCameraForward();
        Vector3 right = player.GetCameraRight();

        Vector3 worldDir = fwd * dz + right * dx;
        int moveX = Mathf.RoundToInt(worldDir.x);
        int moveZ = Mathf.RoundToInt(worldDir.z);

        if (moveX == 0 && moveZ == 0)
        {
            int priorityDz = dz != 0 ? (dz > 0 ? 1 : -1) : 0;
            int priorityDx = dx != 0 ? (dx > 0 ? 1 : -1) : 0;
            moveX = priorityDx;
            moveZ = priorityDz;
        }

        int targetX = player.currentX + moveX;
        int targetZ = player.currentZ + moveZ;

        if (!GridManager.IsValidMove(targetX, targetZ))
            return;

        if (enemy != null && enemy.isAlive && enemy.gridX == targetX && enemy.gridZ == targetZ)
        {
            PlayerAttackEnemy();
            return;
        }

        if (AffinitySystem.Instance != null)
            AffinitySystem.Instance.OnMove();

        player.CombatMoveTo(targetX, targetZ);
        EndPlayerTurn();
    }

    private bool TryCrit(ref int damage)
    {
        AffinitySystem aff = AffinitySystem.Instance;
        if (aff == null) return false;
        float chance = aff.GetCritChance();
        if (chance > 0 && Random.value < chance)
        {
            damage = Mathf.RoundToInt(damage * 1.5f);
            return true;
        }
        return false;
    }

    private void PlayerAttackEnemy()
    {
        if (playerHealth == null || playerHealth.Stamina < 5)
        {
            Debug.Log("[Combat] Not enough Stamina!");
            return;
        }

        playerHealth.SpendStamina(5);
        // TODO: Заменить заглушку на реальный звук
        if (AudioManager.Instance != null) AudioManager.Instance.PlayAttackSound();

        int baseDmg = WeaponSystem.Instance != null ? WeaponSystem.Instance.GetAttackDamage() : 15;
        int finalDmg = playerHealth != null ? playerHealth.GetDamageModifier(baseDmg) : baseDmg;
        bool crit = TryCrit(ref finalDmg);
        enemy.TakeDamage(finalDmg);
        Debug.Log($"[Combat] Player attacks enemy for {finalDmg}{(crit ? " (CRIT!)" : "")}!");

        if (StatsManager.Instance != null)
            StatsManager.Instance.AddDamageDealt(finalDmg);

        if (AffinitySystem.Instance != null)
            AffinitySystem.Instance.OnAttack();

        if (!enemy.isAlive)
        {
            if (enemyObject != null && enemyObject.GetComponent<AngelBoss>() != null)
            {
                HandleAngelDefeated();
                return;
            }
            EndBattle(VictoryOrDefeat.Victory);
            return;
        }

        EndPlayerTurn();
    }

    private void HeavyAttack()
    {
        // TODO: Заменить заглушку на реальный звук
        if (AudioManager.Instance != null) AudioManager.Instance.PlayAttackSound();

        if (playerHealth == null || playerHealth.Stamina < 25)
        {
            Debug.Log("[Combat] Not enough Stamina for Heavy Attack!");
            return;
        }

        playerHealth.SpendStamina(25);
        int baseDmg = WeaponSystem.Instance != null ? WeaponSystem.Instance.GetAttackDamage() : 15;
        int finalDmg = playerHealth.GetDamageModifier(baseDmg * 2 + (AffinitySystem.Instance?.GetAttackDamageBonus() ?? 0));
        bool crit = TryCrit(ref finalDmg);
        enemy.TakeDamage(finalDmg);
        Debug.Log($"[Combat] Player uses HEAVY ATTACK for {finalDmg}{(crit ? " (CRIT!)" : "")}!");

        if (StatsManager.Instance != null)
            StatsManager.Instance.AddDamageDealt(finalDmg);

        if (AffinitySystem.Instance != null)
            AffinitySystem.Instance.OnHeavyAttack();

        if (!enemy.isAlive)
        {
            if (enemyObject != null && enemyObject.GetComponent<AngelBoss>() != null)
            {
                HandleAngelDefeated();
                return;
            }
            EndBattle(VictoryOrDefeat.Victory);
            return;
        }

        EndPlayerTurn();
    }

    private void HandleAngelDefeated()
    {
        Debug.Log("[Combat] Angel defeated! Presenting ending choice...");
        if (GameEndingManager.Instance != null)
            GameEndingManager.Instance.angelDefeated = true;
        if (UIManager.Instance != null)
            UIManager.Instance.ShowEndingChoice();
    }

    private void CastSpell(int index)
    {
        if (playerHealth != null && playerHealth.IsMagicBlocked())
        {
            Debug.Log("[Combat] Magic blocked by armor!");
            if (UIManager.Instance != null)
                UIManager.Instance.ShowMessage("Магия заблокирована бронёй!");
            return;
        }

        // TODO: Заменить заглушку на реальный звук
        if (AudioManager.Instance != null) AudioManager.Instance.PlayMagicSound();

        SpellData spell = SpellDatabase.Spells[index];
        Debug.Log($"[Combat] Casting {spell.name}...");

        AffinitySystem aff = AffinitySystem.Instance;
        int hpReduction = aff != null ? aff.GetSpellHpReduction() : 0;
        int adjustedHpCost = Mathf.Max(0, spell.hpCost - hpReduction);

        if (playerHealth.Health <= adjustedHpCost)
        {
            Debug.Log("[Combat] Not enough HP!");
            return;
        }
        if (playerHealth.Stamina < spell.staminaCost)
        {
            Debug.Log("[Combat] Not enough Stamina!");
            return;
        }

        if (adjustedHpCost > 0) playerHealth.TakeDamage(adjustedHpCost);
        if (spell.staminaCost > 0) playerHealth.SpendStamina(spell.staminaCost);

        if (StatsManager.Instance != null)
            StatsManager.Instance.AddSpellCast();

        if (spell.effect == SpellEffect.Empower)
        {
            playerHealth.ApplyEmpower(1);
            Debug.Log("[Combat] Empowered!");
            if (aff != null) aff.OnMagicCast();
            EndPlayerTurn();
            return;
        }

        ComboSystem.ComboResult combo = playerHealth.HasEmpower
            ? ComboSystem.CheckCombo(index, true)
            : ComboSystem.ComboResult.None;

        if (combo != ComboSystem.ComboResult.None)
        {
            playerHealth.ClearStatusEffects();
            ComboSystem.ExecuteCombo(combo, playerHealth, enemyHealth, player);
            if (enemy == null || !enemy.isAlive)
            {
                EndBattle(VictoryOrDefeat.Victory);
                return;
            }
            EndPlayerTurn();
            return;
        }

        if (spell.effect == SpellEffect.Heal)
        {
            playerHealth.Heal(spell.damage);
            Debug.Log($"[Combat] Healed for {spell.damage} HP");
            if (aff != null) aff.OnMagicCast();
            EndPlayerTurn();
            return;
        }

        if (enemy == null || !enemy.isAlive || enemyHealth == null)
        {
            EndPlayerTurn();
            return;
        }

        float magicMult = aff != null ? aff.GetMagicDamageMultiplier() : 1f;
        int calculatedDmg = Mathf.RoundToInt(playerHealth.GetDamageModifier(spell.damage) * magicMult);
        bool isCrit = TryCrit(ref calculatedDmg);

        GameObject projObj = new GameObject($"{spell.name}Projectile");
        projObj.transform.position = playerObject.transform.position + Vector3.up * 1.5f;

        MagicProjectile projectile = projObj.AddComponent<MagicProjectile>();
        projectile.target = enemyObject.transform;
        projectile.magicType = spell.effect;
        projectile.color = spell.color;
        projectile.speed = 15f;

        projectile.OnHit += () =>
        {
            if (enemyHealth == null) return;

            enemyHealth.TakeDamage(calculatedDmg);
            Debug.Log($"[Combat] {spell.name} deals {calculatedDmg}{(isCrit ? " (CRIT!)" : "")} damage");

            switch (spell.effect)
            {
                case SpellEffect.Burn:
                    enemyHealth.ApplyBurn(3);
                    break;
                case SpellEffect.Weaken:
                    enemyHealth.ApplyWeaken(2);
                    enemyHealth.SetWet(true);
                    break;
                case SpellEffect.Freeze:
                    if (enemyHealth.IsWet)
                        enemyHealth.ApplyFreeze(2);
                    break;
            }

            if (aff != null) aff.OnMagicCast();

            if (enemy == null || !enemy.isAlive)
            {
                if (enemyObject != null && enemyObject.GetComponent<AngelBoss>() != null)
                {
                    HandleAngelDefeated();
                    return;
                }
                EndBattle(VictoryOrDefeat.Victory);
                return;
            }

            EndPlayerTurn();
        };
    }

    private bool IsPlayerAdjacentToEnemy()
    {
        if (player == null || enemy == null) return false;
        int dx = Mathf.Abs(player.currentX - enemy.gridX);
        int dz = Mathf.Abs(player.currentZ - enemy.gridZ);
        return dx + dz == 1;
    }

    private void EndPlayerTurn()
    {
        _playerInRedZone = player != null && GridManager.IsRedZone(player.currentX, player.currentZ);
        state = CombatState.EnemyTurn;
        UIManager.Instance?.ForceUpdateUI();

        AffinitySystem aff = AffinitySystem.Instance;
        float extraChance = 0f;
        if (aff != null)
        {
            extraChance = aff.GetAgilityDoubleTurnChance() + aff.GetTacticsDoubleTurnChance();
        }
        _extraTurn = extraChance > 0 && Random.value < extraChance;

        if (_extraTurn)
        {
            Debug.Log("[Combat] Extra turn!");
            Invoke(nameof(GrantExtraTurn), 0.4f);
        }
        else
        {
            Invoke(nameof(EnemyTurn), 0.4f);
        }
    }

    private void GrantExtraTurn()
    {
        if (playerHealth != null && playerHealth.Health <= 0) return;
        state = CombatState.PlayerTurn;
        UIManager.Instance?.ForceUpdateUI();
        Debug.Log("[Combat] Player gets an extra turn!");
    }

    private void EnemyTurn()
    {
        if (state != CombatState.EnemyTurn) return;

        if (enemyHealth != null) enemyHealth.ProcessStatusEffects();

        if (enemy == null || !enemy.isAlive)
        {
            if (enemyObject != null && enemyObject.GetComponent<AngelBoss>() != null)
            {
                HandleAngelDefeated();
                return;
            }
            EndBattle(VictoryOrDefeat.Victory);
            return;
        }

        int actions = _playerInRedZone ? 2 : 1;

        for (int i = 0; i < actions; i++)
        {
            if (enemyHealth != null && enemyHealth.IsFrozen)
            {
                Debug.Log("[Combat] Enemy is frozen, skipping turn!");
                break;
            }

            if (enemy != null && enemy.isAlive)
            {
                if (CanEvade())
                {
                    Debug.Log("[Combat] Player evaded attack!");
                    if (UIManager.Instance != null)
                        UIManager.Instance.ShowMessage("Уклонение!");
                    if (CanCounterattack())
                    {
                        int counterDmg = Mathf.RoundToInt((WeaponSystem.Instance != null ? WeaponSystem.Instance.GetAttackDamage() : 15) * 0.5f);
                        enemy.TakeDamage(counterDmg);
                        Debug.Log($"[Combat] Counterattack for {counterDmg}!");
                        if (UIManager.Instance != null)
                            UIManager.Instance.ShowMessage($"Контратака! {counterDmg} урона");
                        if (StatsManager.Instance != null)
                            StatsManager.Instance.AddDamageDealt(counterDmg);
                    }
                }
                else
                {
                    enemy.TakeTurn();
                }
            }

            if (playerHealth != null && playerHealth.Health <= 0)
            {
                EndBattle(VictoryOrDefeat.Defeat);
                return;
            }
        }

        if (playerHealth != null) playerHealth.ProcessStatusEffects();

        if (playerHealth != null && playerHealth.Health <= 0)
        {
            EndBattle(VictoryOrDefeat.Defeat);
            return;
        }

        EndEnemyTurn();
    }

    private void EndEnemyTurn()
    {
        state = CombatState.PlayerTurn;
        UIManager.Instance?.ForceUpdateUI();
        Debug.Log("[Combat] Player's turn.");
    }

    private void EndBattle(VictoryOrDefeat result)
    {
        Debug.Log($"[Combat] {result}");

        StatsManager stats = StatsManager.Instance;
        AchievementSystem achievements = AchievementSystem.Instance;

        if (result == VictoryOrDefeat.Escape)
        {
            if (stats != null) stats.AddFlee();
            if (achievements != null) achievements.CheckFugitive(stats);

            // TODO: Заменить заглушку на реальный звук
            if (AudioManager.Instance != null) AudioManager.Instance.PlayEscapeSound();

            if (playerHealth != null) playerHealth.ExitCombat();
            if (enemyHealth != null) enemyHealth.ClearStatusEffects();

            Rigidbody playerRb = playerObject != null ? playerObject.GetComponent<Rigidbody>() : null;
            if (playerRb != null) playerRb.isKinematic = false;

            DestroyBattleGrid();
            state = CombatState.Idle;

            _combatDisabled = true;
            Invoke(nameof(EnableCombatTrigger), 3f);

            UIManager.Instance?.ForceUpdateUI();
            Debug.Log("[Combat] Player escaped — grid destroyed, combat disabled for 3s.");
            return;
        }

        state = result == VictoryOrDefeat.Defeat ? CombatState.Defeat : CombatState.Victory;

        if (result == VictoryOrDefeat.Victory)
        {
            if (stats != null) stats.AddWin();
            if (achievements != null)
            {
                achievements.CheckFirstVictory(stats);
                achievements.CheckWarrior(stats);
            }

            // TODO: Заменить заглушку на реальный звук
            if (AudioManager.Instance != null) AudioManager.Instance.PlayVictorySound();
        }
        else if (result == VictoryOrDefeat.Defeat)
        {
            if (stats != null) stats.AddDeath();

            // TODO: Заменить заглушку на реальный звук
            if (AudioManager.Instance != null) AudioManager.Instance.PlayDefeatSound();
        }

        if (result == VictoryOrDefeat.Victory && UIManager.Instance != null)
            UIManager.Instance.ShowVictoryDefeat("ПОБЕДА!", new Color(0.78f, 0.66f, 0.49f));
        else if (result == VictoryOrDefeat.Defeat && UIManager.Instance != null)
            UIManager.Instance.ShowVictoryDefeat("ПОРАЖЕНИЕ!", new Color(0.83f, 0.18f, 0.18f));

        if (playerHealth != null) playerHealth.ExitCombat();
        if (enemyHealth != null) enemyHealth.ClearStatusEffects();

        if (result == VictoryOrDefeat.Victory)
        {
            if (enemyObject != null && enemyObject.GetComponent<MinibossController>() != null)
            {
                MinibossController mb = enemyObject.GetComponent<MinibossController>();
                HealthSystem ehs = enemyObject.GetComponent<HealthSystem>();
                if (ehs != null) ehs.SetHealthDirect(0);
                mb.OnBossDeath();
            }
            AutoSaveAfterVictory();
        }

        UIManager.Instance?.ForceUpdateUI();

        Invoke(nameof(ReturnToIdle), 3f);
    }

    private void AutoSaveAfterVictory()
    {
        GameData data = new GameData();
        if (playerObject != null)
        {
            data.playerX = playerObject.transform.position.x;
            data.playerY = playerObject.transform.position.y;
            data.playerZ = playerObject.transform.position.z;
            if (playerHealth != null)
            {
                data.playerHP = playerHealth.Health;
                data.playerStamina = playerHealth.Stamina;
            }
        }
        if (enemyObject != null)
        {
            data.enemyX = enemyObject.transform.position.x;
            data.enemyY = enemyObject.transform.position.y;
            data.enemyZ = enemyObject.transform.position.z;
            if (enemyHealth != null)
            {
                data.enemyHP = enemyHealth.Health;
                data.enemyExists = true;
                data.enemyAlive = false;
            }
        }
        data.sceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        data.defeatedMinibosses = LocationManager.Instance != null ? LocationManager.Instance.defeatedMinibossesMask : 0;
        data.locationProgress = LocationManager.Instance != null ? LocationManager.Instance.currentLocationIndex : 0;

        if (AffinitySystem.Instance != null)
        {
            data.affinityStrength = AffinitySystem.Instance.StrengthPoints;
            data.affinityMagic = AffinitySystem.Instance.MagicPoints;
            data.affinityAgility = AffinitySystem.Instance.AgilityPoints;
            data.affinityTactics = AffinitySystem.Instance.TacticsPoints;
        }

        if (GameEndingManager.Instance != null)
        {
            data.endingType = GameEndingManager.Instance.currentEnding.ToString();
            data.angelDefeated = GameEndingManager.Instance.angelDefeated;
        }

        LootTracker.SaveToGameData(data);
        SaveSystem.SaveGame(data);
    }

    private void ReturnToIdle()
    {
        Rigidbody playerRb = playerObject != null ? playerObject.GetComponent<Rigidbody>() : null;
        if (playerRb != null) playerRb.isKinematic = false;

        bool wasDefeat = state == CombatState.Defeat;
        DestroyBattleGrid();

        state = CombatState.Idle;
        UIManager.Instance?.ForceUpdateUI();

        if (wasDefeat && LocationManager.Instance != null &&
            LocationManager.Instance.IsLocationScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name))
        {
            Debug.Log("[Combat] Player died in location - respawning...");
            LocationManager.Instance.RespawnAtCurrentLocation();
        }
    }

    public void StartCombat()
    {
        FindReferences();
        if (player == null || enemy == null) return;

        CreateBattleGrid();

        player.SnapToGrid();
        enemy.SnapToGrid();

        Rigidbody playerRb = playerObject.GetComponent<Rigidbody>();
        if (playerRb != null) playerRb.isKinematic = true;

        Rigidbody enemyRb = enemyObject.GetComponent<Rigidbody>();
        if (enemyRb != null) enemyRb.isKinematic = true;

        playerHealth.EnterCombat();
        if (enemyHealth != null) enemyHealth.EnterCombat();

        IsInCombat = true;
        state = CombatState.PlayerTurn;
        UIManager.Instance?.ForceUpdateUI();
        Debug.Log("[Combat] Battle started! Player's turn.");
    }

    private void EnableCombatTrigger()
    {
        _combatDisabled = false;
    }

    public void TriggerCombat()
    {
        if (_combatDisabled)
        {
            Debug.Log("[Combat] Combat disabled (recent escape), ignoring trigger.");
            return;
        }
        if (state == CombatState.Idle)
            StartCombat();
    }

    public bool IsEnemyOnCell(int x, int z)
    {
        return enemy != null && enemy.isAlive && enemy.gridX == x && enemy.gridZ == z;
    }

    public HealthSystem GetEnemyHealth()
    {
        return enemyHealth;
    }

    public bool IsCombatActive()
    {
        return state != CombatState.Idle;
    }

    public void SetEnemyObject(GameObject enemyObj)
    {
        enemyObject = enemyObj;
        enemy = enemyObj != null ? enemyObj.GetComponent<EnemyAI>() : null;
        enemyHealth = enemyObj != null ? enemyObj.GetComponent<HealthSystem>() : null;
    }

    public void SetArenaEnemies(List<EnemyAI> enemies)
    {
        Debug.Log($"[Combat] Arena combat with {enemies.Count} enemies.");
    }

    public void EnemyCastProjectile(Vector3 targetPosition, int damage)
    {
        if (enemyObject == null || playerObject == null) return;

        GameObject projObj = new GameObject("FireballProjectile");
        projObj.transform.position = enemyObject.transform.position + Vector3.up * 1.5f;

        MagicProjectile projectile = projObj.AddComponent<MagicProjectile>();
        projectile.target = playerObject.transform;
        projectile.magicType = SpellEffect.Burn;
        projectile.color = new Color(1f, 0.3f, 0f);
        projectile.speed = 12f;

        projectile.OnHit += () =>
        {
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
                Debug.Log($"[Combat] Fireball hits player for {damage}!");
            }

            if (playerHealth != null && playerHealth.Health <= 0)
                EndBattle(VictoryOrDefeat.Defeat);
        };
    }

    public bool RollEvasion()
    {
        AffinitySystem aff = AffinitySystem.Instance;
        if (aff == null) return false;
        return aff.GetEvasionChance() > 0 && Random.value < aff.GetEvasionChance();
    }

    private bool CanEvade()
    {
        AffinitySystem aff = AffinitySystem.Instance;
        if (aff == null) return false;
        return aff.AgilityLevel >= 5 && aff.TacticsLevel >= 3 && Random.value < 0.2f;
    }

    private bool CanCounterattack()
    {
        AffinitySystem aff = AffinitySystem.Instance;
        if (aff == null) return false;
        return aff.AgilityLevel >= 5 && aff.TacticsLevel >= 3;
    }

    private void CreateBattleGrid()
    {
        battleGrid = new GameObject("BattleGrid");

        Vector3 playerPos = playerObject.transform.position;
        Vector3 enemyPos = enemyObject.transform.position;

        float midX = (playerPos.x + enemyPos.x) / 2f;
        float midZ = (playerPos.z + enemyPos.z) / 2f;

        float offsetX = midX - 4.5f;
        float offsetZ = midZ - 4.5f;

        battleGrid.transform.position = new Vector3(offsetX, 0, offsetZ);

        Color blueFill = new Color(0, 0.4f, 1, 0.12f);
        Color redFill = new Color(1, 0.15f, 0.15f, 0.18f);
        Color blueEdge = new Color(0, 0.4f, 1, 0.35f);
        Color redEdge = new Color(1, 0.35f, 0.35f, 0.4f);

        for (int x = 0; x < 10; x++)
        {
            for (int z = 0; z < 10; z++)
            {
                bool isRed = x <= 1 || x >= 8 || z <= 1 || z >= 8;

                GameObject cell = GameObject.CreatePrimitive(PrimitiveType.Cube);
                cell.name = $"Cell_{x}_{z}";
                cell.transform.SetParent(battleGrid.transform);
                cell.transform.localPosition = new Vector3(x, 0.1f, z);
                cell.transform.localScale = new Vector3(1, 0.1f, 1);

                Renderer rend = cell.GetComponent<Renderer>();
                Material mat = new Material(Shader.Find("Standard"));
                mat.color = isRed ? redFill : blueFill;
                mat.SetFloat("_Mode", 3);
                mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                mat.SetInt("_ZWrite", 0);
                mat.DisableKeyword("_ALPHATEST_ON");
                mat.EnableKeyword("_ALPHABLEND_ON");
                mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
                mat.renderQueue = 3000;
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", isRed
                    ? new Color(1f, 0.15f, 0.15f) * 0.25f
                    : new Color(0f, 0.4f, 1f) * 0.25f);
                rend.material = mat;

                GameObject wire = new GameObject("Wireframe");
                wire.transform.SetParent(cell.transform);
                wire.transform.localPosition = new Vector3(-0.5f, 0.05f, -0.5f);

                LineRenderer lr = wire.AddComponent<LineRenderer>();
                lr.positionCount = 5;
                lr.SetPositions(new Vector3[] {
                    new Vector3(0, 0, 0),
                    new Vector3(1, 0, 0),
                    new Vector3(1, 0, 1),
                    new Vector3(0, 0, 1),
                    new Vector3(0, 0, 0)
                });
                lr.startWidth = 0.02f;
                lr.endWidth = 0.02f;
                lr.material = new Material(Shader.Find("Sprites/Default"));
                lr.startColor = isRed ? redEdge : blueEdge;
                lr.endColor = isRed ? redEdge : blueEdge;
                lr.useWorldSpace = false;
            }
        }

        battleGrid.AddComponent<GridManager>();
        Debug.Log("[Combat] BattleGrid created");
    }

    private void DestroyBattleGrid()
    {
        if (battleGrid != null)
        {
            Destroy(battleGrid);
            battleGrid = null;
        }
    }
}

public enum VictoryOrDefeat { Victory, Defeat, Escape }
