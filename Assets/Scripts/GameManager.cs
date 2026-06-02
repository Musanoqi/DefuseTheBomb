using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Time Settings")]
    [SerializeField] private float timeRemaining = 180f; // 3 Menit
    private bool isGameActive = false;

    [Header("UI References (Di Scene Battleground)")]
    public TextMeshProUGUI timerText;

    [Header("Bomb Code System")]
    private string correctCode;
    private List<string> poolOfCodes = new List<string> { "1234", "5678", "9012" }; // Contoh daftar kode
    private bool bombDefused = false;

    private void Awake()
    {
        // Setup Singleton
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    private void Start()
    {
        string currentSceneName = SceneManager.GetActiveScene().name.ToLower();
        if (currentSceneName == "battleground")
        {
            StartGame();
        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // KODE BARU: Menggunakan ToLower() agar tidak sensitif huruf besar/kecil (Anti-Typo)
        if (scene.name.ToLower() == "battleground")
        {
            StartGame();
        }
        else
        {
            isGameActive = false;
        }
    }

    private void StartGame()
    {
        timeRemaining = 180f;
        bombDefused = false;
        isGameActive = true;

        // Cari UI Text di scene jika belum dipasang manual
        if (timerText == null)
        {
            GameObject timerObj = GameObject.FindWithTag("TimerUI");
            if (timerObj != null) timerText = timerObj.GetComponent<TextMeshProUGUI>();
        }

        // Tentukan kode asli secara acak dari pool
        int randomIndex = Random.Range(0, poolOfCodes.Count);
        correctCode = poolOfCodes[randomIndex];
        
        Debug.Log("Game Started. Kode asli untuk defuse: " + correctCode);
    }

    private void Update()
    {
        if (!isGameActive || bombDefused) return;

        if (timeRemaining > 0)
        {
            timeRemaining -= Time.deltaTime;
            UpdateTimerUI();
        }
        else
        {
            timeRemaining = 0;
            UpdateTimerUI();
            GameOver(false); // Kalah karena waktu habis (Bom Meledak)
        }
    }

    private void UpdateTimerUI()
    {
        if (timerText == null) return;

        int minutes = Mathf.FloorToInt(timeRemaining / 60f);
        int seconds = Mathf.FloorToInt(timeRemaining % 60f);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    // Fungsi untuk musuh mengambil kode saat drop item
    public string GetCorrectCode() => correctCode;
    
    public List<string> GetFalseCodes()
    {
        List<string> falseCodes = new List<string>();
        foreach (var code in poolOfCodes)
        {
            if (code != correctCode) falseCodes.Add(code);
        }
        return falseCodes;
    }

    // Fungsi untuk mengecek kode yang dimasukkan player ke mesin bom
    public void SubmitCode(string inputCode)
    {
        if (!isGameActive) return;

        if (inputCode == correctCode)
        {
            bombDefused = true;
            Debug.Log("Bomb Defused! Player Menang.");
            StartCoroutine(ReturnToMainMenuAfterDelay(3f));
        }
        else
        {
            Debug.Log("Kode Salah! Waktu terus berjalan...");
            // Opsional: Beri penalti pengurangan waktu jika mau, misal: timeRemaining -= 10f;
        }
    }

    public void GameOver(bool playerDied)
    {
        isGameActive = false;
        if (playerDied)
        {
            Debug.Log("Player Mati! Game Over.");
        }
        else
        {
            Debug.Log("Waktu Habis! Bom Meledak! Game Over.");
        }

        StartCoroutine(ReturnToMainMenuAfterDelay(3f));
    }

    private IEnumerator ReturnToMainMenuAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        SceneManager.LoadScene("MainMenu");
    }

    // Fungsi untuk dipasang di Button Main Menu Scene
    public void StartBattleGame()
    {
        SceneManager.LoadScene("Battleground");
    }
    public void TriggerGameOver()
    {
        // Memanggil fungsi GameOver bawaanmu dengan parameter true (Player Mati)
        GameOver(true); 
    }
}