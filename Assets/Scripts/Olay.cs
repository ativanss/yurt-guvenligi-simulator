using UnityEngine;

public enum OlayTuru { Tost, Mac, Duvar, Misafir, Sigara, Camasir }

public class Olay : MonoBehaviour
{
    public OlayTuru tur;
    public SpriteRenderer balon;
    public SpriteRenderer[] ogrenciler;
    public SpriteRenderer[] kiyafetiDegisenler;

    [HideInInspector] public float toplamSure, kalanSure;
    [HideInInspector] public string yer, aciklama, beyan, koridor;
    [HideInInspector] public bool tekrar;
    [HideInInspector] public Transform oda;

    [HideInInspector] public Vector3[] yol;
    [HideInInspector] public float hiz;
    float tirmanma = 1.2f;
    int yolSirasi;

    Vector3[] ilkKonumlar;

    void Start()
    {
        foreach (SpriteRenderer r in kiyafetiDegisenler)
        {
            Sprite[] secenekler = OlayYoneticisi.Instance.ogrenciSpritelari;
            r.sprite = secenekler[Random.Range(0, secenekler.Length)];
        }
        ilkKonumlar = new Vector3[ogrenciler.Length];
        for (int i = 0; i < ogrenciler.Length; i++)
            ilkKonumlar[i] = ogrenciler[i].transform.localPosition;
    }

    void Update()
    {
        if (!OyunYoneticisi.Instance.ZamanAkiyor) return;

        kalanSure -= Time.deltaTime;

        if (tur == OlayTuru.Duvar)
        {
            DuvarHareketi();
        }
        else if (kalanSure <= 0)
        {
            OlayYoneticisi.Instance.OlayKacti(this);
            return;
        }

        if (tur == OlayTuru.Mac) Ziplat();
        BalonRengi();
    }

    void DuvarHareketi()
    {
        if (tirmanma > 0)
        {
            tirmanma -= Time.deltaTime;
            ogrenciler[0].transform.localPosition = ilkKonumlar[0] + Vector3.up * 0.375f;
            return;
        }
        ogrenciler[0].transform.localPosition = ilkKonumlar[0];

        if (yolSirasi >= yol.Length)
        {
            OlayYoneticisi.Instance.OlayKacti(this);
            return;
        }
        transform.position = Vector3.MoveTowards(transform.position, yol[yolSirasi], hiz * Time.deltaTime);
        if (Vector3.Distance(transform.position, yol[yolSirasi]) < 0.01f)
            yolSirasi++;
    }

    void Ziplat()
    {
        for (int i = 0; i < ogrenciler.Length; i++)
        {
            bool havada = Mathf.Sin(Time.time * 9 + i * 2) > 0.6f;
            ogrenciler[i].transform.localPosition = ilkKonumlar[i] + (havada ? Vector3.up * 0.125f : Vector3.zero);
        }
    }

    void BalonRengi()
    {
        float oran = Mathf.Clamp01(kalanSure / toplamSure);
        Color renk = oran > 0.5f ? new Color(1f, 0.82f, 0.25f)
                   : oran > 0.25f ? new Color(1f, 0.54f, 0.24f)
                   : new Color(1f, 0.27f, 0.21f);
        if (oran < 0.25f && Mathf.Sin(Time.time * 14) > 0) renk = Color.white;
        balon.color = renk;
    }

    public float KalanOran => Mathf.Clamp01(kalanSure / toplamSure);

    public float Uzaklik(Vector3 konum)
    {
        float enAz = float.MaxValue;
        foreach (SpriteRenderer o in ogrenciler)
            enAz = Mathf.Min(enAz, Vector2.Distance(konum, o.transform.position));
        return enAz;
    }
}
