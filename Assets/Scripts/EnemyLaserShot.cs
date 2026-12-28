using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyLaserShot : MonoBehaviour
{
    public GameObject prefabArrow;
    public float speed;
    public Vector2 direction;
    public Quaternion rotation;
    private List<GameObject> listArrow =new();
    public float time;

    // Bolum acilinca ates etmeye basla
    void OnEnable()
    {
        Invoke("ToggleLaser", 1f);
    }

    // Bolum kapaninca atesi durdur ve kalan oklari sil.
    // (Invoke, SetActive(false) yapilan objelerde de calismaya devam eder.)
    void OnDisable()
    {
        CancelInvoke("ToggleLaser");
        foreach (GameObject arrow in listArrow)
        {
            if (arrow != null)
            {
                Destroy(arrow);
            }
        }
        listArrow.Clear();
    }

    private void ToggleLaser()
    {
        GameObject arrow = Instantiate(prefabArrow,transform.position,rotation);

        
        listArrow.Add(arrow);
        // Ýþlemi tekrar etmek için bir sonraki durumu belirlemek için Invoke metoduyla bir iþlev çaðýrýyoruz.
        Invoke("ToggleLaser", time);
    }
    private void Update()
    {
        if(listArrow != null)
        {
            foreach (GameObject arrow in listArrow)
            {
                if(arrow != null)
                {
                    arrow.transform.Translate(speed * Time.deltaTime * direction);
                }
                
            }
        }

    }
}
