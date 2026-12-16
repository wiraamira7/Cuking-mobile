using UnityEngine;

public class SistemGame : MonoBehaviour
{
    [Header("Referensi Karakter")]
    [SerializeField] private Transform playerTransform;

    private bool sudahKalah = false;

    // 1. Awake dipanggil paling awal saat game diinisialisasi
    void Awake()
    {
        Debug.Log("Sistem Game Disiapkan");
    }

    // 2. Start dipanggil sebelum frame pertama
    void Start()
    {
        // Jika playerTransform belum diisi di Inspector, cari otomatis objek bernama "Player"
        if (playerTransform == null)
        {
            GameObject playerObj = GameObject.Find("Player");
            if (playerObj != null)
            {
                playerTransform = playerObj.transform;
            }
        }

        // Looping untuk menghitung dan mendeteksi 13 rintangan yang ada di Hierarchy (dari 1 sampai 13)
        for (int i = 1; i <= 13; i++)
        {
            Debug.Log("Membuat rintangan " + i);
        }
    }

    // 3. Update dipanggil setiap frame untuk mengecek kondisi kalah
    void Update()
    {
        if (playerTransform == null) return;

        // Mengecek apakah posisi Y karakter kurang dari 0 (jatuh dari Plane/Arena)
        if (playerTransform.position.y < 0f)
        {
            if (!sudahKalah)
            {
                Debug.Log("Kamu kalah");
                sudahKalah = true; // Mencegah log "Kamu kalah" tercetak berulang kali setiap frame
            }
        }
        else
        {
            // Reset status jika karakter berada di atas arena kembali
            sudahKalah = false;
        }
    }
}