using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("HP")]
    [SerializeField] int maxHP = 3;
    [SerializeField] float invincibleSeconds = 0.8f;

    public int MaxHP => maxHP;
    public int CurrentHP { get; private set; }

    public bool IsInvincible => invincibleTimer > 0f;

    public event Action<int, int> OnHPChanged; // (current, max)
    public event Action OnDamaged;
    public event Action OnDied;

    float invincibleTimer;

    void Awake()
    {
        CurrentHP = maxHP;
        OnHPChanged?.Invoke(CurrentHP, maxHP);
    }

    void Update()
    {
        if (invincibleTimer > 0f)
            invincibleTimer -= Time.unscaledDeltaTime; // ƒQ[ƒ€’â~’†‚àŒ¸‚ç‚³‚È‚¢‚È‚çunscaled‚ÅOK
    }

    public void TakeDamage(int amount)
    {
        if (amount <= 0) return;
        if (CurrentHP <= 0) return;
        if (IsInvincible) return;

        CurrentHP = Mathf.Max(0, CurrentHP - amount);
        invincibleTimer = invincibleSeconds;

        OnHPChanged?.Invoke(CurrentHP, maxHP);
        OnDamaged?.Invoke();

        if (CurrentHP <= 0)
            OnDied?.Invoke();
    }

    public void Heal(int amount)
    {
        if (amount <= 0) return;
        if (CurrentHP <= 0) return;

        CurrentHP = Mathf.Min(maxHP, CurrentHP + amount);
        OnHPChanged?.Invoke(CurrentHP, maxHP);
    }

    public void ResetHP()
    {
        CurrentHP = maxHP;
        invincibleTimer = 0f;
        OnHPChanged?.Invoke(CurrentHP, maxHP);
    }
}
