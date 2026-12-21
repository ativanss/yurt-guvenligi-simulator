using UnityEngine;

public class Anahtar : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D diger)
    {
        if (diger.GetComponent<BekciKontrol>() == null) return;
        if (!OyunYoneticisi.Instance.ZamanAkiyor) return;

        gameObject.SetActive(false);
        GorevYoneticisi.Instance.AnahtarAlindi();
    }
}
