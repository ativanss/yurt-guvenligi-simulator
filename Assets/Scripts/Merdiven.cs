using UnityEngine;

public class Merdiven : MonoBehaviour
{
    public Transform hedef;
    public string mesaj;

    void OnTriggerEnter2D(Collider2D diger)
    {
        BekciKontrol bekci = diger.GetComponent<BekciKontrol>();
        if (bekci == null) return;

        bekci.Isinla(hedef.position);
        if (mesaj != "")
            ArayuzYoneticisi.Instance.Mesaj(mesaj, ArayuzYoneticisi.Gri);
    }
}
