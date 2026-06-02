using UnityEngine;

public class VRMagazine : MonoBehaviour
{
    [Header("Magazine Ammo Config")]
    public string weaponType; // Diisi "Pistol" atau "AK47" agar tidak tertukar socketnya
    public int maxAmmo = 10;
    public int currentAmmo;

    private void Start()
    {
        // Di awal game, magazine terisi penuh
        currentAmmo = maxAmmo;
    }

    // Fungsi untuk mengurangi peluru saat ditembakkan
    public bool ConsumeBullet()
    {
        if (currentAmmo > 0)
        {
            currentAmmo--;
            return true;
        }
        return false;
    }
}