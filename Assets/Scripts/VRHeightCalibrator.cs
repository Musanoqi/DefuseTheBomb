using UnityEngine;

public class VRHeightCalibrator : MonoBehaviour
{
    public Transform vrCamera;          // Tarik Main Camera ke sini
    public Transform xrOrigin;          // Tarik XR Origin ke sini
    public float legHeightOffset = 0.5f; // Jarak tinggi socket dari lantai (bisa diatur)

    void Update()
    {
        if (vrCamera == null || xrOrigin == null) return;

        // 1. Ikuti posisi X dan Z kamera (supaya kantong magazin ikut saat player jalan)
        Vector3 newPosition = vrCamera.position;

        // 2. Kunci posisi Y agar selalu statis di atas lantai virtual XR Origin, 
        // sehingga saat kepala menunduk, socket di paha TETAP di bawah.
        newPosition.y = xrOrigin.position.y + legHeightOffset;

        transform.position = newPosition;

        // 3. Ikuti rotasi arah hadap (Y) kamera, tapi jangan ikut miring saat kepala dongak/nunduk
        Vector3 cameraForward = vrCamera.forward;
        cameraForward.y = 0; // Kunci rotasi pitch
        if (cameraForward.sqrMagnitude > 0.01f)
        {
            transform.rotation = Quaternion.LookRotation(cameraForward);
        }
    }
}