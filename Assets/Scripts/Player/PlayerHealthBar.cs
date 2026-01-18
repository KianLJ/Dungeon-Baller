using System;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthBar : MonoBehaviour
{
    //A reference to the mask that removes the health bar
    [SerializeField] private Image healthBar;

    public void UpdateHealthBar(float playerHealth, float playerMaxHealth)
    {
        healthBar.fillAmount = playerHealth / playerMaxHealth;
    }
}
