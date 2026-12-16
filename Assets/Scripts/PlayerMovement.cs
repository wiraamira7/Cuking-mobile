using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float kecepatan = 5f;
    [SerializeField] private float kekuatanLompat = 5f;
    [SerializeField] private float kecepatanRotasi = 10f;

    private Rigidbody rb;
    private Transform mainCameraTransform;
    private float inputHorizontal;
    private float inputVertical;
    private bool inginLompat = false;
    private bool sedangDiTanah = true;

    void Start()
    {
        TryGetComponent(out rb);

        if (Camera.main != null)
        {
            mainCameraTransform = Camera.main.transform;
        }

        // --- SOLUSI: Putar model 180 derajat secara internal saat game mulai ---
        transform.Rotate(0f, 180f, 0f);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        inputHorizontal = Input.GetAxis("Horizontal");
        inputVertical = Input.GetAxis("Vertical");

        if (Input.GetKeyDown(KeyCode.Space) && sedangDiTanah)
        {
            inginLompat = true;
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    void FixedUpdate()
    {
        if (rb == null) return;

        Vector3 kameraForward = mainCameraTransform != null ? mainCameraTransform.forward : Vector3.forward;
        Vector3 kameraRight = mainCameraTransform != null ? mainCameraTransform.right : Vector3.right;

        kameraForward.y = 0f;
        kameraRight.y = 0f;
        kameraForward.Normalize();
        kameraRight.Normalize();

        Vector3 arahGerak = (kameraForward * inputVertical + kameraRight * inputHorizontal).normalized;

        // Jalankan pergerakan fisik sesuai tombol W, A, S, D
        rb.linearVelocity = new Vector3(arahGerak.x * kecepatan, rb.linearVelocity.y, arahGerak.z * kecepatan);

        // --- SOLUSI ROTASI: Tambahkan offset 180 derajat saat diputar menghadap arah jalan ---
        if (arahGerak.magnitude >= 0.1f)
        {
            // Tambahkan rotasi 180 derajat pada Y agar kepala selalu di depan
            Quaternion rotasiTujuan = Quaternion.LookRotation(arahGerak) * Quaternion.Euler(0f, 180f, 0f);
            rb.MoveRotation(Quaternion.Slerp(transform.rotation, rotasiTujuan, kecepatanRotasi * Time.fixedDeltaTime));
        }

        if (inginLompat)
        {
            rb.AddForce(Vector3.up * kekuatanLompat, ForceMode.Impulse);
            inginLompat = false;
            sedangDiTanah = false;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        sedangDiTanah = true;
    }
}