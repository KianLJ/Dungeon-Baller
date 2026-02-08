using System;
using System.Diagnostics.CodeAnalysis;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.PlayerLoop;
using Random = UnityEngine.Random;

public class ExperiencePickup : MonoBehaviour
{
    [Header("Experience")]
    public float experienceAmount = 25f;
    [Header("Other")]
    private bool _pickedUp;
    private TopDownBallController _player;
    [SerializeField] private AudioClip experiencePickup;
    //Create the delagate signal for the experience manager
    public delegate void ExperiencePickupEvent(float experienceAmount);
    public static event ExperiencePickupEvent OnExperiencePickup;
    
    private void Update()
    {
        //When the player collides with the outer collider
        if (_pickedUp)
        {
            //Begin moving to the players position smoothly
            transform.position = Vector2.Lerp(transform.position, _player.transform.position, 0.1f);
            //Once close enough, be picked up and make a sound
            if (_player.transform.position.normalized.x - transform.position.normalized.x < 0.01f)
            {
                AudioSource.PlayClipAtPoint(experiencePickup, transform.position);
                OnExperiencePickup(experienceAmount);
                //Remove gem from game
                Destroy(gameObject);    
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        //If player is the collision, activate the picked up function
        if (other.gameObject.TryGetComponent(out TopDownBallController playerHit))
        {
            _player = playerHit;
            _pickedUp = true;
        }
    }
}
