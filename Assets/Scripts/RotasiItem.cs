using UnityEngine;

public class RotasiItem : MonoBehaviour
{
    [SerializeField] private float kecepatanRotasi = 100f;

    void Update()
    {
        // Memutar item secara berulang pada sumbu Y
        transform.Rotate(0f, kecepatanRotasi * Time.deltaTime, 0f, Space.Self);
    }
}