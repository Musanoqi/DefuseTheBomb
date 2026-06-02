using UnityEngine;
using TMPro;

public class SecretCodePaper : MonoBehaviour
{
    public enum CodeType { Correct, Fake }

    [Header("UI Reference")]
    [SerializeField] private TextMeshProUGUI codeText;

    // Fungsi pasokan data dari musuh saat di-spawn
    public void InitPaperData(CodeType type, string codeValue)
    {
        if (codeText != null)
        {
            // Opsi A: Biar menantang, judul di kertas disamakan semua "BOMB CODE:" 
            // Jadi player harus tes manual satu-satu di keypad bom!
            codeText.text = "BOMB CODE:\n" + codeValue;

            // Opsi B: Jika mau dikasih tau kertas ini palsu/asli secara visual, buka baris di bawah:
            // codeText.text = (type == CodeType.Correct ? "REAL CODE:\n" : "FAKE CODE:\n") + codeValue;
        }
    }
}