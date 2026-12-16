using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Pengaturan Gerak")]
    [SerializeField] private float kecepatan = 5f;

    [Header("Pengaturan Kamera Klik Kiri 360")]
    [SerializeField] private Transform targetKamera; // Masukkan CinemachineCamera ke sini
    [SerializeField] private float sensitivitasDrag = 200f;
    [SerializeField] private float batasAtasBawah = 80f;

    private Rigidbody rb;
    private Transform mainCameraTransform;
    private Vector3 arahGerak;
    private float rotasiX = 0f;

    void Start()
    {
        TryGetComponent(out rb);

        if (Camera.main != null)
        {
            mainCameraTransform = Camera.main.transform;
        }

        // Kursor tetap bebas dan kelihatan
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Update()
    {
        // --- 1. LOGIKA MENOLEH 360 SAAT KLIK KIRI DITAHAN ---
        // GetMouseButton(0) = Klik Kiri (ganti angka 0 jadi 1 kalau mau Klik Kanan)
        if (Input.GetMouseButton(0))
        {
            float mouseX = Input.GetAxis("Mouse X") * sensitivitasDrag * Time.deltaTime;
            float mouseY = Input.GetAxis("Mouse Y") * sensitivitasDrag * Time.deltaTime;

            // Putar badan kiri-kanan 360 derajat
            transform.Rotate(Vector3.up * mouseX);

            // Putar kamera atas-bawah
            rotasiX -= mouseY;
            rotasiX = Mathf.Clamp(rotasiX, -batasAtasBawah, batasAtasBawah);

            if (targetKamera != null)
            {
                targetKamera.localRotation = Quaternion.Euler(rotasiX, 0f, 0f);
            }
        }

        // --- 2. LOGIKA JALAN (WASD) ---
        float inputX = Input.GetAxisRaw("Horizontal");
        float inputZ = Input.GetAxisRaw("Vertical");

        if (mainCameraTransform != null)
        {
            Vector3 depanKamera = mainCameraTransform.forward;
            Vector3 kananKamera = mainCameraTransform.right;

            depanKamera.y = 0f;
            kananKamera.y = 0f;
            depanKamera.Normalize();
            kananKamera.Normalize();

            arahGerak = (depanKamera * inputZ + kananKamera * inputX).normalized;
        }
        else
        {
            arahGerak = (transform.forward * inputZ + transform.right * inputX).normalized;
        }
    }

    void FixedUpdate()
    {
        if (rb == null) return;

        Vector3 kecepatanBaru = arahGerak * kecepatan;
        rb.linearVelocity = new Vector3(kecepatanBaru.x, rb.linearVelocity.y, kecepatanBaru.z);
    }
}