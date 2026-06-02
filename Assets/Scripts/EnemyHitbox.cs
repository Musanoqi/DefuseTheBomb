using UnityEngine;

public class EnemyHitbox : MonoBehaviour
{
    public enum HitboxType { Normal, Headshot }

    [Header("Hitbox Configurations")]
    public HitboxType type = HitboxType.Normal;

    private EnemyHealth mainEnemyHealth;

    private void Awake()
    {
        if (mainEnemyHealth == null)
        {
            mainEnemyHealth = GetComponentInParent<EnemyHealth>();
        }
    }

    public void ProcessHit(float baseDamage)
    {
        float damageToApply = baseDamage;

        if (type == HitboxType.Headshot)
        {
            damageToApply = 50f;
            Debug.Log("💥 HEADSHOT! Damage diatur ke 50 HP.");
        }
        else
        {
            damageToApply = 25f;
            Debug.Log("🎯 HIT BADAN! Damage diatur ke 25 HP.");
        }

        if (mainEnemyHealth != null)
        {
            mainEnemyHealth.TakeDamage(Mathf.RoundToInt(damageToApply));
        }
    }
}