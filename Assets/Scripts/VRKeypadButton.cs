using UnityEngine;

public class VRKeypadButton : MonoBehaviour
{
    public enum ButtonType { Number, Clear, Submit }
    
    [Header("Button Configuration")]
    public ButtonType typeOfButton;
    public string numberValue; // Isi di Inspector, misal: "1", "2", dst. (kosongkan jika Clear/Submit)
    
    private VRKeypadManager manager;
    private bool isPressed = false; // Mencegah double-input dalam sekali tekan

    void Start()
    {
        // Otomatis mencari manager di parent atau di scene
        manager = GetComponentInParent<VRKeypadManager>();
    }

    private void OnTriggerEnter(Collider other)
    {
        // Cek apakah yang menyentuh tombol adalah tangan Player VR
        // Lo bisa ganti tag-nya sesuai dengan setup XR Interaction Toolkit lo (misal: "Player", "Hand")
        if ((other.CompareTag("Hand") || other.gameObject.name.Contains("Hand")) && !isPressed)
        {
            isPressed = true;
            AnimateButtonPress(); // Opsional: efek visual tombol mendepos ke dalam

            // Kirim perintah ke manager sesuai tipe tombol
            switch (typeOfButton)
            {
                case ButtonType.Number:
                    manager.PressKey(numberValue);
                    break;
                case ButtonType.Clear:
                    manager.ClearInput();
                    break;
                case ButtonType.Submit:
                    manager.SubmitInput();
                    break;
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Hand") || other.gameObject.name.Contains("Hand"))
        {
            isPressed = false;
            ResetButtonPosition();
        }
    }

    // Efek kosmetik sederhana biar tombol kelihatan ambles pas ditekan
    void AnimateButtonPress()
    {
        transform.Translate(0, 0, -0.01f); // Sesuaikan arah axis tombol lo
    }

    void ResetButtonPosition()
    {
        transform.Translate(0, 0, 0.01f);
    }
}