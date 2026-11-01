using UnityEngine;

public class BombSpawner : MonoBehaviour
{
    public GameObject bombPrefab;
    public float spawnInterval = 4f;
    public float spawnX = 4f;
    public float spawnY = 5f;

    void Start()
    {
        InvokeRepeating("SpawnBomb", 2f, spawnInterval);
    }

    void SpawnBomb()
    {
        float randomX = Random.Range(-spawnX, spawnX);

        Vector3 spawnPosition = new Vector3(randomX, spawnY, 0f);

        Instantiate(bombPrefab, spawnPosition, Quaternion.identity);
    }
}
