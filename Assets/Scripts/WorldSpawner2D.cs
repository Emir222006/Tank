using UnityEngine;

public class WorldSpawner2D : MonoBehaviour
{
    [System.Serializable]
    public struct SpawnEntry
    {
        public string label;
        public GameObject prefab;
        [Range(0f, 100f)] public float weight;
    }

    [Header("Elementos a generar")]
    [SerializeField] private SpawnEntry[] spawnPool;

    [Header("Área y frecuencia de aparición")]
    [SerializeField] private float spawnInterval = 1.4f;
    [SerializeField] private float minX = -4.5f;
    [SerializeField] private float maxX = 4.5f;
    [SerializeField] private float spawnY = 6.5f;

    private float nextSpawnTime;

    private void Update()
    {
        if (spawnPool == null || spawnPool.Length == 0) return;

        if (Time.time >= nextSpawnTime)
        {
            nextSpawnTime = Time.time + spawnInterval;
            SpawnRandomElement();
        }
    }

    private void SpawnRandomElement()
    {
        float totalWeight = 0f;
        for (int i = 0; i < spawnPool.Length; i++)
        {
            if (spawnPool[i].prefab != null && spawnPool[i].weight > 0f)
            {
                totalWeight += spawnPool[i].weight;
            }
        }

        if (totalWeight <= 0f) return;

        float pick = Random.Range(0f, totalWeight);
        float cumulative = 0f;

        for (int i = 0; i < spawnPool.Length; i++)
        {
            if (spawnPool[i].prefab == null || spawnPool[i].weight <= 0f) continue;

            cumulative += spawnPool[i].weight;
            if (pick <= cumulative)
            {
                float randomX = Random.Range(minX, maxX);
                Vector3 spawnPos = new Vector3(randomX, spawnY, 0f);
                Instantiate(spawnPool[i].prefab, spawnPos, Quaternion.identity);
                break;
            }
        }
    }
}