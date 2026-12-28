using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    public GameObject[] prefabs; // Prefab objelerinizi bu diziye sürükleyin.
    public Vector3 startPosition; // Baþlangýç konumu
    public int numberOfObjects = 10; // Oluþturulacak obje sayýsý
    public float spacing = 20f; // Objeler arasýndaki uzaklýk

    private void Start()
    {
        GenerateLevel();
    }

    void GenerateLevel()
    {
        Vector3 spawnPosition = startPosition;

        spawnPosition.y = -6f;
        for (int i = 0; i < numberOfObjects; i++)
        {
            int randomIndex = Random.Range(0, prefabs.Length); // Rastgele bir prefab seç
            GameObject prefab = prefabs[randomIndex];

            // Prefab'ýn boyutlarýný al
            Vector3 prefabSize = prefab.GetComponentInChildren<Renderer>().bounds.size;

            // Bir sonraki obje için spawn konumunu hesapla
            spawnPosition.x += prefabSize.x + spacing;

            // Prefab'ý oluþtur
            GameObject spawnedObject = Instantiate(prefab, spawnPosition, Quaternion.identity);



            //// Prefab'ýn boyutunu dikkate alarak bir sonraki spawn konumunu güncelle
            //spawnPosition.x += prefabSize.x;
        }
    }
}