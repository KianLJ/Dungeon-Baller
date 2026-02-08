using System;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeManager : MonoBehaviour
{
    [SerializeField] private GameObject canvas;
    [Header("Upgrades")]
    [SerializeField] private Upgrade selectedUpgrade1;
    [SerializeField] private Upgrade selectedUpgrade2;
    [SerializeField] private Upgrade selectedUpgrade3;

    private void Awake()
    {
        //Hide the upgrade menu at the beginning of the game
        canvas.SetActive(false);
    }

    public void RevealUpgrades()
    {
        //Reveal the upgrades
        canvas.SetActive(true);
        //Pause the game
        Time.timeScale = 0f;
    }

    public void ChooseUpgrade()
    {
        //Once upgrade is chosen, hide the menu
        canvas.SetActive(false);
        //Resume the game
        Time.timeScale = 1;

    }
}
