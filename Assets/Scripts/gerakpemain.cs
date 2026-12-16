// [Nama Lengkap] - [NIM] - GJ24B
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class gerakpemain : MonoBehaviour
{
    public Transform kameraPemain;
    public float kecepatan = 5f;
    public float sensitivitasMouse = 2f;
    public float gravitasi = -9.81f;

    private CharacterController cc;
    private float pitch = 0f;
    private float kecepatanVertikal = 0f;

    void Start()
    {
        cc = GetComponent<CharacterController>();
        if (kameraPemain == null && Camera.main != null)
            kameraPemain = Camera.main.transform;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        LihatMouse();
        Gerak();
    }

    void LihatMouse()
    {
        float mx = Input.GetAxis("Mouse X") * sensitivitasMouse;
        float my = Input.GetAxis("Mouse Y") * sensitivitasMouse;

        transform.Rotate(0f, mx, 0f);               // putar badan kiri-kanan

        pitch -= my;
        pitch = Mathf.Clamp(pitch, -80f, 80f);       // batasi dongak/tunduk
        kameraPemain.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    void Gerak()
    {
        float x = Input.GetAxis("Horizontal");       // A / D
        float z = Input.GetAxis("Vertical");         // W / S
        Vector3 arah = transform.right * x + transform.forward * z;

        if (cc.isGrounded && kecepatanVertikal < 0f) kecepatanVertikal = -2f;
        kecepatanVertikal += gravitasi * Time.deltaTime;

        Vector3 gerak = arah * kecepatan + Vector3.up * kecepatanVertikal;
        cc.Move(gerak * Time.deltaTime);             // berbasis deltaTime
    }
}