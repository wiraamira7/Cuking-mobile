using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponController : MonoBehaviour
{
    public Transform firePoint; // Titik di mana peluru ditembakkan
    public GameObject bulletPrefab; // Prefab peluru
    public float bulletForce = 20f; // Kecepatan peluru

    // Update is called once per frame
    void Update()
    {
        if (Input.GetButtonDown("Fire1")) // "Fire1" bisa disesuaikan dengan tombol yang diinginkan
        {
            Shoot();
        }
    }

    void Shoot()
    {
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        Rigidbody rb = bullet.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.AddForce(firePoint.forward * bulletForce, ForceMode.Impulse);
        }

        Destroy(bullet, 2.0f); // Hapus peluru setelah 2 detik, sesuaikan dengan kebutuhan Anda
        // Tambahan logika lain seperti efek suara atau visual dapat ditambahkan di sini
    }
}
