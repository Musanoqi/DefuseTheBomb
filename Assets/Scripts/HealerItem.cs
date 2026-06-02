using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class HealerItem : MonoBehaviour
{
    [Header("Healer Settings")]
    [SerializeField] private int healValue = 50;

    private UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable grabInteractable;

    private void Awake()
    {
        grabInteractable = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
    }

    private void OnEnable()
    {
        grabInteractable.activated.AddListener(OnItemTriggered);
    }

    private void OnDisable()
    {
        grabInteractable.activated.RemoveListener(OnItemTriggered);
    }

    private void OnItemTriggered(ActivateEventArgs args)
    {
        // Mencari komponen PlayerHealth di scene
        PlayerHealth playerHealth = Object.FindFirstObjectByType<PlayerHealth>();
        if (playerHealth != null)
        {
            // Memanggil fungsi Heal yang ada di PlayerHealth
            playerHealth.Heal(healValue);
            
            // Hancurkan item setelah digunakan
            Destroy(gameObject);
        }
    }
}