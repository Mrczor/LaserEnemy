using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyLaserRotate : MonoBehaviour
{

    public float rotationSpeed = 30f; // Dönüþ hýzý derece/saniye

    private bool isRotatingRight = true;

    private void Update()
    {
        // Zaman bazlý dönüþ
        float rotationAmount = rotationSpeed * Time.deltaTime;

        // Saða dönüþ
        if (isRotatingRight)
        {
            transform.Rotate(Vector3.forward, rotationAmount);
        }
        // Sola dönüþ
        else
        {
            transform.Rotate(Vector3.forward, -rotationAmount);
        }

        // Yönü deðiþtirme
        if (transform.rotation.eulerAngles.z >= 180f && isRotatingRight)
        {
            isRotatingRight = false;
        }
        else if (transform.rotation.eulerAngles.z <= 0f && !isRotatingRight)
        {
            isRotatingRight = true;
        }
    }
}






