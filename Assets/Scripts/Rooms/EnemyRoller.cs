using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;
public class EnemyRoller : MonoBehaviour
{
    [SerializeField] private List<EnemyItem> enemies;
    [SerializeField] int totalWeight;

    private void Start()
    {
        foreach (EnemyItem enemy in enemies)
        {
            totalWeight += enemy.spawnChance;
        }
    }

    public GameObject RollEnemy()
    {
        int randomChance = Random.Range(0, totalWeight);

        foreach (var enemy in enemies)
        {
            if (randomChance < enemy.spawnChance)
            {
                return enemy.prefab;
            }
            else
            {
                randomChance -= enemy.spawnChance;
            }
        }
        return null;
    }

}
