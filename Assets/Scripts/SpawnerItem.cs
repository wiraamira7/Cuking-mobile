using UnityEngine;

public class SpawnerItem : MonoBehaviour
{
    public GameObject prefabItem;
    
    [Header("Daftar Balok Rintangan")]
    public Transform[] daftarBalok;
    
    public float intervalSpawn = 3.0f;
    public float offsetTinggi = 0.5f; // Jarak tambahan di atas permukaan balok
    
    private float waktuSpawnSelanjutnya = 0f;

    void Update()
    {
        if (Time.time >= waktuSpawnSelanjutnya)
        {
            SpawnDiBalokAcak();
            waktuSpawnSelanjutnya = Time.time + intervalSpawn;
        }
    }

    void SpawnDiBalokAcak()
    {
        if (daftarBalok != null && daftarBalok.Length > 0)
        {
            // Pilih satu balok secara rawak
            int indexAcak = Random.Range(0, daftarBalok.Length);
            Transform balokTerpilih = daftarBalok[indexAcak];

            // 1. Dapatkan posisi titik tengah balok
            Vector3 posisiSpawn = balokTerpilih.position;

            // 2. Kira separuh ketinggian balok secara automatik
            float separuhTinggiBalok = 0.5f; // Nilai lalai jika tiada collider/renderer

            Renderer rendererBalok = balokTerpilih.GetComponent<Renderer>();
            Collider colliderBalok = balokTerpilih.GetComponent<Collider>();

            if (rendererBalok != null)
            {
                // Ambil separuh saiz Y dari bounds Renderer
                separuhTinggiBalok = rendererBalok.bounds.extents.y;
            }
            else if (colliderBalok != null)
            {
                // Ambil separuh saiz Y dari bounds Collider
                separuhTinggiBalok = colliderBalok.bounds.extents.y;
            }

            // 3. Posisi Y = Titik Tengah Y + Separuh Tinggi Balok + Offset Tambahan
            posisiSpawn.y += separuhTinggiBalok + offsetTinggi;

            // Munculkan item tepat di permukaan atas balok terpilih
            Instantiate(prefabItem, posisiSpawn, Quaternion.identity);
        }
    }
}