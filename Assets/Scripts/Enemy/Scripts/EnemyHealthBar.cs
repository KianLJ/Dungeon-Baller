using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthBar : MonoBehaviour
{
    //A reference to the mask that removes the health bar
    [SerializeField] private Image healthBar;

    public void UpdateEnemyHealthBar(float enemyHealth, float enemyMaxHealth)
    {
        //Set the health bar fill percentage compared to the max health
        healthBar.fillAmount = enemyHealth / enemyMaxHealth;
    }
}
