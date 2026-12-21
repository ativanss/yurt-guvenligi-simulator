using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class MudurDevriye : MonoBehaviour
{
    public Transform[] devriyeNoktalari;
    public BekciKontrol bekci;
    public Sprite[] yurumeKareleri;
    public float temelHiz = 1.4f;
    public float gormeMesafesi = 3.4f;
    public int ilkGece = 2;

    Rigidbody2D rb;
    SpriteRenderer sr;
    int hedefSira;
    float bekleme, uyariBekleme, kareSayaci;
    bool selamVerildi;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    public void Sifirla(int gece)
    {
        gameObject.SetActive(gece + 1 >= ilkGece);
        rb.position = devriyeNoktalari[0].position;
        transform.position = devriyeNoktalari[0].position;
        hedefSira = 1;
        bekleme = 3;
        uyariBekleme = 0;
        selamVerildi = false;
    }

    void Update()
    {
        if (!OyunYoneticisi.Instance.ZamanAkiyor) return;

        if (bekleme > 0) bekleme -= Time.deltaTime;
        if (uyariBekleme > 0) uyariBekleme -= Time.deltaTime;

        EtrafiKontrolEt();
        Animasyon();
    }

    void FixedUpdate()
    {
        if (!OyunYoneticisi.Instance.ZamanAkiyor || bekleme > 0) return;

        Vector2 hedef = devriyeNoktalari[hedefSira].position;
        float hiz = temelHiz + OyunYoneticisi.Instance.gece * 0.12f;
        Vector2 yeniKonum = Vector2.MoveTowards(rb.position, hedef, hiz * Time.fixedDeltaTime);
        rb.MovePosition(yeniKonum);

        if (Vector2.Distance(yeniKonum, hedef) < 0.05f)
        {
            hedefSira = (hedefSira + 1) % devriyeNoktalari.Length;
            bekleme = 1.2f;
        }
    }

    void EtrafiKontrolEt()
    {
        if (uyariBekleme > 0) return;

        var oyun = OyunYoneticisi.Instance;
        float mesafe = Vector2.Distance(transform.position, bekci.transform.position);

        if (bekci.Uyuyor && mesafe < gormeMesafesi)
        {
            uyariBekleme = 25;
            bekleme = 2.5f;
            ArayuzYoneticisi.Instance.Mesaj("Müdür seni nöbette uyurken yakaladı! Müdür −15", ArayuzYoneticisi.Kirmizi);
            SesYoneticisi.Cal(SesYoneticisi.Instance.basarisiz);
            oyun.DegerEkle(-15, 0);
            return;
        }

        foreach (Olay olay in OlayYoneticisi.Instance.aktifOlaylar)
        {
            if (olay.Uzaklik(transform.position) < gormeMesafesi)
            {
                uyariBekleme = 10;
                bekleme = 2f;
                oyun.kacan++;
                ArayuzYoneticisi.Instance.Mesaj("Müdür " + olay.yer + " olayını senden önce gördü! Müdür −6", ArayuzYoneticisi.Kirmizi);
                SesYoneticisi.Cal(SesYoneticisi.Instance.basarisiz);
                OlayYoneticisi.Instance.Kaldir(olay);
                oyun.DegerEkle(-6, 3);
                return;
            }
        }

        if (mesafe < 1.8f && !selamVerildi)
        {
            selamVerildi = true;
            ArayuzYoneticisi.Instance.Mesaj("Müdür: “Kolay gelsin. Gözüm üstünde.”", ArayuzYoneticisi.Gri);
        }
        else if (mesafe > 6f)
        {
            selamVerildi = false;
        }
    }

    void Animasyon()
    {
        if (bekleme > 0)
        {
            sr.sprite = yurumeKareleri[0];
            return;
        }
        kareSayaci += Time.deltaTime;
        if (kareSayaci > 0.22f)
        {
            kareSayaci = 0;
            sr.sprite = sr.sprite == yurumeKareleri[0] ? yurumeKareleri[1] : yurumeKareleri[0];
        }
    }
}
