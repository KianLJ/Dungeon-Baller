 using UnityEngine;
using UnityEngine.InputSystem;

public class TopDownBallController : MonoBehaviour
{
    #region Initial Variables
    //Input action to launch the ball
    private InputAction _launchAction;
    //Reference to the balls physics
    private Rigidbody2D _rb2D;
    //The vector direction that the ball is being launched
    private Vector2 _launchDirection;
    //The material that will control the bounciness of the ball.
    private PhysicsMaterial2D _physMaterial2D;
    //The sprite on top of the main player sprite indicating health
    private PlayerHealthBar _healthBar;
    #endregion

    #region Editable Variables
    [Header("Ball Parameters")]
    //The amount the ball bounces off of enemies and walls
    [SerializeField] private float ballBounciness = 0.75f;
    //The rate at which the ball slows down during a launch
    [SerializeField] private float ballFriction = 3f;
    //The initial speed of the ball launch
    [SerializeField] private float ballPower = 500f;
    //The damage done to enemies on contact
    [SerializeField] private float ballDamage = 1f;
    [Header("Launch Options")]
    //The amount the player can continually launch the ball
    [SerializeField] private bool launching = false;
    [SerializeField] private int launches = 1;
    [SerializeField] private int maxLaunches = 1;
    [Header("Player Health")]
    //Player Health Variables
    public float playerMaxHealth = 10f;
    public float playerHealth = 10f ;
    private bool _dead;
    [Header("Audio")] 
    [SerializeField] private AudioClip hitSound;
    [SerializeField] private AudioClip levelUpSound;
    private AudioSource _audioSource;
    [Header("Other")]
    [SerializeField] private ParticleSystem hitParticles;
    [SerializeField] private ParticleSystem enemyHitParticles;
    [SerializeField] private SpriteRenderer aimLine;
    private Camera _camera;
    private float _timer;
    
    #endregion
    
    private void Awake()
    {
        //Setting some initial variables and objects
        _camera = Camera.main;
        _launchAction = InputSystem.actions.FindAction("Attack");
        _rb2D = GetComponent<Rigidbody2D>();
        _physMaterial2D = _rb2D.sharedMaterial;
        _physMaterial2D.bounciness = ballBounciness;
        _healthBar = GetComponentInChildren<PlayerHealthBar>();
        _healthBar.UpdateHealthBar(playerHealth, playerMaxHealth);
        _rb2D.linearDamping = ballFriction;
        _audioSource = GetComponent<AudioSource>();
        launches = maxLaunches;
    }
    

    private void Update()
    {
        _timer += Time.deltaTime;
        //Getting the mouse position on the screen relative to the camera
        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Vector2 worldPosition = _camera.ScreenToWorldPoint(new Vector2(mousePosition.x, mousePosition.y));
        
        //Calculating the launch direction of the ball based on the mouse position
        _launchDirection = Vector2.ClampMagnitude(worldPosition - _rb2D.position, 0.1f);
        
        //When left mouse is clicked launch the ball
        if (_launchAction.WasPressedThisFrame() && launches > 0 && _dead == false)   
        {
            //Stalling the ball first
            _rb2D.linearVelocity = Vector2.zero;
            //Then launching it
            LaunchBall();
        }
        
        //When the ball becomes slow enough reset the number of launches
        if (_rb2D.linearVelocity.magnitude < 2)
        {
            if (!_dead)
            {
                //reset launches and the aim line
                launches = maxLaunches;
                aimLine.enabled = true;
                launching = false;
            }
        }
    }
    
    private void LaunchBall()
    {
        //Adding the launch force to the rigid body
        _rb2D.AddForce(_launchDirection * ballPower, ForceMode2D.Impulse);
        launches -= 1;
        launching = true;

        if (launches <= 0)
        {
            //If the player has used all their launches, disable the aim line
            aimLine.enabled = false;
        }
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        //If the player is moving fast enough, spawn the particle effect
        if (_rb2D.linearVelocity.magnitude > 10f && !other.gameObject.CompareTag("Enemy"))
        {
            //Regular collision poofs at point of contact
            Instantiate(hitParticles, other.GetContact(0).point, Quaternion.identity);
            _audioSource.pitch = Random.Range(0.8f, 1.2f);
            _audioSource.PlayOneShot(hitSound);
        }
        //If an enemy is hit, damage it
        if (other.gameObject.TryGetComponent(out TopDownEnemy enemy) && launching)
        {
            //Specific red enemy damage particles at point of contact
            Instantiate(enemyHitParticles, other.GetContact(0).point, Quaternion.identity);   
            enemy.TakeDamage(ballDamage);
            _audioSource.pitch = Random.Range(0.8f, 1.2f);
            _audioSource.PlayOneShot(hitSound);
        }
    }

    public void TakeDamage(float damage)
    {
        //If the player has no health left, KILL THEM
        if (playerHealth <= 0)
        {
            Die();
        }
        else
        {
            //If they do have health, take some of it away
            playerHealth -= damage;
            //Also update the health-bar
            _healthBar.UpdateHealthBar(playerHealth, playerMaxHealth);
        }
    }
    
    public void HealHealth(float health)
    {
        //If the current health + the pickup is more than the players max
        if ((playerHealth + health) > playerMaxHealth)
        {
            //Just keep it at the max
            playerHealth = playerMaxHealth;
        }
        //If not add some health
        else
        {
            playerHealth += health;
        }
        //Also dont forget the health-bar
        _healthBar.UpdateHealthBar(playerHealth, playerMaxHealth);
    }
    
    //Pretty self-explanatory: Die
    private void Die()
    {
        aimLine.enabled = false;
        _dead = true;
    }
}
