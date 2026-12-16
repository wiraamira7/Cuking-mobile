// [Nama Lengkap] - [NIM] - GJ24B
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI HUD")]
    public TextMeshProUGUI teksProgres;
    public TextMeshProUGUI teksNotifikasi;

    [Header("Panel Selesai")]
    public GameObject panelSelesai;
    public TextMeshProUGUI teksTotalPoin;

    public int targetSampel = 3;

    private int jumlahSampel = 0;
    private int totalPoin = 0;

    public bool SemuaTerkumpul => jumlahSampel >= targetSampel;

    void Awake() { Instance = this; }

    void Start()
    {
        if (panelSelesai != null) panelSelesai.SetActive(false);
        SembunyikanNotifikasi();
        UpdateProgres();
    }

    public void TambahSampel(int poin)
    {
        jumlahSampel++;
        totalPoin += poin;
        UpdateProgres();
    }

    void UpdateProgres()
    {
        teksProgres.text = $"Sampel: {jumlahSampel} / {targetSampel} | Poin: {totalPoin}";
    }

    public void TampilkanNotifikasi(string pesan)
    {
        teksNotifikasi.text = pesan;
    }

    public void SembunyikanNotifikasi()
    {
        teksNotifikasi.text = "";
    }

    public void TampilkanPanelSelesai()
    {
        teksTotalPoin.text = $"Total Poin: {totalPoin}";
        panelSelesai.SetActive(true);

        Time.timeScale = 0f;                      // game diam (fisika & gerak berhenti)
        Cursor.lockState = CursorLockMode.None;   // kursor muncul agar tombol bisa diklik
        Cursor.visible = true;
    }

    public void Restart()
    {
        Time.timeScale = 1f;                      // WAJIB dikembalikan sebelum load ulang
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}