using System.Collections;
using UnityEngine;

public class WallMove : MonoBehaviour
{
    public float moveDistance; // Kaydýrma mesafesi
    public float moveSpeed;      // Hareket hýzý

    private Vector3 initialPosition;
    private Vector3 targetPosition;
    private bool movingRight = true;
    public Vector3 direction;

    private void Start()
    {
        initialPosition = transform.position;
        targetPosition = initialPosition + direction;
    }

    private void Update()
    {
        // Obje saða doðru hareket ediyor
        if (movingRight)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);

            // Hedef konuma ulaþýldýðýnda dönüþ yapýlýyor
            if (Vector3.Distance(transform.position, targetPosition) < 0.01f)
            {
                movingRight = false;
            }
        }
        // Obje sola doðru hareket ediyor
        else
        {
            transform.position = Vector3.MoveTowards(transform.position, initialPosition, moveSpeed * Time.deltaTime);

            // Baþlangýç konuma ulaþýldýðýnda tekrar saða hareket baþlýyor
            if (Vector3.Distance(transform.position, initialPosition) < 0.01f)
            {
                movingRight = true;
            }
        }
    }
}