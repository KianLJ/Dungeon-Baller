using UnityEngine;
using Slider = UnityEngine.UI.Slider;

public class ExperienceManager : MonoBehaviour
{
    [Header("Player Level")]
    //PLayers current level
    public int playerLevel = 1;
    public float experience;
    //The experience amount the player needs to reach
    public float targetExpToLvlUp;
    [SerializeField] private float baseExpToLvlUp = 100.0f;
    //The rate at which leveling up becomes harder
    [SerializeField] private float expMultiplier = 1.5f;
    [Header("Other")]
    [SerializeField] private UpgradeManager upgradeManager;
    [SerializeField] private Slider slider;

    private void Awake()
    {
        targetExpToLvlUp = baseExpToLvlUp * expMultiplier;
        ExperiencePickup.OnExperiencePickup += GainExperience;
    }
    
    private void OnDisable()
    {
        //Connect to the delegate
        ExperiencePickup.OnExperiencePickup -= GainExperience;
    }

    public void GainExperience(float expToGain)
    {
        //When the player picks up an experience gem, increase the experience amount
        experience += expToGain;
        //Update the slider to match
        slider.value = experience / targetExpToLvlUp;
        //If enough experience is gained, Level up!
        if (experience >= targetExpToLvlUp)
        {
            LevelUp();
        }
    }

    private void LevelUp()
    {
        //Increment the players level
        playerLevel++;
        //Reset the experience bar
        experience -= targetExpToLvlUp;
        //Increase the amount of experience needed for the next level
        targetExpToLvlUp = Mathf.RoundToInt(targetExpToLvlUp * expMultiplier);
        //Update the slider to match
        slider.value = experience / targetExpToLvlUp;
        
        //Activate the upgrade screen
        upgradeManager.RevealUpgrades();
    }
}
