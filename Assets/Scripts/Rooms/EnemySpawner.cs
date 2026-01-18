using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemy;
    
    public bool playerInRoom = false;
    public float timer = 0f;
    
    [SerializeField] private float spawnRate = 5f;
    [SerializeField] private BoxCollider2D spawnBox;
    [SerializeField] private bool canSpawn = true;
    
    private void Update()
    {
        if (playerInRoom && canSpawn)
        {
            timer += Time.deltaTime;
            Spawn(timer);   
        }
    }

    private Vector2 GetRandomSpawnPoint(Collider2D collider)
    {
        var point = new Vector2(
            Random.Range(collider.bounds.min.x, collider.bounds.max.x),
            Random.Range(collider.bounds.min.y, collider.bounds.max.y)
        );

        return point;
    }

    public void Spawn(float timer)
    {
        if (timer > spawnRate)
        {
            Instantiate(enemy, GetRandomSpawnPoint(spawnBox), Quaternion.identity);
            this.timer = 0f;
        }
    }
}