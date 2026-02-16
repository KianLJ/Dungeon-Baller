using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class UpgradeRoller : MonoBehaviour
{
    [SerializeField] private List<Upgrade> upgrades;
    [SerializeField] private List<Upgrade> selectedUpgrades;
    
    [SerializeField] int totalWeight;

    private void Start()
    {
        foreach (var upgrade in upgrades)
        {
            totalWeight += upgrade.upgradeWeight;
        }
    }

    public Upgrade RollUpgrade()
    {
        int randomPoint = Random.Range(0, totalWeight);

        foreach (var upgrade in upgrades)
        {
            if (randomPoint < upgrade.upgradeWeight && !selectedUpgrades.Contains(upgrade))
            {
                selectedUpgrades.Add(upgrade);
                return upgrade;
            }
            else
            {
                continue;
            }
            randomPoint -= upgrade.upgradeWeight;
        }
        return null;
    }

    public void ResetSelected()
    {
        selectedUpgrades.Clear();
    }
}
