using UnityEngine;

public class Caydanlik : MonoBehaviour
{
    public void Kullan(BekciKontrol bekci)
    {
        if (OyunYoneticisi.Instance.uyaniklik > 92)
        {
            ArayuzYoneticisi.Instance.Mesaj("Daha çay içecek kadar uykun yok.", ArayuzYoneticisi.Gri);
            return;
        }
        bekci.CayIcmeyeBasla();
    }
}
