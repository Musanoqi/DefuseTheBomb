using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 100;
    private int currentHealth;

    [Header("Drop Item Settings")]
    [SerializeField] private GameObject codePaperPrefab; 

    [Header("Audio Settings")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip deathSFX; // Masukkan audio erangan mati di sini

    private Animator animator;
    private UnityEngine.AI.NavMeshAgent agent;
    private EnemyAI enemyAIScript;
    private bool isDead = false;

    private bool carriesCode = false;
    private SecretCodePaper.CodeType myCodeType;
    private string mySecretCode = "";

    private void Start()
    {
        currentHealth = maxHealth;
        animator = GetComponent<Animator>();
        agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
        enemyAIScript = GetComponent<EnemyAI>();

        // Otomatis ambil AudioSource kalau lupa ditarik di Inspector
        if (audioSource == null) audioSource = GetComponent<AudioSource>();
    }

    public void SetupDropCode(SecretCodePaper.CodeType type, string codeValue)
    {
        carriesCode = true;
        myCodeType = type;
        mySecretCode = codeValue;
    }

    public void TakeDamage(int damageAmount)
    {
        if (isDead) return;

        currentHealth -= damageAmount;
        Debug.Log($"{gameObject.name} Terkena Tembakan! Sisa HP: {currentHealth}");

        if (enemyAIScript != null) enemyAIScript.AlertEnemy();

        if (currentHealth <= 0) Die();
    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;

        // PEMICU SUARA MATI
        if (audioSource != null && deathSFX != null)
        {
            audioSource.PlayOneShot(deathSFX);
        }

        if (agent != null) 
        {
            agent.isStopped = true;
            agent.enabled = false; 
        }
        if (enemyAIScript != null) enemyAIScript.enabled = false;

        CapsuleCollider mainCollider = GetComponent<CapsuleCollider>();
        if (mainCollider != null) mainCollider.enabled = false; 

        Rigidbody enemyRb = GetComponent<Rigidbody>();
        if (enemyRb != null)
        {
            enemyRb.isKinematic = false;
            enemyRb.useGravity = true;
        }

        if (animator != null) animator.Play("Death"); 

        if (codePaperPrefab != null && carriesCode)
        {
            Vector3 dropPosition = transform.position + Vector3.up * 1.2f;
            GameObject droppedItem = Instantiate(codePaperPrefab, dropPosition, Quaternion.identity);
            
            SecretCodePaper paperScript = droppedItem.GetComponent<SecretCodePaper>();
            if (paperScript != null)
            {
                paperScript.InitPaperData(myCodeType, mySecretCode);
            }

            Rigidbody paperRb = droppedItem.GetComponent<Rigidbody>();
            if(paperRb != null)
            {
                paperRb.isKinematic = false;
                paperRb.useGravity = true;
                paperRb.collisionDetectionMode = CollisionDetectionMode.Continuous;
            }
        }

        Destroy(gameObject, 5f);
    }
}