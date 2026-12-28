using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LasersNormal : MonoBehaviour
{
    private bool isActive = false;
    public float time;
    public float startTime;
    private void Start()
    {
        // Ýlk durumu belirlemek için Invoke metoduyla bir iþlev çaðýrýyoruz.
        Invoke("ToggleLaser", startTime);
    }

    private void ToggleLaser()
    {
        isActive = !isActive; // Durumu tersine çeviriyoruz (açýksa kapat, kapalýysa aç).
        gameObject.SetActive(isActive);

        // Ýþlemi tekrar etmek için bir sonraki durumu belirlemek için Invoke metoduyla bir iþlev çaðýrýyoruz.
        Invoke("ToggleLaser", time);
    }
}
