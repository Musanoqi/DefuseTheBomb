using UnityEngine;
using TMPro;

public class VRKeypadManager : MonoBehaviour
{
    [Header("UI & Code Settings")]
    public TextMeshProUGUI displayTextBox;
    public string correctPassword = "1234"; // Ganti sesuai kode rahasia lo
    public int maxPasswordLength = 4;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip beepSound;
    public AudioClip successSound;
    public AudioClip failSound;

    private string currentInput = "";

    void Start()
    {
        // Ambil password benar secara dinamis dari BombGameManager pusat
        if (BombGameManager.Instance != null)
        {
            correctPassword = BombGameManager.Instance.correctPassword;
        }
        
        UpdateDisplay();
    }

    // Fungsi yang akan dipanggil oleh tombol angka
    public void PressKey(string key)
    {
        if (currentInput.Length < maxPasswordLength)
        {
            currentInput += key;
            PlaySound(beepSound);
            UpdateDisplay();
        }
    }

    // Fungsi untuk menghapus ketikan (Tombol C)
    public void ClearInput()
    {
        currentInput = "";
        PlaySound(beepSound);
        UpdateDisplay();
    }

    // Fungsi untuk mengecek password (Tombol Enter/Submit)
    public void SubmitInput()
    {
        if (currentInput == correctPassword)
        {
            displayTextBox.text = "SUCCESS";
            displayTextBox.color = Color.green;
            PlaySound(successSound);
            Debug.Log("Bom Berhasil Dijinakkan! Cumlaude bro!");

            // ================================================================
            // KODE BARU: Hubungi GameManager pusat untuk menghentikan waktu!
            // ================================================================
            if (BombGameManager.Instance != null)
            {
                BombGameManager.Instance.StopTimerOnSuccess();
            }
            // ================================================================
        }
        else
        {
            displayTextBox.text = "WRONG";
            displayTextBox.color = Color.red;
            PlaySound(failSound);
            Debug.Log("Kode Salah! Hati-hati meledak!");
            Invoke("ResetAfterWrong", 1.5f);
        }
    }

    void UpdateDisplay()
    {
        displayTextBox.color = Color.black;
        displayTextBox.text = currentInput;
    }

    void ResetAfterWrong()
    {
        ClearInput();
    }

    void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }
}