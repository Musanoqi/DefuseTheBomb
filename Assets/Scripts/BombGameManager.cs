using UnityEngine;
using System.Collections.Generic;
using TMPro; // Wajib diimport untuk kontrol teks UI

public class BombGameManager : MonoBehaviour
{
    public static BombGameManager Instance { get; private set; }

    [Header("Code Settings")]
    public string correctPassword = "";
    public string fakePassword1 = "";
    public string fakePassword2 = "";

    [Header("Enemy Setup")]
    [SerializeField] private List<EnemyHealth> allEnemies = new List<EnemyHealth>();

    [Header("Timer Settings")]
    [SerializeField] private TextMeshProUGUI timerTextDisplay; // Taruh objek TimerText di sini
    [SerializeField] private float timeRemaining = 120f; // Waktu dalam detik (misal 2 menit)
    
    [Header("Bomb Game Over SFX")]
    [SerializeField] private AudioSource bombAudioSource;
    [SerializeField] private AudioClip explosionSFX; // Masukkan audio ledakan menggelegar

    [Header("Timer Ticking SFX")]
    [SerializeField] private AudioClip tickSFX; // Masukkan audio "Bip" pendek atau "Tek" jarum jam
    [SerializeField] private AudioClip fastTickSFX;
    
    private float nextTickTime = 0f; // Pengaman waktu detak selanjutnya
    private bool isGamePlaying = true;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        GenerateRandomCodes();
        DistributeCodesToEnemies();
        nextTickTime = Mathf.Ceil(timeRemaining) - 1f;
    }

    void Update()
    {
        if (isGamePlaying)
        {
            if (timeRemaining > 0)
            {
                timeRemaining -= Time.deltaTime;
                UpdateTimerUI();

                // ================================================================
                // LOGIKA SAKTI: Bunyi Ticking Setiap Detik Berganti secara Akurat
                // ================================================================
                if (timeRemaining <= nextTickTime)
                {
                    PlayTickSound();
                    nextTickTime = Mathf.Floor(timeRemaining) - 0.01f; // Lock untuk detik berikutnya
                }
            }
            else
            {
                timeRemaining = 0;
                UpdateTimerUI();
                TriggerBombExplosion(); 
            }
        }
    }

    // =========================================================================
    // FUNGSI SAKTI YANG TADI HILANG (FUNGSI UTAMA SFX TICKING PER DETIK)
    // =========================================================================
    void PlayTickSound()
    {
        if (bombAudioSource == null) return;

        // Jika waktu kritis di bawah 10 detik, gunakan audio bip darurat/cepat
        if (timeRemaining <= 10f && fastTickSFX != null)
        {
            bombAudioSource.PlayOneShot(fastTickSFX);
        }
        // Jika waktu masih panjang/aman, gunakan audio detak jam standar
        else if (tickSFX != null)
        {
            bombAudioSource.PlayOneShot(tickSFX);
        }
    }

    // Fungsi format angka detik menjadi tampilan Menit:Detik (02:00)
    void UpdateTimerUI()
    {
        if (timerTextDisplay == null) return;

        // Hitung menit dan detik
        float minutes = Mathf.FloorToInt(timeRemaining / 60);
        float seconds = Mathf.FloorToInt(timeRemaining % 60);

        // Update teks ke UI Canvas
        timerTextDisplay.text = string.Format("{0:00}:{1:00}", minutes, seconds);

        // Efek dramatis: Jika waktu di bawah 10 detik, teks berkedip merah/kuning cepat
        if (timeRemaining <= 10f)
        {
            timerTextDisplay.color = Mathf.PingPong(Time.time * 5, 1) > 0.5f ? Color.red : Color.yellow;
        }
    }

    // Fungsi mematikan timer saat player MENANG (Dipanggil dari VRKeypadManager)
    public void StopTimerOnSuccess()
    {
        if (!isGamePlaying) return;
        isGamePlaying = false;
        
        if (timerTextDisplay != null)
        {
            timerTextDisplay.color = Color.green;
            timerTextDisplay.text = "SAFE"; // Layar bom berubah jadi aman
        }
        Debug.Log("🔒 TIMER DIKUNCI: Bom resmi jinak!");
    }

    // Fungsi Hukuman jika waktu habis (KALAH)
    void TriggerBombExplosion()
    {
        if (!isGamePlaying) return;
        isGamePlaying = false;

        if (timerTextDisplay != null)
        {
            timerTextDisplay.color = Color.red;
            timerTextDisplay.text = "BOOM";
        }

        // Putar suara ledakan raksasa 3D
        if (bombAudioSource != null && explosionSFX != null)
        {
            bombAudioSource.PlayOneShot(explosionSFX);
        }

        Debug.LogError("💥 BOOM!!! Bom Meledak! Kota Wild West hancur berkeping-keping!");
    }

    void GenerateRandomCodes()
    {
        correctPassword = CreateRandom4DigitCode();
        
        // Anti-kembar kode rahasia
        do { fakePassword1 = CreateRandom4DigitCode(); } while (fakePassword1 == correctPassword);
        do { fakePassword2 = CreateRandom4DigitCode(); } while (fakePassword2 == correctPassword || fakePassword2 == fakePassword1);

        Debug.Log($"<color=green>[SYSTEM]</color> Kode BENAR Terbuat: {correctPassword}");
        Debug.Log($"<color=red>[SYSTEM]</color> Kode PALSU 1 Terbuat: {fakePassword1}");
        Debug.Log($"<color=red>[SYSTEM]</color> Kode PALSU 2 Terbuat: {fakePassword2}");
    }

    string CreateRandom4DigitCode()
    {
        string code = "";
        for (int i = 0; i < 4; i++)
        {
            code += Random.Range(1, 7).ToString(); // Rentang 1-6 murni sesuai tombol keypad lo
        }
        return code;
    }

    void DistributeCodesToEnemies()
    {
        if (allEnemies.Count < 3) return;
        
        List<int> chosenEnemyIndexes = new List<int>();
        while (chosenEnemyIndexes.Count < 3)
        {
            int randomIndex = Random.Range(0, allEnemies.Count);
            if (!chosenEnemyIndexes.Contains(randomIndex)) chosenEnemyIndexes.Add(randomIndex);
        }
        
        allEnemies[chosenEnemyIndexes[0]].SetupDropCode(SecretCodePaper.CodeType.Correct, correctPassword);
        allEnemies[chosenEnemyIndexes[1]].SetupDropCode(SecretCodePaper.CodeType.Fake, fakePassword1);
        allEnemies[chosenEnemyIndexes[2]].SetupDropCode(SecretCodePaper.CodeType.Fake, fakePassword2);
    }
}