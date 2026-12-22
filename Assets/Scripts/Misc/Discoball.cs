using UnityEngine;

public class Discoball : MonoBehaviour, IHittable
{
    private Flash _flash;

    private void Awake()
    {
        _flash = GetComponent<Flash>();
    }

    public void TakeHit()
    {
       _flash?.FlashObject();
    }

}
