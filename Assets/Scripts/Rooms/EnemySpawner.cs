using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class EnemySpawner : MonoBehaviour
{
    [Header("Room Info")]
    public bool playerInRoom = false;
    public float timer;
    //The rate at which enemies will appear
    public float spawnRate = 5f;
    //The amount of enemies to spawn each rate tick
    public int spawnAmount = 1;
    //How many enemies are currently alive in the game
    public int activeEnemeies;
    //The max amount of enemies possible in the game
    public int maxEnemies;
    [Header("Other")]    
    public GameObject enemy;

    [SerializeField] private EnemyRoller enemyRoller;

    [SerializeField] private GameObject healthItem;
    [SerializeField] private BoxCollider2D spawnBox;
    [SerializeField] private bool canSpawn = true;
    
    private void OnEnable()
    {
        //Pairing the function with the signal from the enemies
        TopDownEnemy.OnDeath += EnemyDeath;
    }
    private void Update()
    {
        //If the player is detected, start spawning enemies
        if (playerInRoom && canSpawn)
        {
            timer += Time.deltaTime;
            Spawn(timer);   
        }
    }
    
    //A custom function for finding a random point within the box collider
    private Vector2 GetRandomSpawnPoint(Collider2D collider)
    {
        var point = new Vector2(
            Random.Range(collider.bounds.min.x, collider.bounds.max.x),
            Random.Range(collider.bounds.min.y, collider.bounds.max.y)
        );

        return point;
    }
    
    //Instantiates the desired number of enemies at random points
    public void Spawn(float timer)
    {
        if (timer > spawnRate)
        {
            for (int i = 0; i < spawnAmount; i++)
            {
                
                if (activeEnemeies < maxEnemies)
                {
                    //Instantiate the rolled enemy
                    Instantiate(enemyRoller.RollEnemy(), GetRandomSpawnPoint(spawnBox), Quaternion.identity);
                    //Lets the wave manager know how many enemies are in the game
                    activeEnemeies += 1;
                }
            }
            this.timer = 0f;  
        }
    }

    public void SpawnHealthItem()
    {
        Instantiate(healthItem, GetRandomSpawnPoint(spawnBox), Quaternion.identity);
    }

    public void EnemyDeath()
    {
        activeEnemeies -= 1;
    }
}