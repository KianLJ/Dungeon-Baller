using UnityEngine;
using UnityEngine.UI;

public class PlayerBars : MonoBehaviour
{
    //A reference to the mask that removes the health bar
    [SerializeField] private Image healthBar;
    public Image cooldownBar;


    public void UpdateHealthBar(float playerHealth, float playerMaxHealth)
    {
        //Update the healthbar percentage based on the max health
        healthBar.fillAmount = playerHealth / playerMaxHealth;
    }

    public void UpdateCooldownBar(float launches, float maxLaunches)
    {
        cooldownBar.fillAmount = launches / maxLaunches;
    }

    public void RefreshCooldownBar(float attackTimer)
    {
        cooldownBar.fillAmount = Mathf.Lerp(0, 1, attackTimer);
    }
}
