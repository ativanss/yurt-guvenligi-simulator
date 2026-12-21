using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Sepet : MonoBehaviour
{
    Rigidbody2D rb;
    Vector3 ilkKonum;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        ilkKonum = transform.position;
    }

    void OnCollisionEnter2D(Collision2D carpisma)
    {
        if (carpisma.relativeVelocity.magnitude > 3.5f)
            SesYoneticisi.Cal(SesYoneticisi.Instance.carpma, 0.5f);
    }

    public void Sifirla()
    {
        rb.position = ilkKonum;
        transform.position = ilkKonum;
        rb.linearVelocity = Vector2.zero;
    }
}
