using UnityEngine;

public class KameraTakip : MonoBehaviour
{
    public Transform hedef;
    public Vector2 enAz;
    public Vector2 enCok;
    public Vector3 menuKonumu;

    void LateUpdate()
    {
        Vector3 konum = hedef.position + Vector3.up * 0.5f;

        if (OyunYoneticisi.Instance.durum == OyunYoneticisi.Durum.Menu)
            konum = menuKonumu + new Vector3(Mathf.Sin(Time.time * 0.15f) * 7.5f, Mathf.Cos(Time.time * 0.11f) * 3f, 0);

        konum.x = Mathf.Clamp(konum.x, enAz.x, enCok.x);
        konum.y = Mathf.Clamp(konum.y, enAz.y, enCok.y);
        konum.z = -10;
        transform.position = konum;
    }
}
