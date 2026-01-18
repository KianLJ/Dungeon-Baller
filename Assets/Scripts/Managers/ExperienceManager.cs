using UnityEngine;
using Slider = UnityEngine.UI.Slider;

public class ExperienceManager : MonoBehaviour
{
    [Header("Player Level")]
    public int playerLevel = 1;
    public float experience;
    public float targetExpToLvlUp;
    [SerializeField] private float baseExpToLvlUp = 100.0f;
    [SerializeField] private float expMultiplier = 1.5f;
    [SerializeField] private UpgradeManager upgradeManager;
    [SerializeField] private Slider slider;

    private void Awake()
    {
        targetExpToLvlUp = baseExpToLvlUp * expMultiplier;
    }

    private void OnEnable()
    {
        ExperiencePickup.OnExperiencePickup += GainExperience;
    }

    private void OnDisable()
    {
        ExperiencePickup.OnExperiencePickup -= GainExperience;
    }

    public void GainExperience(float expToGain)
    {
        experience += expToGain;
        slider.value = experience / targetExpToLvlUp;
        if (experience >= targetExpToLvlUp)
        {
            LevelUp();
        }
    }

    private void LevelUp()
    {
        playerLevel++;
        experience -= targetExpToLvlUp;
        targetExpToLvlUp = Mathf.RoundToInt(targetExpToLvlUp * expMultiplier);
        slider.value = experience / targetExpToLvlUp;
        
        upgradeManager.RevealUpgrades();
    }
}
