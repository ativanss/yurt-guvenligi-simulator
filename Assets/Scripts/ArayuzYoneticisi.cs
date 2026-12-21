using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ArayuzYoneticisi : MonoBehaviour
{
    public static ArayuzYoneticisi Instance;

    public static readonly Color Sari = new Color(1f, 0.82f, 0.25f);
    public static readonly Color Kirmizi = new Color(0.85f, 0.19f, 0.17f);
    public static readonly Color Yesil = new Color(0.44f, 0.81f, 0.5f);
    public static readonly Color Gri = new Color(0.56f, 0.72f, 0.66f);

    [Header("Üst bilgi")]
    public GameObject hud;
    public Text gunYazisi, saatYazisi, geceYazisi, konumYazisi, gorevYazisi;
    public Image mudurCubugu, gerginlikCubugu, uyaniklikCubugu;

    [Header("Telsiz mesajları (eskiden yeniye)")]
    public Text[] mesajYazilari;
    public Image[] mesajSeritleri;

    [Header("Alt")]
    public GameObject ipucuKutusu;
    public Text ipucuYazisi;
    public CanvasGroup uykuKarartmasi;

    [Header("Ekran (menü, rapor...)")]
    public GameObject ekran;
    public Text ekranBaslik, ekranMetin;
    public Button buton1, buton2;
    public Text buton1Yazi, buton2Yazi;

    [Header("Ekran dışı olay okları")]
    public Image[] oklar;
    public Image gorevOku;

    public BekciKontrol bekci;

    float[] mesajZamanlari;
    float uykuHedef;
    Color mudurRengi, gerginlikRengi;

    void Awake()
    {
        Instance = this;
        mesajZamanlari = new float[mesajYazilari.Length];
        mudurRengi = mudurCubugu.color;
        gerginlikRengi = gerginlikCubugu.color;
        KayitTemizle();
    }

    void Update()
    {
        var oyun = OyunYoneticisi.Instance;

        uykuKarartmasi.alpha = Mathf.MoveTowards(uykuKarartmasi.alpha, uykuHedef, Time.deltaTime * 1.5f);

        if (!hud.activeSelf) return;

        saatYazisi.text = OyunYoneticisi.SaatYazisi(oyun.saat);
        gunYazisi.text = OyunYoneticisi.Gunler[oyun.gece];
        geceYazisi.text = "Gece " + (oyun.gece + 1) + "/7";
        konumYazisi.text = bekci.Konum;
        gorevYazisi.text = GorevYoneticisi.Instance.HudYazisi();
        mudurCubugu.fillAmount = oyun.mudur / 100f;
        gerginlikCubugu.fillAmount = oyun.gerginlik / 100f;
        uyaniklikCubugu.fillAmount = oyun.uyaniklik / 100f;

        for (int i = 0; i < mesajYazilari.Length; i++)
        {
            bool gorunsun = mesajYazilari[i].text != "" && Time.time - mesajZamanlari[i] < 6.5f;
            mesajYazilari[i].transform.parent.gameObject.SetActive(gorunsun);
        }

        OklariGuncelle();
    }

    public void Mesaj(string metin, Color renk)
    {
        int son = mesajYazilari.Length - 1;
        for (int i = 0; i < son; i++)
        {
            mesajYazilari[i].text = mesajYazilari[i + 1].text;
            mesajSeritleri[i].color = mesajSeritleri[i + 1].color;
            mesajZamanlari[i] = mesajZamanlari[i + 1];
        }
        mesajYazilari[son].text = metin;
        mesajSeritleri[son].color = renk;
        mesajZamanlari[son] = Time.time;
    }

    public void KayitTemizle()
    {
        for (int i = 0; i < mesajYazilari.Length; i++)
        {
            mesajYazilari[i].text = "";
            mesajYazilari[i].transform.parent.gameObject.SetActive(false);
        }
    }

    public void IpucuYaz(string metin)
    {
        ipucuYazisi.text = metin;
        ipucuKutusu.SetActive(metin != "");
    }

    public void HudGoster(bool goster)
    {
        hud.SetActive(goster);
    }

    public void UykuGoster(bool goster)
    {
        uykuHedef = goster ? 1 : 0;
    }

    public void EkranGoster(string baslik, string metin, string buton1Metni, UnityAction buton1Islem,
                            string buton2Metni = null, UnityAction buton2Islem = null)
    {
        ekranBaslik.text = baslik;
        ekranMetin.text = metin;

        buton1Yazi.text = buton1Metni;
        buton1.onClick.RemoveAllListeners();
        buton1.onClick.AddListener(buton1Islem);

        buton2.gameObject.SetActive(buton2Metni != null);
        if (buton2Metni != null)
        {
            buton2Yazi.text = buton2Metni;
            buton2.onClick.RemoveAllListeners();
            buton2.onClick.AddListener(buton2Islem);
        }

        ekran.SetActive(true);
        EventSystem.current.SetSelectedGameObject(buton1.gameObject);
    }

    public void EkranGizle()
    {
        ekran.SetActive(false);
        EventSystem.current.SetSelectedGameObject(null);
    }

    public void CubukParlat(bool mudur, bool gerginlik)
    {
        if (mudur) StartCoroutine(Parlat(mudurCubugu, mudurRengi));
        if (gerginlik) StartCoroutine(Parlat(gerginlikCubugu, gerginlikRengi));
    }

    IEnumerator Parlat(Image cubuk, Color asil)
    {
        cubuk.color = Color.white;
        yield return new WaitForSeconds(0.25f);
        cubuk.color = asil;
    }

    void OklariGuncelle()
    {
        var olaylar = OlayYoneticisi.Instance.aktifOlaylar;

        for (int i = 0; i < oklar.Length; i++)
        {
            if (i >= olaylar.Count)
                oklar[i].gameObject.SetActive(false);
            else
                OkuYerlestir(oklar[i], olaylar[i].balon.transform.position, olaylar[i].balon.color);
        }

        if (GorevYoneticisi.Instance.Tamamlandi)
            gorevOku.gameObject.SetActive(false);
        else
            OkuYerlestir(gorevOku, GorevYoneticisi.Instance.HedefKonumu(), GorevYoneticisi.Mavi);
    }

    void OkuYerlestir(Image ok, Vector3 dunyaKonumu, Color renk)
    {
        Vector3 v = Camera.main.WorldToViewportPoint(dunyaKonumu);
        bool ekranda = v.x > 0.02f && v.x < 0.98f && v.y > 0.02f && v.y < 0.98f;
        ok.gameObject.SetActive(!ekranda);
        if (ekranda) return;

        Vector2 yon = new Vector2(v.x - 0.5f, v.y - 0.5f);
        Vector2 kenar = new Vector2(Mathf.Clamp(v.x, 0.04f, 0.96f), Mathf.Clamp(v.y, 0.07f, 0.8f));
        RectTransform rt = ok.rectTransform;
        rt.anchorMin = kenar;
        rt.anchorMax = kenar;
        rt.anchoredPosition = Vector2.zero;
        rt.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(yon.y, yon.x) * Mathf.Rad2Deg);
        ok.color = renk;
    }
}
