using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class TutanakPaneli : MonoBehaviour
{
    public static TutanakPaneli Instance;

    public GameObject panel;
    public Text numaraYazisi, gunYazisi, yerYazisi, olayYazisi, beyanYazisi, tekrarYazisi, damgaYazisi;
    public Button tutanakButonu, uyarButonu, gozYumButonu;

    Olay olay;
    int tutanakNo;
    bool kararVerildi;

    void Awake()
    {
        Instance = this;
        panel.SetActive(false);
        tutanakButonu.onClick.AddListener(() => Sec(0));
        uyarButonu.onClick.AddListener(() => Sec(1));
        gozYumButonu.onClick.AddListener(() => Sec(2));
    }

    public void Ac(Olay yakalanan)
    {
        var oyun = OyunYoneticisi.Instance;
        olay = yakalanan;
        tutanakNo++;
        kararVerildi = false;

        numaraYazisi.text = "No " + (oyun.gece + 1) + "/" + tutanakNo.ToString("000");
        gunYazisi.text = OyunYoneticisi.Gunler[oyun.gece] + ", " + OyunYoneticisi.SaatYazisi(oyun.saat);
        yerYazisi.text = olay.yer;
        olayYazisi.text = olay.aciklama;
        beyanYazisi.text = "Öğrencinin beyanı: “" + olay.beyan + "”";
        tekrarYazisi.gameObject.SetActive(olay.tekrar);
        damgaYazisi.gameObject.SetActive(false);

        panel.SetActive(true);
        oyun.durum = OyunYoneticisi.Durum.Panel;
        ArayuzYoneticisi.Instance.IpucuYaz("");
        SesYoneticisi.Cal(SesYoneticisi.Instance.yakala);
    }

    void Update()
    {
        if (!panel.activeSelf || kararVerildi || Keyboard.current == null) return;
        if (Keyboard.current.digit1Key.wasPressedThisFrame || Keyboard.current.numpad1Key.wasPressedThisFrame) Sec(0);
        else if (Keyboard.current.digit2Key.wasPressedThisFrame || Keyboard.current.numpad2Key.wasPressedThisFrame) Sec(1);
        else if (Keyboard.current.digit3Key.wasPressedThisFrame || Keyboard.current.numpad3Key.wasPressedThisFrame) Sec(2);
    }

    public void Sec(int secim)
    {
        if (kararVerildi) return;
        kararVerildi = true;

        string[] damgalar = { "TUTANAK", "UYARILDI", "GÖRMEDİM" };
        damgaYazisi.text = damgalar[secim];
        damgaYazisi.gameObject.SetActive(true);

        if (secim == 0) SesYoneticisi.Cal(SesYoneticisi.Instance.damga);
        else if (secim == 1) SesYoneticisi.Cal(SesYoneticisi.Instance.uyari);
        else SesYoneticisi.Cal(SesYoneticisi.Instance.gozKirp);

        StartCoroutine(KarariUygula(secim));
    }

    IEnumerator KarariUygula(int secim)
    {
        float sure = 0;
        while (sure < 0.3f)
        {
            sure += Time.unscaledDeltaTime;
            damgaYazisi.transform.localScale = Vector3.one * Mathf.Lerp(1.7f, 1f, sure / 0.3f);
            yield return null;
        }
        yield return new WaitForSecondsRealtime(secim == 0 ? 0.26f : 0.14f);

        panel.SetActive(false);
        var oyun = OyunYoneticisi.Instance;
        var arayuz = ArayuzYoneticisi.Instance;
        OlayYoneticisi.Instance.Kaldir(olay);
        oyun.durum = OyunYoneticisi.Durum.Oynaniyor;

        float mudurFarki, gerginlikFarki;
        if (secim == 0)
        {
            mudurFarki = olay.tur == OlayTuru.Sigara ? 11 : 8;
            gerginlikFarki = 7;
            oyun.tutanak++;
            arayuz.Mesaj(olay.yer + ": tutanak tutuldu. Müdür memnun, öğrenciler surat astı.", ArayuzYoneticisi.Yesil);
        }
        else if (secim == 1)
        {
            mudurFarki = 2;
            gerginlikFarki = 1;
            oyun.uyari++;
            arayuz.Mesaj(olay.yer + ": sözlü uyarı verildi.", ArayuzYoneticisi.Gri);
            if (Random.value < 0.45f)
                OlayYoneticisi.Instance.TekrarPlanla(olay.tur, olay.oda);
        }
        else
        {
            mudurFarki = olay.tur == OlayTuru.Misafir ? -5 : -3;
            gerginlikFarki = -7;
            oyun.gozYum++;

            string ikram = "bir simit";
            int enerji = 22;
            if (olay.tur == OlayTuru.Tost) { ikram = "yarım kaşarlı tost"; enerji = 28; }
            else if (Random.value < 0.5f) { ikram = "bir bardak çay"; enerji = 18; }
            oyun.uyaniklik = Mathf.Min(100, oyun.uyaniklik + enerji);
            arayuz.Mesaj("Görmezden geldin. Sana " + ikram + " ikram ettiler. Uyanıklık +" + enerji, ArayuzYoneticisi.Gri);

            if (Random.value < 0.3f)
                OlayYoneticisi.Instance.MudurDuyduPlanla();
        }
        oyun.DegerEkle(mudurFarki, gerginlikFarki);
    }
}
