using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(Rigidbody2D))]
public class BekciKontrol : MonoBehaviour
{
    [Header("Hareket")]
    public float yurumeHizi = 3.9f;
    public float kosmaHizi = 6.25f;
    public Sprite[] yurumeKareleri;

    [Header("Fener")]
    public Light2D fener;
    public float fenerMenzili = 7.8f;

    [Header("Etkileşim")]
    public Caydanlik caydanlik;
    public Sigorta sigorta;
    public float etkilesimMesafesi = 1.5f;

    public string Konum { get; private set; } = "Güvenlik kulübesi";

    Rigidbody2D rb;
    SpriteRenderer sr;
    Vector2 hareket;
    bool kosuyor;
    float kareSayaci, adimSayaci;

    bool cayIciyor, uyuyor;
    float caySayaci, uykuSayaci;
    float itilmeSuresi, yavaslamaSuresi;
    Vector2 itilmeHizi;

    public bool Uyuyor => uyuyor;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        var oyun = OyunYoneticisi.Instance;
        hareket = Vector2.zero;
        KonumuBul();

        var tus = Keyboard.current;
        if (oyun.durum == OyunYoneticisi.Durum.Mola && tus != null &&
            (tus.pKey.wasPressedThisFrame || tus.escapeKey.wasPressedThisFrame))
        {
            oyun.MoladanDon();
            return;
        }

        if (oyun.durum != OyunYoneticisi.Durum.Oynaniyor)
        {
            ArayuzYoneticisi.Instance.IpucuYaz("");
            return;
        }

        var klavye = Keyboard.current;
        if (klavye == null) return;

        if (klavye.pKey.wasPressedThisFrame || klavye.escapeKey.wasPressedThisFrame)
        {
            oyun.MolaVer();
            return;
        }
        if (klavye.mKey.wasPressedThisFrame)
            SesYoneticisi.Instance.sessiz = !SesYoneticisi.Instance.sessiz;

        if (uyuyor)
        {
            uykuSayaci -= Time.deltaTime;
            fener.intensity = 0;
            if (uykuSayaci <= 0)
            {
                UyandirHemen();
                oyun.uyaniklik = 35;
                ArayuzYoneticisi.Instance.Mesaj("Uyandın. Neler kaçırdın acaba…", ArayuzYoneticisi.Kirmizi);
            }
            return;
        }

        if (cayIciyor)
        {
            caySayaci -= Time.deltaTime;
            int dolu = Mathf.CeilToInt((2.2f - caySayaci) / 2.2f * 6);
            ArayuzYoneticisi.Instance.IpucuYaz("Çay içiyorsun… " + new string('|', Mathf.Clamp(dolu, 0, 6)));
            if (caySayaci <= 0)
            {
                cayIciyor = false;
                oyun.uyaniklik = Mathf.Min(100, oyun.uyaniklik + 45);
                ArayuzYoneticisi.Instance.Mesaj("Çay iyi geldi. Uyanıklık +45", ArayuzYoneticisi.Yesil);
            }
            return;
        }

        if (klavye.wKey.isPressed || klavye.upArrowKey.isPressed) hareket.y += 1;
        if (klavye.sKey.isPressed || klavye.downArrowKey.isPressed) hareket.y -= 1;
        if (klavye.aKey.isPressed || klavye.leftArrowKey.isPressed) hareket.x -= 1;
        if (klavye.dKey.isPressed || klavye.rightArrowKey.isPressed) hareket.x += 1;
        hareket = hareket.normalized;
        kosuyor = klavye.leftShiftKey.isPressed || klavye.rightShiftKey.isPressed;

        Animasyon();
        UyaniklikAzalt();
        FeneriCevir();

        if (klavye.eKey.wasPressedThisFrame || klavye.spaceKey.wasPressedThisFrame)
            EtkilesimeGec();
        else
            IpucuGuncelle();
    }

    void FixedUpdate()
    {
        if (itilmeSuresi > 0)
        {
            itilmeSuresi -= Time.fixedDeltaTime;
            rb.linearVelocity = itilmeHizi;
            return;
        }

        float hiz = kosuyor ? kosmaHizi : yurumeHizi;
        if (OyunYoneticisi.Instance.uyaniklik < 15) hiz *= 0.75f;
        if (yavaslamaSuresi > 0)
        {
            yavaslamaSuresi -= Time.fixedDeltaTime;
            hiz *= 0.5f;
        }
        rb.linearVelocity = hareket * hiz;
    }

    void Animasyon()
    {
        if (hareket == Vector2.zero)
        {
            sr.sprite = yurumeKareleri[0];
            return;
        }
        kareSayaci += Time.deltaTime;
        if (kareSayaci > (kosuyor ? 0.12f : 0.18f))
        {
            kareSayaci = 0;
            sr.sprite = sr.sprite == yurumeKareleri[0] ? yurumeKareleri[1] : yurumeKareleri[0];
        }
        adimSayaci -= Time.deltaTime;
        if (adimSayaci <= 0)
        {
            adimSayaci = kosuyor ? 0.22f : 0.32f;
            SesYoneticisi.Cal(SesYoneticisi.Instance.adim, 0.5f);
        }
    }

    void UyaniklikAzalt()
    {
        var oyun = OyunYoneticisi.Instance;
        float tuketim = 1.6f + oyun.gece * 0.1f;
        if (kosuyor && hareket != Vector2.zero) tuketim *= 1.9f;
        oyun.uyaniklik -= tuketim * Time.deltaTime;

        if (oyun.uyaniklik <= 0)
        {
            oyun.uyaniklik = 0;
            uyuyor = true;
            uykuSayaci = 3.5f;
            ArayuzYoneticisi.Instance.UykuGoster(true);
            ArayuzYoneticisi.Instance.IpucuYaz("");
            SesYoneticisi.Cal(SesYoneticisi.Instance.basarisiz);
        }
    }

    void FeneriCevir()
    {
        if (Mouse.current != null && Camera.main != null)
        {
            Vector3 fare = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            Vector2 yon = fare - fener.transform.position;
            float aci = Mathf.Atan2(yon.y, yon.x) * Mathf.Rad2Deg - 90f;
            Quaternion hedef = Quaternion.Euler(0, 0, aci);
            fener.transform.rotation = Quaternion.Lerp(fener.transform.rotation, hedef, 14f * Time.deltaTime);
        }

        float u = OyunYoneticisi.Instance.uyaniklik;
        float menzil = fenerMenzili * (0.55f + 0.45f * u / 100f);
        if (u < 20 && Random.value < 0.08f) menzil *= 0.4f;
        fener.pointLightOuterRadius = menzil;
        fener.intensity = 1.3f;
    }

    void EtkilesimeGec()
    {
        Olay olay = OlayYoneticisi.Instance.EnYakinOlay(transform.position, etkilesimMesafesi);
        if (olay != null)
        {
            TutanakPaneli.Instance.Ac(olay);
            return;
        }
        GorevNoktasi nokta = GorevYoneticisi.Instance.YakindakiNokta(transform.position);
        if (nokta != null)
        {
            GorevYoneticisi.Instance.NoktayiKullan(nokta);
            return;
        }
        if (CaydanligaYakin())
        {
            caydanlik.Kullan(this);
            return;
        }
        if (SigortayaYakin())
            sigorta.Kullan();
    }

    void IpucuGuncelle()
    {
        string yazi = "";
        Olay olay = OlayYoneticisi.Instance.EnYakinOlay(transform.position, etkilesimMesafesi);
        GorevNoktasi nokta = GorevYoneticisi.Instance.YakindakiNokta(transform.position);
        if (olay != null) yazi = "[E] Müdahale et: " + olay.yer;
        else if (nokta != null) yazi = "[E] " + nokta.gorevYazisi;
        else if (CaydanligaYakin()) yazi = "[E] Çay iç";
        else if (SigortayaYakin()) yazi = "[E] Sigortayı kaldır";
        ArayuzYoneticisi.Instance.IpucuYaz(yazi);
    }

    bool CaydanligaYakin()
    {
        return Vector2.Distance(transform.position, caydanlik.transform.position) < 1.6f;
    }

    bool SigortayaYakin()
    {
        return sigorta.Atik && Vector2.Distance(transform.position, sigorta.transform.position) < 1.6f;
    }

    void KonumuBul()
    {
        Konum = "Bahçe";
        foreach (Collider2D c in Physics2D.OverlapPointAll(transform.position))
        {
            Bolge bolge = c.GetComponent<Bolge>();
            if (bolge != null) Konum = bolge.ad;
        }
    }

    public void It(Vector2 hiz)
    {
        itilmeHizi = hiz;
        itilmeSuresi = 0.25f;
    }

    public void Yavasla(float sure)
    {
        yavaslamaSuresi = sure;
    }

    public void CayIcmeyeBasla()
    {
        cayIciyor = true;
        caySayaci = 2.2f;
        SesYoneticisi.Cal(SesYoneticisi.Instance.cay);
    }

    public void Isinla(Vector3 hedef)
    {
        rb.position = hedef;
        transform.position = hedef;
    }

    public void Sifirla(Vector3 konum)
    {
        Isinla(konum);
        cayIciyor = false;
        itilmeSuresi = 0;
        yavaslamaSuresi = 0;
        rb.linearVelocity = Vector2.zero;
        UyandirHemen();
        sr.sprite = yurumeKareleri[0];
        fener.transform.rotation = Quaternion.identity;
        fener.intensity = 1.3f;
        fener.pointLightOuterRadius = fenerMenzili;
    }

    public void UyandirHemen()
    {
        uyuyor = false;
        ArayuzYoneticisi.Instance.UykuGoster(false);
    }
}
