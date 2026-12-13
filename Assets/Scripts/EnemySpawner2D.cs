using UnityEngine;

public class EnemySpawner2D : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private float spawnInterval = 2f;
    [SerializeField] private float spawnY = 9f;
    [SerializeField] private float minX = -2.2f;
    [SerializeField] private float maxX = 2.2f;

    private float nextSpawnTime;

    private void Update()
    {
        if (enemyPrefab == null) return;

        if (Time.time >= nextSpawnTime)
        {
            float randomX = Random.Range(minX, maxX);
            Vector3 spawnPos = new Vector3(randomX, spawnY, 0f);
            Instantiate(enemyPrefab, spawnPos, Quaternion.identity);

            nextSpawnTime = Time.time + spawnInterval;
        }
    }
}