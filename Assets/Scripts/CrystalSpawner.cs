using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CrystalSpawner : MonoBehaviour
{
    [SerializeField] private GameObject crystalPrefab;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private float spawnInterval = 3f;
    [SerializeField] private int maxCrystalsOnScene = 8;

    private float timer;

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnCrystal();
        }
    }

    private void SpawnCrystal()
    {
        int currentCrystals = GameObject.FindGameObjectsWithTag("Crystal").Length;

        if (currentCrystals >= maxCrystalsOnScene)
            return;

        Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];

        Instantiate(crystalPrefab, spawnPoint.position, Quaternion.identity);
    }
}