using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RaycastExample : MonoBehaviour
{
    // Update is called once per frame
    void Update()
    {
        if (Input.GetButtonDown("Fire1"))
        {
            RaycastHit hit;
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out hit))
            {
                // Apabila ray bertabrakan dengan objek
                Debug.Log("Objek yang terkena: " + hit.collider.gameObject.name);
                // Lakukan tindakan selanjutnya, seperti mengubah warna objek atau menjalankan suatu fungsi
            }
        }
    }

    void OnDrawGizmos()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(ray.origin, hit.point);
            //Metode ini akan menampilkan gizmos garis di dalam Editor Unity, memungkinkan Anda untuk melihat jalur yang akan diambil oleh Raycast.
        }
    }
}
