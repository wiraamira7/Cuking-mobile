// [Nama Lengkap] - [NIM] - GJ24B
using UnityEngine;

public class ZonaSteril : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (GameManager.Instance.SemuaTerkumpul)
        {
            GameManager.Instance.TampilkanPanelSelesai();
        }
        else
        {
            GameManager.Instance.TampilkanNotifikasi(
                "Zona Steril Aktif — Kumpulkan 3 Sampel Dahulu");
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        GameManager.Instance.SembunyikanNotifikasi();
    }
}