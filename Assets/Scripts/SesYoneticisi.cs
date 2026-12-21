using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SesYoneticisi : MonoBehaviour
{
    public static SesYoneticisi Instance;

    public AudioClip telsiz, yakala, damga, uyari, gozKirp, basarisiz, cay, sigorta, adim;
    public AudioClip anahtar, cam, carpma, havlama, gorev;
    public AudioSource muzikKaynagi;
    public bool sessiz;

    AudioSource kaynak;

    void Awake()
    {
        Instance = this;
        kaynak = GetComponent<AudioSource>();
    }

    void Start()
    {
        muzikKaynagi.loop = true;
        muzikKaynagi.Play();
    }

    void Update()
    {
        muzikKaynagi.mute = sessiz;
    }

    public static void Cal(AudioClip ses, float seviye = 1f)
    {
        if (Instance == null || ses == null || Instance.sessiz) return;
        Instance.kaynak.PlayOneShot(ses, seviye);
    }
}
