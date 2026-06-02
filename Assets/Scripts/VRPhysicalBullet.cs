using UnityEngine;

public class VRPhysicalBullet : MonoBehaviour
{
    private float damage;
    private GameObject bloodPrefab;
    
    [HideInInspector] 
    public bool isPlayerBullet = true; 

    private Vector3 lastPosition;
    private Rigidbody rb;

    public void SetupBullet(float weaponDamage, GameObject bloodEffect, bool shotByPlayer = true)
    {
        damage = weaponDamage;
        bloodPrefab = bloodEffect;
        isPlayerBullet = shotByPlayer;
        
        rb = GetComponent<Rigidbody>();
        // Paksa rigidbodynya memakai Continuous Dynamic via kode untuk keamanan
        if (rb != null) rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

        lastPosition = transform.position;
        Destroy(gameObject, 5f); 
    }

    private void Update()
    {
        // TARGET A: DETEKSI PRO-LEVEL (Mencegah peluru lolos/tembus dari jarak jauh)
        Vector3 direction = transform.position - lastPosition;
        float distance = direction.magnitude;

        if (distance > 0f)
        {
            RaycastHit hit;
            // Buat laser bayangan sepanjang jarak perpindahan peluru di frame ini
            if (Physics.Raycast(lastPosition, direction.normalized, out hit, distance))
            {
                // Jika laser bayangan ini menyentuh sesuatu sebelum objek fisiknya sampai, eksekusi tabrakan!
                EvaluateImpact(hit.collider, hit.point, hit.normal);
                return;
            }
        }

        lastPosition = transform.position;
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Deteksi fisik standar jika raycast sweeping terlewat
        EvaluateImpact(collision.collider, collision.contacts[0].point, collision.contacts[0].normal);
    }

    private void EvaluateImpact(Collider hitCollider, Vector3 hitPoint, Vector3 hitNormal)
    {
        if (isPlayerBullet)
        {
            // Abaikan jika menabrak diri sendiri, tangan, atau bodi pistol
            if (hitCollider.gameObject.layer == LayerMask.NameToLayer("Pistol") || 
                hitCollider.gameObject.layer == LayerMask.NameToLayer("Ak47") ||
                hitCollider.gameObject.CompareTag("Player") ||
                hitCollider.gameObject.name.ToLower().Contains("gun") || 
                hitCollider.gameObject.name.ToLower().Contains("weapon") ||
                hitCollider.gameObject.name.ToLower().Contains("bullet")) 
            {
                return; 
            }

            Debug.Log($"[PELURU] Sukses Menghantam: {hitCollider.gameObject.name} dari jarak jauh!");

            // Cek Hitbox anak
            EnemyHitbox hitbox = hitCollider.GetComponent<EnemyHitbox>();
            if (hitbox != null)
            {
                hitbox.ProcessHit(damage);
                SpawnBlood(hitPoint, hitNormal);
            }
            else
            {
                // Cek Health Induk luar
                EnemyHealth enemyHealth = hitCollider.GetComponent<EnemyHealth>();
                if (enemyHealth == null) enemyHealth = hitCollider.GetComponentInParent<EnemyHealth>();

                if (enemyHealth != null)
                {
                    enemyHealth.TakeDamage(Mathf.RoundToInt(damage));
                    SpawnBlood(hitPoint, hitNormal);
                }
            }
        }
        else
        {
            // Peluru musuh mengenai player
            PlayerHealth playerHP = hitCollider.GetComponent<PlayerHealth>();
            if (playerHP == null) playerHP = hitCollider.GetComponentInParent<PlayerHealth>();

            if (playerHP != null)
            {
                playerHP.TakeDamage((int)damage); 
            }
        }

        // Hancurkan objek peluru setelah menabrak secara valid
        Destroy(gameObject);
    }

    private void SpawnBlood(Vector3 point, Vector3 normal)
    {
        if (bloodPrefab != null)
        {
            GameObject blood = Instantiate(bloodPrefab, point, Quaternion.LookRotation(normal));
            Destroy(blood, 2f);
        }
    }
}