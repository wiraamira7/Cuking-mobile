// [Nama Lengkap] - [NIM] - GJ24B
using UnityEngine;

public class RaycastCollector : MonoBehaviour
{
    public Camera kameraPemain;
    public float jarakAmbil = 4.0f;
    public bool tampilkanGarisDebug = true;

    void Start()
    {
        // fallback otomatis jika slot kosong
        if (kameraPemain == null)
            kameraPemain = Camera.main;
    }

    void Update()
    {
        // Garis Cyan di Scene View
        if (tampilkanGarisDebug)
        {
            Ray garis = kameraPemain.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
            Debug.DrawRay(garis.origin, garis.direction * jarakAmbil, Color.cyan);
        }

        if (Input.GetKeyDown(KeyCode.E))
            TembakRaycast();
    }

    void TembakRaycast()
    {
        // Titik tengah layar -> Ray
        Ray ray = kameraPemain.ScreenPointToRay(
            new Vector3(Screen.width / 2f, Screen.height / 2f, 0));

        // QueryTriggerInteraction.Ignore: sinar menembus Trigger (ZonaSteril)
        if (Physics.Raycast(ray, out RaycastHit hit, jarakAmbil,
                            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            Debug.Log($"[RAYCAST HIT] {hit.collider.name} | Jarak: {hit.distance:F2} m");

            if (hit.collider.CompareTag("Collectible"))
            {
                Collectible obj = hit.collider.GetComponent<Collectible>();
                if (obj != null) obj.Ambil();
            }
            else if (hit.collider.CompareTag("Interactable"))
            {
                LightSwitch saklar = hit.collider.GetComponent<LightSwitch>();
                if (saklar != null) saklar.ToggleLampu();
            }
        }
    }
}