using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeteorSpawner : MonoBehaviour
{
    [SerializeField] private GameObject meteorPrefab;

    [SerializeField] private float spawnInterval = 2f;

    [SerializeField] private float minX = -8f;
    [SerializeField] private float maxX = 8f;

    [SerializeField] private float spawnY = 5f;

    private float timer;

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            timer = 0f;

            float randomX = Random.Range(minX, maxX);

            Instantiate(
                meteorPrefab,
                new Vector2(randomX, spawnY),
                Quaternion.identity);
        }
    }
}