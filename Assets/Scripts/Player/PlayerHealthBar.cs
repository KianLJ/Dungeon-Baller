using System;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthBar : MonoBehaviour
{
    //A reference to the mask that removes the health bar
    [SerializeField] private Image healthBar;

    public void UpdateHealthBar(float playerHealth, float playerMaxHealth)
    {
        //Update the healthbar percentage based on the max health
        healthBar.fillAmount = playerHealth / playerMaxHealth;
    }
}
