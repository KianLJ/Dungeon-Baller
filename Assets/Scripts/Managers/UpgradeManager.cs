using System.Collections.Generic;
using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class UpgradeManager : MonoBehaviour
{
    [SerializeField] private GameObject canvas;
    [SerializeField] private TopDownBallController player;
    [Header("Upgrades")] 
    [SerializeField] private List<Upgrade> upgrades;
    [SerializeField] private List<Upgrade> selectedUpgrades;
    [Header("Buttons")] 
    [SerializeField] private List<UpgradeSlot> upgradeSlots;
    [Header("Sounds")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip levelUpSound;
    [SerializeField] private AudioClip upgradeSound;

    private void Awake()
    {
        //Hide the upgrade menu at the beginning of the game
        canvas.SetActive(false);
    }

    private void SelectUpgrades()
    {
        //For each button on the screen
        foreach (var slot in upgradeSlots)
        {
            //Pick a random selected upgrades  
            Upgrade selectedUpgrade = upgrades[Random.Range(0, upgrades.Count)];
            //Add it to the selected list
            selectedUpgrades.Add(selectedUpgrade);
            //Apply the data to the cards on the screen
            slot.RevealData(selectedUpgrade.upgradeName, selectedUpgrade.upgradeDescription, selectedUpgrade.upgradeIcon, selectedUpgrade.ID);
            //Remove the chosen upgrade from the upgrade pool
            upgrades.Remove(selectedUpgrade);
        }
    }

    public void RevealUpgrades()
    {
        if (!player.dead)
        {
            AudioSource.PlayClipAtPoint(levelUpSound, Vector2.zero, 5f);
            player.launchAction.Disable();
            //Reveal the upgrades
            canvas.SetActive(true);
            //Pause the game
            Time.timeScale = 0.01f;
            SelectUpgrades();
            StartCoroutine(WaitToInteract());
        }
    }

    public void ChooseUpgrade(UpgradeSlot upgradeSlot)
    {
            //Once upgrade is chosen, hide the menu
            canvas.SetActive(false);
            //Resume the game
            Time.timeScale = 1;
            //Apply the chosen upgrade to the player
            player.Upgrade(upgradeSlot.upgradeID);
            //Add back the chosen upgrades to the upgrade pool
            foreach (var upgrade in selectedUpgrades)
            {
                upgrades.Add(upgrade);
            }
            //Clear the selected upgrades list
            selectedUpgrades.Clear();
            //Add a little health back to the player
            player.HealHealth(Mathf.CeilToInt(player.playerMaxHealth * 0.25f));
            //Re-enable player input
            player.launchAction.Enable();
            //Deactivate each button again
            foreach (var slot in upgradeSlots)
            {
                slot.GetComponent<Button>().interactable = false;
            }
            AudioSource.PlayClipAtPoint(upgradeSound, Vector2.zero, 5f);
    }

    private IEnumerator WaitToInteract()
    {
        //Wait 2 Seconds then make the UI interactable so the player doesnt accidentally select an upgrade too early
        yield return new WaitForSeconds(0.007f);
        foreach (var slot in upgradeSlots)
        {
            slot.GetComponent<Button>().interactable = true;
        }
    }
}
