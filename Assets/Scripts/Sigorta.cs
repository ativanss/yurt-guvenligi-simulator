using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Sigorta : MonoBehaviour
{
    public Light2D[] aKoridoruIsiklari;
    public Light2D[] bKoridoruIsiklari;
    public SpriteRenderer uyariLambasi;

    bool aAtik, bAtik;

    public bool Atik => aAtik || bAtik;

    void Update()
    {
        uyariLambasi.enabled = Atik && Mathf.Repeat(Time.time, 0.5f) < 0.25f;
    }

    public void SigortaAt(string koridor)
    {
        if (koridor == "A")
        {
            aAtik = true;
            IsiklariAyarla(aKoridoruIsiklari, false);
        }
        else
        {
            bAtik = true;
            IsiklariAyarla(bKoridoruIsiklari, false);
        }
    }

    public void Kullan()
    {
        Duzelt(true);
    }

    public void Duzelt(bool mesajVer)
    {
        if (mesajVer && Atik)
        {
            ArayuzYoneticisi.Instance.Mesaj("Sigortayı kaldırdın. Koridorlar yine aydınlık.", ArayuzYoneticisi.Yesil);
            SesYoneticisi.Cal(SesYoneticisi.Instance.yakala);
        }
        aAtik = false;
        bAtik = false;
        IsiklariAyarla(aKoridoruIsiklari, true);
        IsiklariAyarla(bKoridoruIsiklari, true);
    }

    void IsiklariAyarla(Light2D[] isiklar, bool acik)
    {
        foreach (Light2D isik in isiklar)
            isik.enabled = acik;
    }
}
