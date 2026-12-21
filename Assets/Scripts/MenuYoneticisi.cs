using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuYoneticisi : MonoBehaviour
{
    public Text baslik, metin;
    public Button buton1, buton2, cikisButonu;
    public Text buton1Yazi, buton2Yazi;

    void Start()
    {
        baslik.text = "Yurt Güvenliği Simulator";
        metin.text = "Saat 22:00. Fenerini al, kulübeden çık. Tost makineleri, duvardan atlayanlar, " +
                     "çatıda sigara içenler, turnikeden sızan misafirler… Yedi gece boyunca müdürü " +
                     "memnun et ama öğrencileri de küstürme.\n\n" +
                     "Her gece bir <b>kontrol turu</b> var: anahtarı bul, noktaları sırayla kontrol et, deftere imza at. " +
                     "Müdür koridorlarda devriye gezer, bahçede Karabaş dolaşır.\n\n" +
                     "<b>Müdür</b> sıfıra inerse kovulursun. <b>Gerginlik</b> dolarsa toplu dilekçe gelir. " +
                     "<b>Uyanıklık</b> biterse uyuyakalırsın.";

        cikisButonu.onClick.AddListener(Cikis);

        if (PlayerPrefs.HasKey("kayitGece"))
        {
            buton1Yazi.text = "Devam et: " + OyunYoneticisi.Gunler[PlayerPrefs.GetInt("kayitGece")] + " gecesi";
            buton1.onClick.AddListener(DevamEt);
            buton2Yazi.text = "Yeni hafta";
            buton2.onClick.AddListener(YeniOyun);
            buton2.gameObject.SetActive(true);
        }
        else
        {
            buton1Yazi.text = "Vardiyaya başla";
            buton1.onClick.AddListener(YeniOyun);
            buton2.gameObject.SetActive(false);
        }

        EventSystem.current.SetSelectedGameObject(buton1.gameObject);
    }

    void YeniOyun()
    {
        OyunYoneticisi.devamEdilecek = false;
        SceneManager.LoadScene("Yurt");
    }

    void DevamEt()
    {
        OyunYoneticisi.devamEdilecek = true;
        SceneManager.LoadScene("Yurt");
    }

    void Cikis()
    {
        Application.Quit();
    }
}
