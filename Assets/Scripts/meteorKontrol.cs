using UnityEngine;

public class meteorKontrol : MonoBehaviour
{
    public meteorVeri veri;
    public bool okyanus = false;

    void Start()
    {
        hesaplamalar.hepsi(veri, okyanus);

        Debug.Log("Kütle: " + veri.kutle.ToString("E") + " kg");
        Debug.Log("Enerji: " + veri.enerji.ToString("E") + " J");
        Debug.Log("Megaton: " + veri.megaton.ToString("F1") + " Mt TNT");
        Debug.Log("Krater: " + (veri.krater / 1000).ToString("F2") + " km");
        Debug.Log("Deprem: " + veri.deprem.ToString("F1"));
        if (okyanus) Debug.Log("Tsunami: " + veri.tsunami.ToString("F1") + " m");
    }
}
