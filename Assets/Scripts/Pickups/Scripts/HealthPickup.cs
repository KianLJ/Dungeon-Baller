using System;
using UnityEngine;
public class HealthPickup : MonoBehaviour
{
    public float healAmount = 5f;
    [SerializeField] private float pickupDistance;
    private TopDownBallController _player;

    private void Awake()
    {
        _player = GameObject.FindGameObjectWithTag("Player").GetComponent<TopDownBallController>();
    }

    private void Update()
    {
        //When the player collides with the outer collider
        if (Vector2.Distance(transform.position, _player.transform.position) < pickupDistance && _player.playerHealth < _player.playerMaxHealth)  
        {
            //Begin moving to the players position smoothly
            transform.position = Vector2.MoveTowards(transform.position, _player.transform.position, 20f * Time.deltaTime);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        //If player is the collision, activate the picked up function
        if (other.gameObject.TryGetComponent(out TopDownBallController playerHit))
        {
            if (_player.playerHealth < _player.playerMaxHealth)
            {
                playerHit.HealHealth(healAmount);
                //Remove healPotion from game
                Destroy(gameObject); 
            }
        }
    }
}
