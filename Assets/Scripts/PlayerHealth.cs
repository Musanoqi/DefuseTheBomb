using UnityEngine;
using UnityEngine.Events;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 100;
    private int currentHealth;

    [Header("Events")]
    public UnityEvent onTakeDamage;
    public UnityEvent onPlayerDeath;

    private bool isDead = false;

    private void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damageAmount)
    {
        if (isDead) return;

        currentHealth -= damageAmount;
        Debug.Log($"🩸 Player Terluka! Sisa HP: {currentHealth}");

        // Memicu efek visual (misal layar memerah/vignette) jika dipasang
        onTakeDamage?.Invoke();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        isDead = true;
        Debug.LogError("💀 Player MENINGGAL! Game Over.");
        
        onPlayerDeath?.Invoke();
        
        // Beritahu Game Manager bahwa player kalah
        if (GameManager.Instance != null)
        {
            GameManager.Instance.TriggerGameOver();
        }
    }

    // Fungsi pembantu untuk UI atau Medkit nanti
    public float GetHealthPercentage()
    {
        return (float)currentHealth / maxHealth;
    }
    public void Heal(int healAmount)
    {
        if (isDead) return;

        currentHealth += healAmount;
        // Membatasi agar currentHealth tidak melebihi maxHealth
        currentHealth = Mathf.Min(currentHealth, maxHealth); 
        
        Debug.Log($"💖 Player disembuhkan! HP sekarang: {currentHealth}");
    }
}