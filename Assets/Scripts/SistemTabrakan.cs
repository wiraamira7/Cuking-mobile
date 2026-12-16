using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro; // Gunakan UnityEngine.UI jika menggunakan Text UI biasa

public class SistemTabrakan : MonoBehaviour
{
    public int score = 0;
    public TextMeshProUGUI scoreUI;
    public TextMeshProUGUI timerUI;

    void Start()
    {
        // 1. Menggunakan GameObject.Find dan GetComponent untuk mencari UI secara otomatis
        GameObject objScore = GameObject.Find("TextScore");
        if (objScore != null)
        {
            scoreUI = objScore.GetComponent(typeof(TextMeshProUGUI)) as TextMeshProUGUI;
        }

        GameObject objTimer = GameObject.Find("TextTimer");
        if (objTimer != null)
        {
            timerUI = objTimer.GetComponent(typeof(TextMeshProUGUI)) as TextMeshProUGUI;
        }
    }

    void Update()
    {
        // 2. Mengatur Sistem Waktu (Timer) menggunakan Time.time
        int waktuBerjalan = (int)Time.time;
        if (timerUI != null)
        {
            timerUI.text = "Waktu: " + waktuBerjalan.ToString() + "s";
        }
    }

    // 3. Scripting Sistem Tabrakan (Collision/Trigger)
    void OnTriggerEnter(Collider other)
    {
        // Deteksi Item: Tambah skor dan perbarui UI
        if (other.gameObject.CompareTag("Item"))
        {
            score += 1;
            if (scoreUI != null)
            {
                scoreUI.text = "Score: " + score.ToString();
            }
            
            Debug.Log("Item Terambil! Skor Saat Ini: " + score);
            Destroy(other.gameObject); // Hilangkan item setelah ditabrak
        }

        // Deteksi Musuh: Cetak pesan ke Console
        if (other.gameObject.CompareTag("Enemy"))
        {
            Debug.Log("Kamu masuk Collision Musuh!");
        }
    }

    void OnTriggerStay(Collider other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {
            Debug.Log("Kamu Tetap Collision musuh");
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {
            Debug.Log("Kamu keluar Collision Musuh");
        }
    }
}