using UnityEngine;

public class JavaStatusEffectManager : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] PlayerShield playerShield;

    [Header("Durations")]
    [SerializeField] float npeDuration = 8f;
    [SerializeField] float aioobeDuration = 8f;
    [SerializeField] float loopDuration = 6f;
    [SerializeField] float castDuration = 10f;

    float npeTimer, aioobeTimer, loopTimer, castTimer;

    // 外部が参照できる
    public bool BuffDisabled => npeTimer > 0f;
    public float SpeedMultiplier => (loopTimer > 0f) ? 0.8f : 1f;
    public float JumpMultiplier => (aioobeTimer > 0f) ? 0.85f : 1f;
    public float MultiplierCapFactor => (castTimer > 0f) ? 0.7f : 1f;

    void Update()
    {
        float dt = Time.unscaledDeltaTime;
        if (npeTimer > 0f) npeTimer -= dt;
        if (aioobeTimer > 0f) aioobeTimer -= dt;
        if (loopTimer > 0f) loopTimer -= dt;
        if (castTimer > 0f) castTimer -= dt;
    }

    public void ApplyEffect(JavaEffectType type)
    {
        switch (type)
        {
            case JavaEffectType.UnitTestPassed:
                GrantShield(); // 正解バフ
                break;

            case JavaEffectType.NullPointerException:
                npeTimer = Mathf.Max(npeTimer, npeDuration);
                break;

            case JavaEffectType.ArrayIndexOutOfBoundsException:
                aioobeTimer = Mathf.Max(aioobeTimer, aioobeDuration);
                break;

            case JavaEffectType.InfiniteLoop:
                loopTimer = Mathf.Max(loopTimer, loopDuration);
                break;

            case JavaEffectType.ClassCastException:
                castTimer = Mathf.Max(castTimer, castDuration);
                break;
        }
    }

    // ★外から直接呼ばせない（ApplyEffect経由で統一）
    void GrantShield()
    {
        if (BuffDisabled) return; // NPE中はバフ無効
        if (!playerShield) return;

        playerShield.AddCharge(1);
    }

    public float NpeRemaining => Mathf.Max(0f, npeTimer);
    public float AioobeRemaining => Mathf.Max(0f, aioobeTimer);
    public float LoopRemaining => Mathf.Max(0f, loopTimer);
    public float CastRemaining => Mathf.Max(0f, castTimer);

    public bool HasAnyDebuff =>
        NpeRemaining > 0f || AioobeRemaining > 0f || LoopRemaining > 0f || CastRemaining > 0f;
}
