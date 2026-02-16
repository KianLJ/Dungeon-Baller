using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class LootRoller : MonoBehaviour
{
    [SerializeField] private List<LootItem> lootItems;
    [SerializeField] int totalWeight;

    private void Start()
    {
        foreach (LootItem item in lootItems)
        {
            totalWeight += item.spawnChance;
        }
    }

    public void RollLoot()
    {
        int randomPoint = Random.Range(0, totalWeight);

        foreach (var item in lootItems)
        {
            if (randomPoint < item.spawnChance)
            {
                DropLoot(item.itemToSpawn);
            }
            else
            {
                randomPoint -= item.spawnChance;
            }
        }
    }

    public void DropLoot(GameObject lootToSpawn)
    {
        Vector3 dropPosition = new Vector3(transform.position.x + Random.Range(-2f,2f), transform.position.y + Random.Range(-2f,2f), 0f);
        Instantiate(lootToSpawn, dropPosition, Quaternion.identity);
    }
}
