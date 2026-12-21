using System.Collections.Generic;
using UnityEngine;

public class OlayYoneticisi : MonoBehaviour
{
    public static OlayYoneticisi Instance;

    [Header("Olay prefab'ları (OlayTuru sırasıyla)")]
    public Olay[] olayPrefablari;

    [Header("Olay noktaları")]
    public Transform[] odalar;
    public Transform[] koridorNoktalari;
    public Transform[] duvarNoktalari;
    public Transform[] catiNoktalari;
    public Transform[] camasirNoktalari;
    public Transform turnikeNoktasi;
    public Transform kaldirimNoktasi;
    public Transform kapiNoktasi;

    public Sigorta sigorta;
    public Sprite[] ogrenciSpritelari;
    public GameObject kirikCamPrefabi;

    List<GameObject> camlar = new List<GameObject>();

    [HideInInspector] public List<Olay> aktifOlaylar = new List<Olay>();

    class OlayBilgisi
    {
        public int ilkGece;
        public float agirlik;
        public float sure;
        public string dogmaMesaji, kacmaMesaji;
        public float mudurCezasi, gerginlikCezasi;
        public string[] aciklamalar, beyanlar;
    }

    OlayBilgisi[] bilgiler;

    class PlanliIs
    {
        public float zaman;
        public bool mudurDuydu;
        public OlayTuru tur;
        public Transform oda;
    }
    List<PlanliIs> planliIsler = new List<PlanliIs>();

    float dogmaSayaci = 5;

    void Awake()
    {
        Instance = this;
        BilgileriDoldur();
    }

    void Update()
    {
        var oyun = OyunYoneticisi.Instance;
        if (!oyun.ZamanAkiyor) return;

        dogmaSayaci -= Time.deltaTime;
        if (dogmaSayaci <= 0)
        {
            int n = oyun.gece + 1;
            dogmaSayaci = Mathf.Max(5, 14 - n * 1.2f) * Random.Range(0.7f, 1.3f);
            int enFazla = Mathf.Min(5, 2 + Mathf.FloorToInt((n - 1) / 1.5f));
            if (aktifOlaylar.Count < enFazla && oyun.saat < 30 * 60 - 12)
                OlayDogur(TurSec(), null, false);
        }

        for (int i = planliIsler.Count - 1; i >= 0; i--)
        {
            PlanliIs planli = planliIsler[i];
            if (oyun.geceZamani < planli.zaman) continue;
            planliIsler.RemoveAt(i);

            if (planli.mudurDuydu)
            {
                ArayuzYoneticisi.Instance.Mesaj("Müdür kamerada gördü: “Göz yummak yok!” Müdür −10", ArayuzYoneticisi.Kirmizi);
                SesYoneticisi.Cal(SesYoneticisi.Instance.basarisiz);
                oyun.DegerEkle(-10, 0);
            }
            else if (aktifOlaylar.Count < 6)
            {
                OlayDogur(planli.tur, planli.oda, true);
            }
            if (!oyun.ZamanAkiyor) return;
        }
    }

    OlayTuru TurSec()
    {
        var oyun = OyunYoneticisi.Instance;
        int n = oyun.gece + 1;
        float[] agirliklar = new float[bilgiler.Length];
        float toplam = 0;

        for (int i = 0; i < bilgiler.Length; i++)
        {
            OlayTuru tur = (OlayTuru)i;
            if (n < bilgiler[i].ilkGece) continue;
            if (tur == OlayTuru.Duvar && oyun.saat < 23 * 60) continue;
            bool tekSeferlik = tur == OlayTuru.Misafir || tur == OlayTuru.Sigara || tur == OlayTuru.Camasir;
            if (tekSeferlik && TurAktifMi(tur)) continue;

            float a = bilgiler[i].agirlik;
            if (n == 5 && tur == OlayTuru.Duvar) a *= 2.2f;
            if (n == 6 && tur == OlayTuru.Mac) a *= 2.5f;
            agirliklar[i] = a;
            toplam += a;
        }

        float r = Random.value * toplam;
        for (int i = 0; i < agirliklar.Length; i++)
        {
            r -= agirliklar[i];
            if (agirliklar[i] > 0 && r <= 0) return (OlayTuru)i;
        }
        return OlayTuru.Tost;
    }

    bool TurAktifMi(OlayTuru tur)
    {
        foreach (Olay o in aktifOlaylar)
            if (o.tur == tur) return true;
        return false;
    }

    public void OlayDogur(OlayTuru tur, Transform istenenOda, bool tekrar)
    {
        var oyun = OyunYoneticisi.Instance;
        OlayBilgisi bilgi = bilgiler[(int)tur];
        Vector3 konum;
        string yer;
        string koridor = "";
        Transform oda = null;

        switch (tur)
        {
            case OlayTuru.Tost:
                List<Transform> bosOdalar = new List<Transform>();
                foreach (Transform t in odalar)
                    if (!OdaDoluMu(t)) bosOdalar.Add(t);
                if (bosOdalar.Count == 0) return;
                oda = (istenenOda != null && bosOdalar.Contains(istenenOda)) ? istenenOda : bosOdalar[Random.Range(0, bosOdalar.Count)];
                konum = oda.position;
                yer = oda.name;
                koridor = int.Parse(oda.name.Substring(4)) < 200 ? "A" : "B";
                break;

            case OlayTuru.Mac:
                Transform nokta = koridorNoktalari[Random.Range(0, koridorNoktalari.Length)];
                foreach (Olay o in aktifOlaylar)
                    if (o.tur == OlayTuru.Mac && Vector2.Distance(o.transform.position, nokta.position) < 5.6f) return;
                konum = nokta.position;
                yer = nokta.name;
                koridor = nokta.name.Substring(0, 1);
                break;

            case OlayTuru.Duvar:
                konum = duvarNoktalari[Random.Range(0, duvarNoktalari.Length)].position;
                yer = "Bahçe duvarı";
                break;

            case OlayTuru.Misafir:
                konum = turnikeNoktasi.position;
                yer = "Turnike";
                break;

            case OlayTuru.Sigara:
                konum = catiNoktalari[Random.Range(0, catiNoktalari.Length)].position;
                yer = "Çatı";
                break;

            default:
                konum = camasirNoktalari[Random.Range(0, camasirNoktalari.Length)].position;
                yer = "Çamaşırhane";
                break;
        }

        Olay olay = Instantiate(olayPrefablari[(int)tur], konum, Quaternion.identity, transform);
        olay.yer = yer;
        olay.koridor = koridor;
        olay.oda = oda;
        olay.tekrar = tekrar;
        olay.aciklama = bilgi.aciklamalar[Random.Range(0, bilgi.aciklamalar.Length)];
        olay.beyan = bilgi.beyanlar[Random.Range(0, bilgi.beyanlar.Length)];
        olay.toplamSure = bilgi.sure * (1 - oyun.gece * 0.06f);

        if (tur == OlayTuru.Duvar)
        {
            float kaldirimY = kaldirimNoktasi.position.y;
            olay.yol = new Vector3[]
            {
                new Vector3(konum.x, kaldirimY, 0),
                new Vector3(kapiNoktasi.position.x, kaldirimY, 0),
                kapiNoktasi.position
            };
            olay.hiz = (15 + (oyun.gece + 1) * 1.6f) / 16f;
            float uzunluk = Vector3.Distance(konum, olay.yol[0]) + Vector3.Distance(olay.yol[0], olay.yol[1]) + Vector3.Distance(olay.yol[1], olay.yol[2]);
            olay.toplamSure = uzunluk / olay.hiz + 1.2f;

            Vector3 camKonumu = Vector3.Lerp(konum, olay.yol[0], Random.Range(0.3f, 0.7f));
            camlar.Add(Instantiate(kirikCamPrefabi, camKonumu, Quaternion.identity, transform));
        }
        olay.kalanSure = olay.toplamSure;
        aktifOlaylar.Add(olay);

        string mesaj = tekrar ? yer + ": az önce uyardığın öğrenciler yine iş başında!" : bilgi.dogmaMesaji.Replace("{yer}", yer);
        ArayuzYoneticisi.Instance.Mesaj(mesaj, ArayuzYoneticisi.Sari);
        SesYoneticisi.Cal(SesYoneticisi.Instance.telsiz);

        if (tur == OlayTuru.Sigara && !oyun.catiIpucuVerildi)
        {
            oyun.catiIpucuVerildi = true;
            ArayuzYoneticisi.Instance.Mesaj("Çatıya giriş: A koridorunun ortasındaki merdivenden.", ArayuzYoneticisi.Gri);
        }
    }

    bool OdaDoluMu(Transform oda)
    {
        foreach (Olay o in aktifOlaylar)
            if (o.oda == oda) return true;
        return false;
    }

    public void OlayKacti(Olay olay)
    {
        OlayBilgisi bilgi = bilgiler[(int)olay.tur];
        Kaldir(olay);
        OyunYoneticisi.Instance.kacan++;

        string mesaj = bilgi.kacmaMesaji.Replace("{yer}", olay.yer).Replace("{koridor}", olay.koridor);
        ArayuzYoneticisi.Instance.Mesaj(mesaj, ArayuzYoneticisi.Kirmizi);

        if (olay.tur == OlayTuru.Tost)
        {
            sigorta.SigortaAt(olay.koridor);
            SesYoneticisi.Cal(SesYoneticisi.Instance.sigorta);
            ArayuzYoneticisi.Instance.Mesaj("Sigorta panosu giriş holünde, sol duvarda.", ArayuzYoneticisi.Gri);
        }
        else
        {
            SesYoneticisi.Cal(SesYoneticisi.Instance.basarisiz);
        }
        OyunYoneticisi.Instance.DegerEkle(bilgi.mudurCezasi, bilgi.gerginlikCezasi);
    }

    public void Kaldir(Olay olay)
    {
        aktifOlaylar.Remove(olay);
        Destroy(olay.gameObject);
    }

    public void TekrarPlanla(OlayTuru tur, Transform oda)
    {
        planliIsler.Add(new PlanliIs { zaman = OyunYoneticisi.Instance.geceZamani + Random.Range(18f, 30f), tur = tur, oda = oda });
    }

    public void MudurDuyduPlanla()
    {
        planliIsler.Add(new PlanliIs { zaman = OyunYoneticisi.Instance.geceZamani + Random.Range(6f, 12f), mudurDuydu = true });
    }

    public Olay EnYakinOlay(Vector3 konum, float enFazlaMesafe)
    {
        Olay enYakin = null;
        float enAz = enFazlaMesafe;
        foreach (Olay o in aktifOlaylar)
        {
            float d = o.Uzaklik(konum);
            if (d < enAz)
            {
                enAz = d;
                enYakin = o;
            }
        }
        return enYakin;
    }

    public void HepsiniTemizle()
    {
        foreach (Olay o in aktifOlaylar)
            Destroy(o.gameObject);
        aktifOlaylar.Clear();
        foreach (GameObject cam in camlar)
            Destroy(cam);
        camlar.Clear();
        planliIsler.Clear();
        dogmaSayaci = 5;
    }

    void BilgileriDoldur()
    {
        bilgiler = new OlayBilgisi[6];

        bilgiler[(int)OlayTuru.Tost] = new OlayBilgisi
        {
            ilkGece = 1, agirlik = 3, sure = 42, mudurCezasi = -8, gerginlikCezasi = 4,
            dogmaMesaji = "{yer} kapısının altından yanık kaşar kokusu geliyor.",
            kacmaMesaji = "{yer}: sigorta attı! {koridor} koridoru karanlığa gömüldü.",
            aciklamalar = new[] { "Masada fişe takılı tost makinesi, yanında yarım ekmek ve kaşar.", "Çaydanlığın arkasına saklanmış bir tost makinesi. Kaşar hâlâ cızırdıyor.", "Prizde üçlü uzatma, ucunda tost makinesi ve su ısıtıcısı." },
            beyanlar = new[] { "Abi sınav haftası, yemekhane kapalıydı!", "Hocam bu tost makinesi değil, saç düzleştirici.", "Annem yolladı abi, ayıp olmasın diye kullanıyorum." }
        };
        bilgiler[(int)OlayTuru.Mac] = new OlayBilgisi
        {
            ilkGece = 1, agirlik = 3, sure = 40, mudurCezasi = -4, gerginlikCezasi = 12,
            dogmaMesaji = "{yer}nda gol sesi var!",
            kacmaMesaji = "{yer}ndaki maç sesi bütün katı uyandırdı.",
            aciklamalar = new[] { "Üç kişi koridorda telefondan maç izliyor, biri forma giymiş.", "Koridorda tabureye kurulmuş bir tablet, etrafı çekirdek kabuğu." },
            beyanlar = new[] { "Abi son beş dakika, uzatmaya gitti!", "Derbi bu abi, sen de izle istersen.", "Ses kapalıydı abi, biz kendi kendimize bağırıyorduk." }
        };
        bilgiler[(int)OlayTuru.Duvar] = new OlayBilgisi
        {
            ilkGece = 1, agirlik = 3, sure = 1, mudurCezasi = -8, gerginlikCezasi = 0,
            dogmaMesaji = "Bahçe duvarında hareket var. Biri atlıyor!",
            kacmaMesaji = "Duvardan atlayan biri gözünden kaçıp içeri sızdı.",
            aciklamalar = new[] { "Duvardan yeni atlamış, elinde kokoreç poşeti.", "Pantolonu duvardaki çiviye takılmış, paçası yırtık." },
            beyanlar = new[] { "Kapı kapanmıştı ama dilekçe yazacaktım abi.", "Ben spor yapıyordum abi, parkur.", "Abi otobüs kaçtı, valla son otobüstü." }
        };
        bilgiler[(int)OlayTuru.Misafir] = new OlayBilgisi
        {
            ilkGece = 2, agirlik = 2, sure = 36, mudurCezasi = -9, gerginlikCezasi = 0,
            dogmaMesaji = "Turnikede iki kişi aynı anda geçmeye çalışıyor.",
            kacmaMesaji = "Kaçak misafir içeri girdi. Sabah sayımında fazlalık çıkacak.",
            aciklamalar = new[] { "Biri kartını okutmuş, arkasından bir arkadaşını itiyor.", "Kartsız biri turnikenin altından geçmeye çalışıyor." },
            beyanlar = new[] { "Kuzenim abi, kuzenim! Bir gece kalacak.", "Kartı odada kaldı abi, aynı odadayız.", "Abi o yeni kayıt, sisteme daha işlenmedi." }
        };
        bilgiler[(int)OlayTuru.Sigara] = new OlayBilgisi
        {
            ilkGece = 3, agirlik = 2, sure = 44, mudurCezasi = -10, gerginlikCezasi = 10,
            dogmaMesaji = "Çatı kapısı açık kalmış, yukarıda duman var.",
            kacmaMesaji = "Çatıdaki duman dedektörü öttü, bütün yurt bahçeye indi!",
            aciklamalar = new[] { "İki kişi çatı kenarında sigara içip şehri izliyor.", "Çatıda iki kişi sigara içerken telefonla dertleşiyor." },
            beyanlar = new[] { "Abi astronomi kulübüyüz, yıldız gözlemi.", "Hava almaya çıktık abi, o sigara değil buhar.", "Ayrıldık abi… beş dakika ver." }
        };
        bilgiler[(int)OlayTuru.Camasir] = new OlayBilgisi
        {
            ilkGece = 4, agirlik = 2, sure = 34, mudurCezasi = -4, gerginlikCezasi = 12,
            dogmaMesaji = "Çamaşırhaneden bağırış geliyor.",
            kacmaMesaji = "Çamaşırhanede kavga çıktı, bir makinenin kapağı kırıldı.",
            aciklamalar = new[] { "Biri başkasının çamaşırlarını makineden çıkarıp yere boşaltmış.", "İki kişi tek çalışan kurutma makinesi için kapışıyor." },
            beyanlar = new[] { "Dört saattir bekliyor bunlar, ben de yıkanacağım!", "Sıra bendeydi abi, listeye yazdım.", "Benim çamaşır sandım abi, hepsi gri." }
        };
    }
}
