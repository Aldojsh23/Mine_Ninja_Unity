using UnityEngine;

public class TestSpawn : MonoBehaviour
{
    private RockSpawner spawner; 

    void Start()
    {
        spawner = GetComponent<RockSpawner>();
        spawner.StartSpawning();
    }
}
