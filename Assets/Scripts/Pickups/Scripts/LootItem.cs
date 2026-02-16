using UnityEngine;

[CreateAssetMenu(fileName = "LootItem", menuName = "LootItems/LootItem")]

public class LootItem : ScriptableObject
{
    public GameObject itemToSpawn;
    public int spawnChance;
}
