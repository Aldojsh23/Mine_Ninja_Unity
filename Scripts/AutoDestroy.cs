using UnityEngine;

public class AutoDestroy : MonoBehaviour
{
    public float destroyBelowY = -8f;
    public float maxLifetime = 5f;

    private float spawnTime;
    private bool penalized = false;

    void Start()
    {
        spawnTime = Time.time;
    }

    void Update()
    {
        if (transform.position.y < destroyBelowY)
        {
            ApplyPenalty();
            Destroy(gameObject);
            return;
        }

        if (Time.time - spawnTime > maxLifetime)
        {
            ApplyPenalty();
            Destroy(gameObject);
        }
    }

    void ApplyPenalty()
    {
        // Solo penaliza una vez y solo si la roca no fue destruida por golpes
        if (penalized) return;
        penalized = true;

        Rock rock = GetComponent<Rock>();
        if (rock != null && !rock.IsDestroyed)
        {
            if (GameManager.Instance != null)
                GameManager.Instance.LoseLife();
        }
    }
}