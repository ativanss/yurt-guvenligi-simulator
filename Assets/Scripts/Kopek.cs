using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Kopek : MonoBehaviour
{
    public enum Durum { Uyuyor, Dolasiyor, Kovaliyor, Uzaklasiyor }

    public BekciKontrol bekci;
    public Sprite[] kareler;
    public Vector2 alanEnAz = new Vector2(2.5f, 2.5f);
    public Vector2 alanEnCok = new Vector2(57.5f, 10.8f);
    public float dolasmaHizi = 1.3f;
    public float kovalamaHizi = 3.3f;
    public float farketmeMesafesi = 4.5f;
    public Durum durum;

    Rigidbody2D rb;
    SpriteRenderer sr;
    Vector3 baslangic;
    Vector2 hedef;
    float sayac, kareSayaci;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        baslangic = transform.position;
    }

    public void Sifirla()
    {
        rb.position = baslangic;
        transform.position = baslangic;
        rb.linearVelocity = Vector2.zero;
        durum = Durum.Uyuyor;
        sr.sprite = kareler[0];
    }

    void Update()
    {
        var oyun = OyunYoneticisi.Instance;
        if (!oyun.ZamanAkiyor) return;

        Vector2 bekciKonumu = bekci.transform.position;
        float mesafe = Vector2.Distance(transform.position, bekciKonumu);
        bool bekciBahcede = AlanIcinde(bekciKonumu);

        if (durum == Durum.Uyuyor)
        {
            if (oyun.saat >= 23 * 60)
            {
                durum = Durum.Dolasiyor;
                YeniHedefSec();
            }
        }
        else if (durum == Durum.Dolasiyor)
        {
            if (bekciBahcede && mesafe < farketmeMesafesi)
            {
                durum = Durum.Kovaliyor;
                SesYoneticisi.Cal(SesYoneticisi.Instance.havlama, 0.7f);
                ArayuzYoneticisi.Instance.Mesaj("Karabaş seni fark etti, koş!", ArayuzYoneticisi.Sari);
            }
            else
            {
                sayac -= Time.deltaTime;
                if (sayac <= 0 || Vector2.Distance(rb.position, hedef) < 0.3f)
                    YeniHedefSec();
            }
        }
        else if (durum == Durum.Kovaliyor)
        {
            if (!bekciBahcede || mesafe > farketmeMesafesi * 2f)
            {
                durum = Durum.Dolasiyor;
                YeniHedefSec();
            }
        }
        else
        {
            sayac -= Time.deltaTime;
            if (sayac <= 0)
            {
                durum = Durum.Dolasiyor;
                YeniHedefSec();
            }
        }

        Animasyon();
    }

    void FixedUpdate()
    {
        if (!OyunYoneticisi.Instance.ZamanAkiyor || durum == Durum.Uyuyor)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 bekciKonumu = bekci.transform.position;
        Vector2 yon;
        float hiz;

        if (durum == Durum.Kovaliyor)
        {
            yon = bekciKonumu - rb.position;
            hiz = kovalamaHizi + OyunYoneticisi.Instance.gece * 0.1f;
        }
        else if (durum == Durum.Uzaklasiyor)
        {
            yon = rb.position - bekciKonumu;
            hiz = dolasmaHizi * 1.6f;
        }
        else
        {
            yon = hedef - rb.position;
            hiz = dolasmaHizi;
        }

        rb.linearVelocity = yon.normalized * hiz;
        if (Mathf.Abs(yon.x) > 0.05f) sr.flipX = yon.x < 0;
    }

    void YeniHedefSec()
    {
        hedef = new Vector2(Random.Range(alanEnAz.x, alanEnCok.x), Random.Range(alanEnAz.y, alanEnCok.y));
        sayac = Random.Range(3f, 6f);
    }

    bool AlanIcinde(Vector2 nokta)
    {
        return nokta.x > alanEnAz.x && nokta.x < alanEnCok.x && nokta.y > alanEnAz.y && nokta.y < alanEnCok.y;
    }

    void Animasyon()
    {
        if (rb.linearVelocity.magnitude < 0.1f)
        {
            sr.sprite = kareler[0];
            return;
        }
        kareSayaci += Time.deltaTime;
        if (kareSayaci > (durum == Durum.Kovaliyor ? 0.1f : 0.2f))
        {
            kareSayaci = 0;
            sr.sprite = sr.sprite == kareler[0] ? kareler[1] : kareler[0];
        }
    }

    void OnCollisionEnter2D(Collision2D carpisma)
    {
        BekciKontrol yakalanan = carpisma.collider.GetComponent<BekciKontrol>();
        if (yakalanan == null || durum != Durum.Kovaliyor) return;

        Vector2 itmeYonu = (yakalanan.transform.position - transform.position).normalized;
        yakalanan.It(itmeYonu * 8f);

        durum = Durum.Uzaklasiyor;
        sayac = 5f;
        SesYoneticisi.Cal(SesYoneticisi.Instance.havlama);
        ArayuzYoneticisi.Instance.Mesaj("Karabaş paçana yapıştı, havlaması yurdu uyandırdı! Gerginlik +5", ArayuzYoneticisi.Kirmizi);
        OyunYoneticisi.Instance.DegerEkle(0, 5);
    }
}
