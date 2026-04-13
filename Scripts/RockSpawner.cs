using UnityEngine;

public class RockSpawner : MonoBehaviour
{
    [Header("Prefab")]
    public GameObject rockPrefab;

    [Header("Spawn Settings")]
    public float spawnInterval = 3f;
    public float minX = -1f;
    public float maxX = 1f;

    [Header("Launch Force")]
    public float minForceY = 8f;
    public float maxForceY = 13f;
    public float maxForceX = 3f;

    private float timer;
    private bool spawning = false;
    private float lastSpawnTime = -999f; // Evita spawn doble

    void Update()
    {
        if (!spawning) return;

        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;

            // Proteccion extra: no spawnear si ya spawneo en este frame
            if (Time.time == lastSpawnTime) return;
            lastSpawnTime = Time.time;

            SpawnRock();
        }
    }

    void SpawnRock()
    {
        float randomX = Random.Range(minX, maxX);
        Vector3 spawnPos = new Vector3(randomX, transform.position.y, 0f);

        Debug.Log("Spawneando roca en: " + spawnPos +
                  " | Frame: " + Time.frameCount);

        GameObject rock = Instantiate(rockPrefab, spawnPos, Quaternion.identity);

        Rigidbody2D rb = rock.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            float forceY = Random.Range(minForceY, maxForceY);
            float forceX = Random.Range(-maxForceX, maxForceX);
            rb.AddForce(new Vector2(forceX, forceY), ForceMode2D.Impulse);
            rb.angularVelocity = Random.Range(-200f, 200f);
        }
    }

    public void StartSpawning()
    {
        spawning = true;
        timer = 0f;
        lastSpawnTime = -999f;
    }

    public void StopSpawning()
    {
        spawning = false;
    }
}