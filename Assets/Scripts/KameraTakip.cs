using UnityEngine;

public class KameraTakip : MonoBehaviour
{
    public Transform hedef;
    public Vector2 enAz;
    public Vector2 enCok;

    void LateUpdate()
    {
        Vector3 konum = hedef.position + Vector3.up * 0.5f;

        konum.x = Mathf.Clamp(konum.x, enAz.x, enCok.x);
        konum.y = Mathf.Clamp(konum.y, enAz.y, enCok.y);
        konum.z = -10;
        transform.position = konum;
    }
}
