using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    public enum AIState { Idle, Chasing }

    [Header("AI State")]
    public AIState currentState = AIState.Idle;

    [Header("Weapon Physics Settings")]
    [SerializeField] private GameObject enemyBulletPrefab; // Isi dengan Prefab Peluru yang sama
    [SerializeField] private Transform enemyMuzzleTransform; // Objek Empty di ujung laras senapan musuh
    [SerializeField] private float enemyBulletSpeed = 35f;
    [SerializeField] private float enemyWeaponDamage = 15f;

    [Header("Detection Settings")]
    [SerializeField] private float lookRadius = 15f;      
    [SerializeField] private float attackRadius = 5f;     
    [SerializeField] private LayerMask obstacleMask;       

    [Header("Attack Configurations")]
    [SerializeField] private float fireRate = 1.5f;        
    [SerializeField] private int damageToPlayer = 25;      
    private float nextTimeToFire = 0f;

    [Header("VR Alignment Fixer")]
    [Tooltip("Putar angka ini jika arah tembak/bodi musuh melenceng ke samping saat membidik Anda (Contoh: 90, -90, 45, dst)")]
    [SerializeField] private float rotationOffset = 0f; 

    [Header("Animation Parameters")]
    [SerializeField] private string walkBoolParam = "Forward"; 

    [Header("Enemy Audio Shoot")]
    [SerializeField] private AudioSource shootAudioSource;
    [SerializeField] private AudioClip shootSFX;

    // Komponen Internal
    private NavMeshAgent agent;
    private Transform playerTransform;
    private Animator animator;
    private PlayerHealth playerHealthScript;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerHealthScript = playerObj.GetComponent<PlayerHealth>();
            Camera vrCamera = playerObj.GetComponentInChildren<Camera>();
            playerTransform = (vrCamera != null) ? vrCamera.transform : playerObj.transform;
        }

        if (agent != null)
        {
            agent.stoppingDistance = 1.5f; 
            agent.acceleration = 12f; // Naikkan akselerasi sedikit agar respon transisi diam ke larinya responsif                 
            agent.angularSpeed = 0f;  // Set ke 0 karena rotasi bodi akan dihandle penuh secara mulus via script di bawah
            agent.updateRotation = false;
            agent.isStopped = false; 
        }
    }

    private void Update()
    {
        if (playerTransform == null) return;

        // Ambil posisi horizontal dasar player
        Vector3 targetFloorPosition = playerTransform.position;
        targetFloorPosition.y = transform.position.y; 
        float distanceToPlayer = Vector3.Distance(transform.position, targetFloorPosition);

        // Kontrol Animasi Lari riil berdasarkan pergerakan fisik
        if (agent != null && animator != null)
        {
            bool isMoving = agent.velocity.magnitude > 0.2f && !agent.isStopped;
            animator.SetBool(walkBoolParam, isMoving);
        }

        switch (currentState)
        {
            case AIState.Idle:
                MonitorVision(distanceToPlayer);
                break;

            case AIState.Chasing:
                ExecuteChaseAndAttack(distanceToPlayer);
                break;
        }
    }

    private void MonitorVision(float distance)
    {
        if (distance <= lookRadius)
        {
            Vector3 directionToPlayer = (playerTransform.position - transform.position).normalized;
            if (!Physics.Raycast(transform.position + Vector3.up * 1.3f, directionToPlayer, distance, obstacleMask))
            {
                currentState = AIState.Chasing;
            }
        }
    }

private void ExecuteChaseAndAttack(float distance)
    {
        if (!agent.isOnNavMesh) return;

        agent.isStopped = false; 
        agent.speed = 3.0f; 

        // PENGAMAN VR: Cari titik aman NavMesh terdekat dari posisi player
        NavMeshHit navHit;
        Vector3 finalTargetPosition = playerTransform.position;
        if (NavMesh.SamplePosition(playerTransform.position, out navHit, 2.0f, NavMesh.AllAreas))
        {
            finalTargetPosition = navHit.position;
        }

        agent.SetDestination(finalTargetPosition);

        // HITUNG ROTASI BERDASARKAN KECEPATAN GERAK FISIK
        Vector3 direction = (playerTransform.position - transform.position).normalized;
        direction.y = 0; 
        
        if (direction != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            
            // KUNCI UTAMA SAKTI:
            // Cek apakah polisi benar-benar sedang berjalan/berpindah tempat secara fisik
            bool sedangJalanFisik = agent.velocity.magnitude > 0.2f;

            float currentOffset;
            if (sedangJalanFisik)
            {
                // JIKA SEDANG JALAN/LARI: Paksa offset KOSONG (0) agar badan lurus tegap ke depan!
                currentOffset = 0f;
            }
            else
            {
                // JIKA SUDAH BERHENTI/DIAM: Baru masukkan offset agar senapan membidik lurus ke player
                currentOffset = rotationOffset;
            }
            
            lookRotation *= Quaternion.Euler(0, currentOffset, 0); 
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 12f);
        }

        // Tembak jika masuk radius
        if (distance <= attackRadius && Time.time >= nextTimeToFire)
        {
            nextTimeToFire = Time.time + fireRate;
            ExecuteEnemyAttack();
        }
    }

    private void ExecuteEnemyAttack()
    {
        if (animator != null) 
        {
            animator.Play("Shooting_Riffle", 0, 0f);
        }

        if (shootAudioSource != null && shootSFX != null)
        {
            shootAudioSource.PlayOneShot(shootSFX);
        }

        if (enemyBulletPrefab != null && enemyMuzzleTransform != null && playerTransform != null)
        {
            // =========================================================================
            // MEKANIK AUTO-LOCK: Paksa arah moncong (Muzzle) menatap ke dada/kamera Player
            // Kita ambil posisi kamera player, lalu cari arah vektornya dari moncong senapan
            // =========================================================================
            Vector3 targetDirection = (playerTransform.position - enemyMuzzleTransform.position).normalized;
            Quaternion bulletRotation = Quaternion.LookRotation(targetDirection);

            // Munculkan peluru fisik di titik ujung laras dengan arah rotasi yang sudah mengunci ke Player
            GameObject bullet = Instantiate(enemyBulletPrefab, enemyMuzzleTransform.position, bulletRotation);
            
            Rigidbody rb = bullet.GetComponent<Rigidbody>();
            if (rb != null)
            {
                // Peluru meluncur lurus ke arah dada player dengan kecepatan tinggi
                rb.linearVelocity = targetDirection * enemyBulletSpeed;
            }

            // Daftarkan identitas peluru sebagai milik MUSUH (false) agar melukai player
            VRPhysicalBullet bulletScript = bullet.GetComponent<VRPhysicalBullet>();
            if (bulletScript == null)
            {
                bulletScript = bullet.AddComponent<VRPhysicalBullet>();
            }
            
            // Parameter: damage, efek darah (null), false = peluru musuh (unlimited tanpa kurangi amunisi)
            bulletScript.SetupBullet(enemyWeaponDamage, null, false); 

            Debug.Log("💥 Polisi menembakkan peluru fisik murni mengunci posisi VR Anda!");
        }
    }

    public void AlertEnemy()
    {
        if (currentState == AIState.Idle)
        {
            currentState = AIState.Chasing;
        }
    }
}