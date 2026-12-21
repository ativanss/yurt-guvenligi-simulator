using UnityEngine;

public class MenuKamera : MonoBehaviour
{
    public Vector3 merkez = new Vector3(37, 10, -10);

    void Update()
    {
        float x = merkez.x + Mathf.Sin(Time.time * 0.15f) * 7.5f;
        float y = merkez.y + Mathf.Cos(Time.time * 0.11f) * 3f;
        transform.position = new Vector3(x, y, -10);
    }
}
