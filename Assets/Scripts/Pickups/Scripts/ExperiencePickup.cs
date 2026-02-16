using UnityEngine;

public class ExperiencePickup : MonoBehaviour
{
    [Header("Experience")]
    public float experienceAmount = 25f;
    [SerializeField] private float pickupDistance;
    [Header("Other")]
    private TopDownBallController _player;
    [SerializeField] private AudioClip experiencePickup;
    //Create the delagate signal for the experience manager
    public delegate void ExperiencePickupEvent(float experienceAmount);
    public static event ExperiencePickupEvent OnExperiencePickup;
    
    private void Awake()
    {
        _player = GameObject.FindGameObjectWithTag("Player").GetComponent<TopDownBallController>();
    }
    private void Update()
    {
        //When the player collides with the outer collider
        if (Vector2.Distance(transform.position, _player.transform.position) < pickupDistance)  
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
            AudioSource.PlayClipAtPoint(experiencePickup, Vector2.zero, 5f);
            OnExperiencePickup(experienceAmount);
            //Remove gem from game
            Destroy(gameObject);  
        }
    }
}
