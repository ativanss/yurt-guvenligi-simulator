using UnityEngine;

public class ZararVeren : MonoBehaviour
{
    public float uyaniklikKaybi = 8;
    public float yavaslatmaSuresi = 3;
    public string mesaj = "Ayağına cam battı, topallıyorsun!";

    float bekleme;

    void Update()
    {
        if (bekleme > 0) bekleme -= Time.deltaTime;
    }

    void OnTriggerEnter2D(Collider2D diger)
    {
        BekciKontrol bekci = diger.GetComponent<BekciKontrol>();
        if (bekci == null || bekleme > 0) return;

        bekleme = 2;
        var oyun = OyunYoneticisi.Instance;
        oyun.uyaniklik = Mathf.Max(0, oyun.uyaniklik - uyaniklikKaybi);
        bekci.Yavasla(yavaslatmaSuresi);

        ArayuzYoneticisi.Instance.Mesaj(mesaj + " Uyanıklık −" + uyaniklikKaybi, ArayuzYoneticisi.Kirmizi);
        SesYoneticisi.Cal(SesYoneticisi.Instance.cam);
    }
}
