using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.InputSystem; 
using TMPro;

public class VRWeapon : MonoBehaviour
{
    public enum FireMode { SemiAutomatic, FullAutomatic }

    [Header("Weapon Configurations")]
    public string weaponName = "Pistol";
    public FireMode fireMode = FireMode.SemiAutomatic;
    public float fireRate = 0.1f; 
    public float weaponDamage = 25f;

    [Header("Physics Bullet Spawn")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform muzzleTransform; 
    [SerializeField] private ParticleSystem muzzleFlash;  
    [SerializeField] private float bulletSpeed = 40f;

    [Header("Audio Settings")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip shootSound;
    [SerializeField] private AudioClip reloadSound;
    [SerializeField] private AudioClip emptySound;
    [SerializeField] private AudioClip ejectSound;

    [Header("UI Display")]
    [SerializeField] private TextMeshProUGUI ammoText; 

    [Header("Socket Magazine Connection")]
    [SerializeField] private UnityEngine.XR.Interaction.Toolkit.Interactors.XRSocketInteractor magazineSocket;

    [Header("VR Input Eject Settings (Dinamis)")]
    // Kita sediakan dua slot input untuk Kanan dan Kiri
    [SerializeField] private InputActionReference leftHandEjectAction; 
    [SerializeField] private InputActionReference rightHandEjectAction; 

    private UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable grabInteractable;
    private VRMagazine insertedMagazine;
    private bool isTriggerHeld = false;
    private float nextTimeToFire = 0f;

    private void Awake()
    {
        grabInteractable = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
        if (audioSource == null) audioSource = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        grabInteractable.activated.AddListener(OnTriggerPressed);
        grabInteractable.deactivated.AddListener(OnTriggerReleased);

        // Berlangganan ke event saat senjata diambil (Select Entered) dan dilepas (Select Exited) oleh tangan player
        grabInteractable.selectEntered.AddListener(OnWeaponGrabbed);
        grabInteractable.selectExited.AddListener(OnWeaponDropped);

        if (magazineSocket != null)
        {
            magazineSocket.selectEntered.AddListener(OnMagazineInserted);
            magazineSocket.selectExited.AddListener(OnMagazineRemoved);
        }
    }

    private void OnDisable()
    {
        if (grabInteractable != null)
        {
            grabInteractable.activated.RemoveListener(OnTriggerPressed);
            grabInteractable.deactivated.RemoveListener(OnTriggerReleased);
            grabInteractable.selectEntered.RemoveListener(OnWeaponGrabbed);
            grabInteractable.selectExited.RemoveListener(OnWeaponDropped);
        }
        
        if (magazineSocket != null)
        {
            magazineSocket.selectEntered.RemoveListener(OnMagazineInserted);
            magazineSocket.selectExited.RemoveListener(OnMagazineRemoved);
        }

        // Pastikan mematikan semua listener input saat objek dinonaktifkan agar tidak bocor memorinya
        UnbindInputs();
    }

    private void Update()
    {
        UpdateAmmoDisplay();

        if (fireMode == FireMode.FullAutomatic && isTriggerHeld)
        {
            if (Time.time >= nextTimeToFire)
            {
                nextTimeToFire = Time.time + fireRate;
                ExecuteShoot();
            }
        }
    }

    // Fungsi otomatis mendeteksi tangan saat player menggenggam senjata
    private void OnWeaponGrabbed(SelectEnterEventArgs args)
    {
        // Deteksi apakah interactor yang mengambil adalah tangan kiri atau kanan berdasarkan nama objek atau komponennya
        GameObject grabber = args.interactorObject.transform.gameObject;

        // Reset input lama terlebih dahulu demi keamanan
        UnbindInputs();

        // Cek interactor tangan kiri atau kanan melalui pencarian kata kunci nama object (XRI default memakai nama "Left" / "Right")
        if (grabber.name.ToLower().Contains("left"))
        {
            if (leftHandEjectAction != null)
            {
                leftHandEjectAction.action.Enable();
                leftHandEjectAction.action.performed += OnEjectButtonPressed;
                Debug.Log($"Senjata {weaponName} digenggam TANGAN KIRI. Tombol X aktif.");
            }
        }
        else // Jika tidak mengandung kata left, asumsikan tangan kanan
        {
            if (rightHandEjectAction != null)
            {
                rightHandEjectAction.action.Enable();
                rightHandEjectAction.action.performed += OnEjectButtonPressed;
                Debug.Log($"Senjata {weaponName} digenggam TANGAN KANAN. Tombol A aktif.");
            }
        }
    }

    private void OnWeaponDropped(SelectExitEventArgs args)
    {
        Debug.Log("Senjata dilepas dari tangan player. Mematikan pelacakan tombol eject.");
        UnbindInputs();
    }

    private void UnbindInputs()
    {
        if (leftHandEjectAction != null)
        {
            leftHandEjectAction.action.performed -= OnEjectButtonPressed;
            leftHandEjectAction.action.Disable();
        }
        if (rightHandEjectAction != null)
        {
            rightHandEjectAction.action.performed -= OnEjectButtonPressed;
            rightHandEjectAction.action.Disable();
        }
    }

    private void OnEjectButtonPressed(InputAction.CallbackContext context)
    {
        EjectMagazine();
    }

public void EjectMagazine()
    {
        // Pengaman 1: Pastikan socket dan magazine memang ada di dalam senjata
        if (magazineSocket == null || insertedMagazine == null) 
        {
            Debug.Log("Gagal Eject: Tidak ada magazine di dalam socket senjata.");
            return;
        }

        Debug.Log("Tombol Eject sukses dipicu. Mencoba melepas magazine...");
        PlaySound(ejectSound);

        // Ambil referensi magazine yang sedang nempel di socket
        var interactableMagazine = magazineSocket.firstInteractableSelected;

        if (interactableMagazine != null)
        {
            // AMANKAN Rigidbody ke variabel lokal sebelum dilepas agar tidak terkena NullReference
            Rigidbody magRb = insertedMagazine.GetComponent<Rigidbody>();

            // Pengaman 2: Pastikan Interaction Manager tersedia di scene
            if (magazineSocket.interactionManager != null)
            {
                // Putuskan hubungan socket dan magazine secara fisik
                // KODE BARU YANG BENAR (Menambahkan alamat namespace lengkap di depannya)
magazineSocket.interactionManager.SelectExit((UnityEngine.XR.Interaction.Toolkit.Interactors.IXRSelectInteractor)magazineSocket, interactableMagazine);
            }
            else
            {
                Debug.LogError("Interaction Manager tidak ditemukan pada Magazine Socket!");
                return;
            }
            
            // Sekarang kita gunakan variabel 'magRb' yang sudah aman, bukan 'insertedMagazine' lagi
            if (magRb != null)
            {
                magRb.isKinematic = false;
                magRb.useGravity = true; // Pastikan gravitasi aktif saat jatuh
                
                // Beri dorongan ke arah bawah lokal senjata agar meluncur keluar dengan mulus
                magRb.AddForce(-transform.up * 2f, ForceMode.VelocityChange); 
            }
        }
    }

    private void OnTriggerPressed(ActivateEventArgs args)
    {
        if (fireMode == FireMode.SemiAutomatic)
        {
            ExecuteShoot();
        }
        else if (fireMode == FireMode.FullAutomatic)
        {
            isTriggerHeld = true;
        }
    }

    private void OnTriggerReleased(DeactivateEventArgs args)
    {
        if (fireMode == FireMode.FullAutomatic)
        {
            isTriggerHeld = false;
        }
    }

    private void ExecuteShoot()
    {
        Collider[] closeEnemies = Physics.OverlapSphere(transform.position, 30f);
        foreach (Collider col in closeEnemies)
        {
            EnemyAI enemyAI = col.GetComponent<EnemyAI>();

        if (enemyAI != null)
        {
            enemyAI.AlertEnemy();
        }
}

        if (insertedMagazine == null)
        {
            PlaySound(emptySound);
            return;
        }

        if (insertedMagazine.ConsumeBullet())
        {
            if (muzzleFlash != null) muzzleFlash.Play();
            PlaySound(shootSound);

            if (bulletPrefab != null && muzzleTransform != null)
            {
                // KODE SAKTI: Gunakan Quaternion.LookRotation untuk memaksa peluru menghadap 
                // ke arah panah forward murni dari muzzleTransform
                Quaternion bulletArah = Quaternion.LookRotation(muzzleTransform.forward);
                
                GameObject bullet = Instantiate(bulletPrefab, muzzleTransform.position, bulletArah);
                
                Rigidbody rb = bullet.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    rb.linearVelocity = muzzleTransform.forward * bulletSpeed; 
                }

                VRPhysicalBullet bulletScript = bullet.GetComponent<VRPhysicalBullet>();
                if (bulletScript == null) bulletScript = bullet.AddComponent<VRPhysicalBullet>();
                
                bulletScript.SetupBullet(weaponDamage, null, true); 
            }
        
        }
        else
        {
            PlaySound(emptySound);
        }
    }

    private void OnMagazineInserted(SelectEnterEventArgs args)
    {
        VRMagazine mag = args.interactableObject.transform.GetComponent<VRMagazine>();
        if (mag != null && mag.weaponType == this.weaponName)
        {
            insertedMagazine = mag;
            PlaySound(reloadSound);
        }
    }

    private void OnMagazineRemoved(SelectExitEventArgs args)
    {
        insertedMagazine = null;
    }

    private void UpdateAmmoDisplay()
    {
        if (ammoText == null) return;

        if (insertedMagazine != null)
        {
            ammoText.text = insertedMagazine.currentAmmo.ToString();
        }
        else
        {
            ammoText.text = "0"; 
        }
    }

    private void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }
}