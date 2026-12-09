using UnityEngine;

public class OyunYoneticisi : MonoBehaviour
{
    public static OyunYoneticisi Instance;

    public enum Durum { Menu, Giris, Oynaniyor, Panel, Mola, Rapor, Bitti }
    public Durum durum = Durum.Menu;

    [Header("Referanslar")]
    public BekciKontrol bekci;
    public Transform bekciBaslangic;
    public Sigorta sigorta;

    [Header("Göstergeler (0-100)")]
    public float mudur = 60;
    public float gerginlik = 20;
    public float uyaniklik = 100;

    [Header("Zaman")]
    public int gece;
    public float saat;
    public float geceZamani;

    public int tutanak, uyari, gozYum, kacan;
    int topTutanak, topUyari, topGozYum, topKacan;

    public bool catiIpucuVerildi;

    const float GeceSuresi = 300f;
    const float Baslangic = 22 * 60;
    const float Bitis = 30 * 60;
    const float SokagaCikma = 23 * 60;

    public static readonly string[] Gunler = { "Pazartesi", "Salı", "Çarşamba", "Perşembe", "Cuma", "Cumartesi", "Pazar" };
    readonly string[] girisYazilari =
    {
        "İlk gecen. Sakin başlar, sakin biter… belki.",
        "Turnikenin kart okuyucusu bozuk diyorlar. Kaçak misafire dikkat.",
        "Çatı kapısının kilidi yine kırık. Yukarıdan duman gelirse şaşırma.",
        "Yarın vize var. Çamaşırhane sırası savaşa döndü.",
        "Hafta sonu başlıyor. Duvarlar bu gece çok hareketli olacak.",
        "Derbi gecesi. Koridorlar gol sesiyle inleyecek.",
        "Son gece. Müdür sabah denetime geliyor, rezil olma."
    };

    float baslangicMudur, baslangicGerginlik;
    bool sokagaCikmaDuyuruldu, saatUcDuyuruldu;

    public bool ZamanAkiyor => durum == Durum.Oynaniyor;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        AnaMenu();
    }

    void Update()
    {
        if (durum != Durum.Oynaniyor) return;

        float dt = Time.deltaTime;
        geceZamani += dt;
        saat += dt * (Bitis - Baslangic) / GeceSuresi;

        if (!sokagaCikmaDuyuruldu && saat >= SokagaCikma)
        {
            sokagaCikmaDuyuruldu = true;
            ArayuzYoneticisi.Instance.Mesaj("23:00. Ana kapı kilitlendi, artık duvarlara dikkat.", ArayuzYoneticisi.Sari);
            SesYoneticisi.Cal(SesYoneticisi.Instance.telsiz);
        }
        if (!saatUcDuyuruldu && saat >= 27 * 60)
        {
            saatUcDuyuruldu = true;
            ArayuzYoneticisi.Instance.Mesaj("03:00. Gecenin en ağır saati.", ArayuzYoneticisi.Gri);
        }

        gerginlik = Mathf.Max(0, gerginlik - 0.04f * dt);

        if (saat >= Bitis)
        {
            saat = Bitis;
            GeceyiBitir();
        }
    }

    public void DegerEkle(float mudurFarki, float gerginlikFarki)
    {
        mudur = Mathf.Clamp(mudur + mudurFarki, 0, 100);
        gerginlik = Mathf.Clamp(gerginlik + gerginlikFarki, 0, 100);
        ArayuzYoneticisi.Instance.CubukParlat(mudurFarki != 0, gerginlikFarki != 0);

        if (durum == Durum.Bitti || durum == Durum.Menu) return;
        if (mudur <= 0) Kaybet(true);
        else if (gerginlik >= 100) Kaybet(false);
    }

    public static string SaatYazisi(float dakika)
    {
        int s = (int)(dakika / 60) % 24;
        int d = (int)(dakika % 60);
        return s.ToString("00") + ":" + d.ToString("00");
    }

    public void AnaMenu()
    {
        durum = Durum.Menu;
        OlayYoneticisi.Instance.HepsiniTemizle();
        bekci.Sifirla(bekciBaslangic.position);
        ArayuzYoneticisi.Instance.HudGoster(false);

        string metin = "Saat 22:00. Fenerini al, kulübeden çık. Tost makineleri, duvardan atlayanlar, " +
                       "çatıda sigara içenler, turnikeden sızan misafirler… Yedi gece boyunca müdürü " +
                       "memnun et ama öğrencileri de küstürme.\n\n" +
                       "<b>Müdür</b> sıfıra inerse kovulursun.\n" +
                       "<b>Gerginlik</b> dolarsa toplu dilekçe gelir.\n" +
                       "<b>Uyanıklık</b> biterse uyuyakalırsın. Kulübede çay var.";

        if (PlayerPrefs.HasKey("kayitGece"))
        {
            string gun = Gunler[PlayerPrefs.GetInt("kayitGece")];
            ArayuzYoneticisi.Instance.EkranGoster("Yurt Güvenliği Simulator", metin,
                "Devam et: " + gun + " gecesi", DevamEt, "Yeni hafta", YeniOyun);
        }
        else
        {
            ArayuzYoneticisi.Instance.EkranGoster("Yurt Güvenliği Simulator", metin, "Vardiyaya başla", YeniOyun);
        }
    }

    public void YeniOyun()
    {
        PlayerPrefs.DeleteKey("kayitGece");
        gece = 0;
        mudur = 60;
        gerginlik = 20;
        topTutanak = topUyari = topGozYum = topKacan = 0;
        catiIpucuVerildi = false;
        GirisEkrani();
    }

    public void DevamEt()
    {
        gece = PlayerPrefs.GetInt("kayitGece");
        mudur = PlayerPrefs.GetFloat("kayitMudur");
        gerginlik = PlayerPrefs.GetFloat("kayitGerginlik");
        topTutanak = PlayerPrefs.GetInt("topTutanak");
        topUyari = PlayerPrefs.GetInt("topUyari");
        topGozYum = PlayerPrefs.GetInt("topGozYum");
        topKacan = PlayerPrefs.GetInt("topKacan");
        catiIpucuVerildi = PlayerPrefs.GetInt("catiIpucu") == 1;
        GirisEkrani();
    }

    void GirisEkrani()
    {
        saat = Baslangic;
        geceZamani = 0;
        tutanak = uyari = gozYum = kacan = 0;
        uyaniklik = 100;
        sokagaCikmaDuyuruldu = false;
        saatUcDuyuruldu = false;
        baslangicMudur = mudur;
        baslangicGerginlik = gerginlik;

        OlayYoneticisi.Instance.HepsiniTemizle();
        sigorta.Duzelt(false);
        bekci.Sifirla(bekciBaslangic.position);
        ArayuzYoneticisi.Instance.KayitTemizle();
        ArayuzYoneticisi.Instance.HudGoster(true);
        durum = Durum.Giris;

        string metin = girisYazilari[gece];
        if (gece == 0)
            metin += "\n\nİpucu: Ünlemler olay yeri; ekran dışındaysa kenarda ok çıkar. " +
                     "Kulübedeki çaydanlıktan E ile çay içersin. 23:00'te ana kapı kilitlenir.";

        ArayuzYoneticisi.Instance.EkranGoster(Gunler[gece] + " gecesi", "Gece " + (gece + 1) + " / 7 · 22:00\n\n" + metin,
            "Kulübeden çık", GeceyiBaslat);
    }

    void GeceyiBaslat()
    {
        ArayuzYoneticisi.Instance.EkranGizle();
        durum = Durum.Oynaniyor;
        ArayuzYoneticisi.Instance.Mesaj(Gunler[gece] + " vardiyası başladı. Kolay gelsin.", ArayuzYoneticisi.Gri);
    }

    public void MolaVer()
    {
        durum = Durum.Mola;
        ArayuzYoneticisi.Instance.EkranGoster("Mola", "Çay demleniyor, yurt bekliyor.", "Devam", MoladanDon, "Ana menü", AnaMenu);
    }

    public void MoladanDon()
    {
        ArayuzYoneticisi.Instance.EkranGizle();
        durum = Durum.Oynaniyor;
    }

    void GeceyiBitir()
    {
        durum = Durum.Rapor;
        OlayYoneticisi.Instance.HepsiniTemizle();
        topTutanak += tutanak; topUyari += uyari; topGozYum += gozYum; topKacan += kacan;
        bool sonGece = gece == 6;

        string mudurSozu = mudur >= 75 ? "“Aferin. Böyle devam.”"
                         : mudur >= 50 ? "“İdare eder. Çayı biraz az iç.”"
                         : mudur >= 30 ? "“Bir daha böyle olursa tutanağı ben tutarım.”"
                         : "“Bu son uyarın.”";
        string ogrenciNotu = gerginlik >= 70 ? "Koridorlarda adının geçtiği bir dilekçe dolaşıyor."
                           : gerginlik >= 40 ? "Öğrenciler selam veriyor ama göz ucuyla."
                           : "Öğrenciler sabah kahvaltısında sana da simit ayırdı.";

        string metin = Gunler[gece] + " · 22:00–06:00\n\n" +
                       "Tutanak tutulan: " + tutanak + "\n" +
                       "Sözlü uyarı: " + uyari + "\n" +
                       "Göz yumulan: " + gozYum + "\n" +
                       "Kaçırılan olay: " + kacan + "\n" +
                       "Müdür memnuniyeti: " + Mathf.RoundToInt(mudur) + " / 100\n" +
                       "Öğrenci gerginliği: " + Mathf.RoundToInt(gerginlik) + " / 100\n\n" +
                       "<b>Müdür:</b> " + mudurSozu + "\n" + ogrenciNotu;

        if (sonGece)
        {
            PlayerPrefs.DeleteKey("kayitGece");
            ArayuzYoneticisi.Instance.EkranGoster("Vardiya teslim raporu", metin, "Haftalık değerlendirme", HaftaSonu);
        }
        else
        {
            Kaydet();
            metin += "\n\nYarın gece müdür +10, gerginlik −15 ile başlar.";
            ArayuzYoneticisi.Instance.EkranGoster("Vardiya teslim raporu", metin, Gunler[gece + 1] + " gecesine geç", SonrakiGece);
        }
    }

    void Kaydet()
    {
        PlayerPrefs.SetInt("kayitGece", gece + 1);
        PlayerPrefs.SetFloat("kayitMudur", Mathf.Min(100, mudur + 10));
        PlayerPrefs.SetFloat("kayitGerginlik", Mathf.Max(0, gerginlik - 15));
        PlayerPrefs.SetInt("topTutanak", topTutanak);
        PlayerPrefs.SetInt("topUyari", topUyari);
        PlayerPrefs.SetInt("topGozYum", topGozYum);
        PlayerPrefs.SetInt("topKacan", topKacan);
        PlayerPrefs.SetInt("catiIpucu", catiIpucuVerildi ? 1 : 0);
        PlayerPrefs.Save();
    }

    void SonrakiGece()
    {
        gece++;
        mudur = Mathf.Min(100, mudur + 10);
        gerginlik = Mathf.Max(0, gerginlik - 15);
        GirisEkrani();
    }

    void Kaybet(bool mudurYuzunden)
    {
        durum = Durum.Bitti;
        bekci.UyandirHemen();
        string baslik = mudurYuzunden ? "Görevine son verildi" : "Toplu dilekçe";
        string metin = Gunler[gece] + ", " + SaatYazisi(saat) + "\n\n" + (mudurYuzunden
            ? "Müdür seni odasına çağırdı: “Bu yurt başıboş kalamaz.” Kartını ve fenerini teslim ettin."
            : "Öğrenciler 214 imzalı bir dilekçeyle bölge müdürlüğüne gitti. Konu: “Gece güvenliğinin tutanak merakı.” Yerin değiştirildi.");
        ArayuzYoneticisi.Instance.EkranGoster(baslik, metin, Gunler[gece] + " gecesini tekrar dene", TekrarDene, "Ana menü", AnaMenu);
    }

    void TekrarDene()
    {
        mudur = baslangicMudur;
        gerginlik = baslangicGerginlik;
        GirisEkrani();
    }

    void HaftaSonu()
    {
        string unvan = topTutanak > topGozYum * 2 ? "Tutanak makinesi"
                     : topGozYum > topTutanak * 2 ? "Yurdun abisi"
                     : "Dengenin ustası";
        string metin = "Yedi geceyi çıkardın. Yurt hâlâ ayakta, sen de.\n\n" +
                       "Toplam tutanak: " + topTutanak + "\n" +
                       "Sözlü uyarı: " + topUyari + "\n" +
                       "Göz yumulan: " + topGozYum + "\n" +
                       "Kaçırılan: " + topKacan + "\n\n" +
                       "Unvanın: <b>" + unvan + "</b>";
        ArayuzYoneticisi.Instance.EkranGoster("Haftalık değerlendirme", metin, "Yeni hafta", YeniOyun, "Ana menü", AnaMenu);
    }
}
