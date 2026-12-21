using System.Collections.Generic;
using UnityEngine;

public class GorevYoneticisi : MonoBehaviour
{
    public static GorevYoneticisi Instance;

    public static readonly Color Mavi = new Color(0.37f, 0.78f, 1f);

    public Anahtar anahtar;
    public Transform[] anahtarNoktalari;
    public GorevNoktasi[] kontrolNoktalari;
    public GorevNoktasi imzaDefteri;
    public SpriteRenderer hedefIsareti;
    public float etkilesimMesafesi = 1.6f;

    List<GorevNoktasi> zincir = new List<GorevNoktasi>();
    int adim;

    public int ToplamAdim => zincir.Count + 1;
    public bool Tamamlandi => adim >= ToplamAdim;

    void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        bool goster = OyunYoneticisi.Instance.durum == OyunYoneticisi.Durum.Oynaniyor && !Tamamlandi;
        hedefIsareti.enabled = goster;
        if (goster)
            hedefIsareti.transform.position = HedefKonumu() + Vector3.up * (1.2f + Mathf.Sin(Time.time * 4f) * 0.12f);
    }

    public void GeceyiHazirla(int gece)
    {
        adim = 0;
        zincir.Clear();

        anahtar.transform.position = anahtarNoktalari[Random.Range(0, anahtarNoktalari.Length)].position;
        anahtar.gameObject.SetActive(true);

        int noktaSayisi = 2;
        if (gece >= 4) noktaSayisi = 3;

        List<GorevNoktasi> havuz = new List<GorevNoktasi>(kontrolNoktalari);
        for (int i = 0; i < noktaSayisi; i++)
        {
            int secilen = Random.Range(0, havuz.Count);
            zincir.Add(havuz[secilen]);
            havuz.RemoveAt(secilen);
        }
        zincir.Add(imzaDefteri);
    }

    public Vector3 HedefKonumu()
    {
        if (adim == 0) return anahtar.transform.position;
        return zincir[adim - 1].transform.position;
    }

    public string GorevYazisi()
    {
        if (Tamamlandi) return "Gece turu tamamlandı";
        if (adim == 0) return "Anahtar destesini bul";
        return zincir[adim - 1].gorevYazisi;
    }

    public string HudYazisi()
    {
        if (Tamamlandi) return "Gece turu tamamlandı";
        return "Görev " + (adim + 1) + "/" + ToplamAdim + ": " + GorevYazisi();
    }

    public void AnahtarAlindi()
    {
        SesYoneticisi.Cal(SesYoneticisi.Instance.anahtar);
        AdimiBitir("Anahtar destesi cebinde.");
    }

    public GorevNoktasi YakindakiNokta(Vector3 konum)
    {
        foreach (GorevNoktasi nokta in zincir)
        {
            if (Vector2.Distance(konum, nokta.transform.position) < etkilesimMesafesi)
                return nokta;
        }
        return null;
    }

    public void NoktayiKullan(GorevNoktasi nokta)
    {
        int sira = zincir.IndexOf(nokta) + 1;

        if (adim == 0)
        {
            ArayuzYoneticisi.Instance.Mesaj("Anahtarın yok. Önce anahtar destesini bul.", ArayuzYoneticisi.Kirmizi);
            SesYoneticisi.Cal(SesYoneticisi.Instance.basarisiz);
        }
        else if (sira > adim)
        {
            ArayuzYoneticisi.Instance.Mesaj("Sırayla git. Şu an: " + GorevYazisi(), ArayuzYoneticisi.Sari);
            SesYoneticisi.Cal(SesYoneticisi.Instance.basarisiz);
        }
        else if (sira < adim)
        {
            ArayuzYoneticisi.Instance.Mesaj("Burası zaten tamam.", ArayuzYoneticisi.Gri);
        }
        else
        {
            SesYoneticisi.Cal(SesYoneticisi.Instance.gorev);
            AdimiBitir(nokta.bitisMesaji);
        }
    }

    void AdimiBitir(string mesaj)
    {
        adim++;
        if (Tamamlandi)
        {
            ArayuzYoneticisi.Instance.Mesaj("Gece turu tamam, müdüre rapor gitti. Müdür +8", ArayuzYoneticisi.Yesil);
            OyunYoneticisi.Instance.DegerEkle(8, 0);
        }
        else
        {
            ArayuzYoneticisi.Instance.Mesaj(mesaj + " Sıradaki: " + GorevYazisi(), Mavi);
        }
    }
}
