// [Nama Lengkap] - [NIM] - GJ24B
using UnityEngine;

public class LightSwitch : MonoBehaviour
{
    public Light lampuRuangan;
    public Color warnaNyala = Color.green;
    public Color warnaPadam = Color.red;

    private Renderer rend;

    void Start()
    {
        rend = GetComponent<Renderer>();
        UpdateWarna();
    }

    public void ToggleLampu()
    {
        if (lampuRuangan == null)
        {
            Debug.LogWarning("[LIGHT SWITCH] Referensi lampuRuangan belum diisi!");
            return;
        }

        lampuRuangan.enabled = !lampuRuangan.enabled;
        UpdateWarna();

        Debug.Log("[LIGHT SWITCH] " + (lampuRuangan.enabled ? "MENYALA" : "PADAM"));
    }

    void UpdateWarna()
    {
        if (rend == null || lampuRuangan == null) return;
        rend.material.color = lampuRuangan.enabled ? warnaNyala : warnaPadam;
    }
}