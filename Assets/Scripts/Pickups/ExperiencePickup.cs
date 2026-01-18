using System.Diagnostics.CodeAnalysis;
using UnityEngine;
using Random = UnityEngine.Random;

public class ExperiencePickup : MonoBehaviour
{
    public float experienceAmount = 25f;
    private bool _pickedUp;
    private TopDownBallController _player;
    [SerializeField] private AudioClip experiencePickup;
    
    public delegate void ExperiencePickupEvent(float experienceAmount);
    public static event ExperiencePickupEvent OnExperiencePickup;
    
    private void Update()
    {
        if (_pickedUp)
        {
            transform.position = Vector2.Lerp(transform.position, _player.transform.position, 0.01f);
            
            if (transform.position.magnitude - _player.transform.position.magnitude < .2f)
            {
                AudioSource.PlayClipAtPoint(experiencePickup, transform.position);
                OnExperiencePickup(experienceAmount);
                Destroy(gameObject);
            }
        }
        
    }

    private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.gameObject.TryGetComponent(out TopDownBallController playerHit))
            {
                _player = playerHit;
                _pickedUp = true;
            }
        }
}
