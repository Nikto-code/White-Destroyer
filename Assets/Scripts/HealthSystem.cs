using System;
using UnityEngine;

public class HealthSystem : MonoBehaviour
{
    public const int BaseMaxHealth = 100;
    public const int BaseMaxStamina = 100;

    [Header("Current values")]
    [SerializeField] private int _health = BaseMaxHealth;
    [SerializeField] private int _stamina = BaseMaxStamina;

    [Header("Combat status")]
    [SerializeField] private bool _inCombat = false;

    private int _burnTurns;
    private int _weakenTurns;
    private int _frozenTurns;
    private int _empowerTurns;
    private bool _isWet;

    public event Action<int> OnHealthChanged;
    public event Action<int> OnStaminaChanged;
    public event Action<string> OnStatusChanged;
    public event Action OnDeath;

    public int MaxHealth => BaseMaxHealth + (AffinitySystem.Instance?.GetMaxHealthBonus() ?? 0);
    public int MaxStamina => BaseMaxStamina + (AffinitySystem.Instance?.GetMaxStaminaBonus() ?? 0);

    public int Health
    {
        get => _health;
        private set => SetHealth(value);
    }

    public int Stamina
    {
        get => _stamina;
        private set => SetStamina(value);
    }

    public bool InCombat
    {
        get => _inCombat;
        private set => _inCombat = value;
    }

    public bool HasBurn    => _burnTurns > 0;
    public bool HasWeaken  => _weakenTurns > 0;
    public bool IsFrozen   => _frozenTurns > 0;
    public bool HasEmpower => _empowerTurns > 0;
    public bool IsWet      => _isWet;
    public int  BurnTurns  => _burnTurns;

    public void ApplyBurn(int turns)    { _burnTurns = Mathf.Max(_burnTurns, turns); OnStatusChanged?.Invoke("Burn"); }
    public void ApplyWeaken(int turns)  { _weakenTurns = Mathf.Max(_weakenTurns, turns); OnStatusChanged?.Invoke("Weaken"); }
    public void ApplyFreeze(int turns)  { _frozenTurns = Mathf.Max(_frozenTurns, turns); OnStatusChanged?.Invoke("Frozen"); }
    public void ApplyEmpower(int turns) { _empowerTurns = Mathf.Max(_empowerTurns, turns); OnStatusChanged?.Invoke("Empower"); }
    public void SetWet(bool wet)        { _isWet = wet; if (wet) OnStatusChanged?.Invoke("Wet"); }

    private void Awake()
    {
        _health  = BaseMaxHealth;
        _stamina = BaseMaxStamina;
    }

    private void OnEnable()
    {
        InvokeRepeating(nameof(RegenerateStamina), 1f, 1f);
    }

    private void OnDisable()
    {
        CancelInvoke(nameof(RegenerateStamina));
    }

    public void TakeDamage(int amount)
    {
        if (amount <= 0) return;
        Health = Mathf.Max(0, _health - amount);
    }

    public void Heal(int amount)
    {
        if (amount <= 0) return;
        Health = Mathf.Min(MaxHealth, _health + amount);
    }

    public void SpendStamina(int amount)
    {
        if (amount <= 0) return;
        Stamina = Mathf.Max(0, _stamina - amount);
    }

    public void EnterCombat()
    {
        InCombat = true;
        ClearStatusEffects();
    }

    public void ExitCombat()
    {
        InCombat = false;
        ClearStatusEffects();
    }

    public void ClearStatusEffects()
    {
        _burnTurns = 0;
        _weakenTurns = 0;
        _frozenTurns = 0;
        _empowerTurns = 0;
        _isWet = false;
    }

    public void ProcessStatusEffects()
    {
        if (_burnTurns > 0)
        {
            TakeDamage(5);
            _burnTurns--;
            OnStatusChanged?.Invoke("BurnTick");
        }
        if (_weakenTurns > 0) _weakenTurns--;
        if (_frozenTurns > 0) _frozenTurns--;
        if (_empowerTurns > 0) _empowerTurns--;
    }

    private void SetHealth(int value)
    {
        bool wasAlive = _health > 0;
        _health = Mathf.Clamp(value, 0, MaxHealth);
        OnHealthChanged?.Invoke(_health);
        if (wasAlive && _health <= 0)
            OnDeath?.Invoke();
    }

    private void SetStamina(int value)
    {
        _stamina = Mathf.Clamp(value, 0, MaxStamina);
        OnStaminaChanged?.Invoke(_stamina);
    }

    public void SetHealthDirect(int value)
    {
        _health = Mathf.Clamp(value, 0, MaxHealth);
        OnHealthChanged?.Invoke(_health);
    }

    public void SetStaminaDirect(int value)
    {
        _stamina = Mathf.Clamp(value, 0, MaxStamina);
        OnStaminaChanged?.Invoke(_stamina);
    }

    public int GetDamageModifier(int baseDamage)
    {
        int final = baseDamage;
        if (_empowerTurns > 0) final = Mathf.RoundToInt(final * 1.35f);
        return final;
    }

    private void RegenerateStamina()
    {
        if (InCombat) return;
        if (_stamina < MaxStamina)
            Stamina = Mathf.Min(MaxStamina, _stamina + 10);
    }
}
