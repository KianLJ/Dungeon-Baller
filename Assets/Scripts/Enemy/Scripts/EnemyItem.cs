using UnityEngine;

[CreateAssetMenu(fileName = "EnemyItem", menuName = "EnemyItems/EnemyItem")]

public class EnemyItem : ScriptableObject
{
    public GameObject prefab;
    public int spawnChance;
}
