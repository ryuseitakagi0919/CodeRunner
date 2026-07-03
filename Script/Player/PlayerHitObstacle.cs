using UnityEngine;

[RequireComponent(typeof(PlayerHealth))]
public class PlayerHitObstacle : MonoBehaviour
{
    [Header("Damage Settings")]
    [SerializeField] string obstacleTag = "Obstacle";
    [SerializeField] int damage = 1;

    PlayerHealth health;
    PlayerShield shield;

    void Awake()
    {
        health = GetComponent<PlayerHealth>();
        shield = GetComponent<PlayerShield>(); // ñ≥ÇØÇÍÇŒnullÇ≈OK
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(obstacleTag)) return;
        ApplyHit();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (!collision.collider.CompareTag(obstacleTag)) return;
        ApplyHit();
    }

    void ApplyHit()
    {
        // ÉVÅ[ÉãÉhÇ™Ç†ÇÍÇŒHPÇÕå∏ÇÁÇ≥Ç»Ç¢
        if (shield != null && shield.ConsumeOne())
        {
            AudioManager.I?.Shield();
            return;
        }

        AudioManager.I?.Hit();
        health.TakeDamage(damage);
    }
}
