using UnityEngine;
public class HealthPickup : MonoBehaviour
{
    public float healAmount = 5f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.TryGetComponent(out TopDownBallController player))
        {
            if (player.playerHealth != player.playerMaxHealth)
            {
                Debug.Log("Health Pickup!");
                player.HealHealth(healAmount);
                Destroy(gameObject);    
                

            }
        }
    }
}
