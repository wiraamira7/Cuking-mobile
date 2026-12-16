// [Nama Lengkap] - [NIM] - GJ24B
using UnityEngine;

public class Collectible : MonoBehaviour
{
    public string namaBarang = "Sampel Bio-1";
    public int poin = 15;
    public AudioClip sfxAmbil;

    public void Ambil()
    {
        Debug.Log($"[COLLECTIBLE] Mengambil: {namaBarang} | Poin: {poin}");

        if (GameManager.Instance != null)
            GameManager.Instance.TambahSampel(poin);

        if (sfxAmbil != null)
            AudioSource.PlayClipAtPoint(sfxAmbil, transform.position);

        Destroy(gameObject);
    }
}