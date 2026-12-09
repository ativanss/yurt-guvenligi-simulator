using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SesYoneticisi : MonoBehaviour
{
    public static SesYoneticisi Instance;

    public AudioClip telsiz, yakala, damga, uyari, gozKirp, basarisiz, cay, sigorta, adim;
    public bool sessiz;

    AudioSource kaynak;

    void Awake()
    {
        Instance = this;
        kaynak = GetComponent<AudioSource>();
    }

    public static void Cal(AudioClip ses, float seviye = 1f)
    {
        if (Instance == null || ses == null || Instance.sessiz) return;
        Instance.kaynak.PlayOneShot(ses, seviye);
    }
}
