 using UnityEngine;
using UnityEngine.InputSystem;

public class TopDownBallController : MonoBehaviour
{
    #region Initial Variables
    //Reference to the balls physics
    public Rigidbody2D _rb2D;
    //The vector direction that the ball is being launched
    private Vector2 _launchDirection;
    //The material that will control the bounciness of the ball.
    private PhysicsMaterial2D _physMaterial2D;
    //The sprite on top of the main player sprite indicating health
    private PlayerBars _bars;
    //A Reference to the scene camera
    private Camera _camera;
    //A boolean to track when the player is dead or not
    public bool dead;
    //The audio source to play sound effects from
    private AudioSource _audioSource;
    //A float to track how long certain things may take within the player
    private float _timer;
    //Input action to launch the ball
    public InputAction launchAction;
    //Input action to quit the game
    private InputAction _quitAction;

    #endregion

    #region Editable Variables
    [Header("Player Health")]
    //Player Health Variables
    public float playerMaxHealth = 10f;
    public float playerHealth = 10f;
    private float _damageableTimer;
    [SerializeField] private bool damageable = true;
    [Header("Ball Parameters")]
    //The amount the ball bounces off of enemies and walls
    [SerializeField]
    private float ballBounciness = 1f;
    //The rate at which the ball slows down during a launch
    [SerializeField] private float ballFriction = 3f;
    //The initial speed of the ball launch
    [SerializeField] private float ballPower = 500f;
    //The damage done to enemies on contact
    [SerializeField] private float ballDamage = 1f;
    [SerializeField] private float attackTimer;
    [SerializeField] private float attackCooldown = 2f;
    [Header("Launch Options")]
    //The amount the player can continually launch the ball
    [SerializeField] private bool launching = false;
    [SerializeField] private bool empty;
    [SerializeField] private int launches = 1;
    [SerializeField] private int maxLaunches = 1;
    [Header("Audio")] [SerializeField] private AudioClip hitSound;
    [SerializeField] private AudioClip levelUpSound;
    [SerializeField] private AudioClip launchSound;
    [SerializeField] private AudioClip takeDamageSound;
    [Header("Other")] [SerializeField] private ParticleSystem hitParticles;
    [SerializeField] private ParticleSystem enemyHitParticles;
    [SerializeField] private SpriteRenderer aimLine;
    [SerializeField] private DeathScreen deathScreen;
    [SerializeField] private PhysicsMaterial2D bounceMaterial;
    #endregion

    private void Awake()
    {
        //Setting some initial variables and objects
        playerHealth = playerMaxHealth;
        _camera = Camera.main;
        launchAction = InputSystem.actions.FindAction("Attack");
        _quitAction = InputSystem.actions.FindAction("Quit");
        _rb2D = GetComponent<Rigidbody2D>();
        _physMaterial2D = _rb2D.sharedMaterial;
        _bars = GetComponentInChildren<PlayerBars>();
        _bars.UpdateHealthBar(playerHealth, playerMaxHealth);
        _audioSource = GetComponent<AudioSource>();
        launches = maxLaunches;
        //Weird delete and reapply due to weird physics material bug
        bounceMaterial.bounciness = ballBounciness;
        _rb2D.sharedMaterial = null;
        _rb2D.sharedMaterial = bounceMaterial;
        _rb2D.linearDamping = ballFriction;
    }


    private void Update()
    {
        _timer += Time.deltaTime;
        //Getting the mouse position on the screen relative to the camera
        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Vector2 worldPosition = _camera.ScreenToWorldPoint(mousePosition);

        //Calculating the launch direction of the ball based on the mouse position
        _launchDirection = Vector2.ClampMagnitude(worldPosition - _rb2D.position, 0.1f);

        //When left mouse is clicked launch the ball
        if (launchAction.WasPressedThisFrame() && launches > 0 && dead == false)
        {
            //Stalling the ball first
            _rb2D.linearVelocity = Vector2.zero;
            //Then launching itw
            LaunchBall();
        }

        if (_quitAction.WasPressedThisFrame())
        {
            Application.Quit();
        }
        
        //After Attack cooldown, reset launches
        if (launching)
        {
            attackTimer += Time.deltaTime;
            if (empty)
            {
                float coolDownTimer = attackTimer / attackCooldown;
                _bars.RefreshCooldownBar(coolDownTimer);
            }
            if (!dead && attackTimer >= attackCooldown)
            {
                //reset launches and the aim line
                launches = maxLaunches;
                aimLine.enabled = true;
                launching = false;
                empty = false;
                attackTimer = 0f;
                _bars.UpdateCooldownBar(launches, maxLaunches);
            }
        }

        if (!damageable)
        {
            //If the player has attacked, begin counting down
            _damageableTimer += Time.deltaTime;
            //Once the timer has reached the value, become damageable again
            if (_damageableTimer > 0.5f)
            {
                _damageableTimer = 0f;
                damageable = true;
            }
        }
    }

    private void LaunchBall()
    {
        //Adding the launch force to the rigid body
        _rb2D.AddForce(_launchDirection * ballPower, ForceMode2D.Impulse);
        launches -= 1;
        launching = true;
        damageable = false;
        _damageableTimer = 0f;
        attackTimer = 0f;

        _bars.UpdateCooldownBar(launches, maxLaunches);
        
        if (launches <= 0)
        {
            //If the player has used all their launches, disable the aim line
            aimLine.enabled = false;
            empty = true;
        }
        //Play launch sound
        PlaySoundRandomPitch(0.8f, 1.2f, launchSound);
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        //If the player is moving fast enough, spawn the particle effect
        if (_rb2D.linearVelocity.magnitude > 1f && !other.gameObject.CompareTag("Enemy"))
        {
            //Regular collision poofs at point of contact
            Instantiate(hitParticles, other.GetContact(0).point, Quaternion.identity);
            //Play hit sound
            PlaySoundRandomPitch(0.8f, 1.2f, hitSound);
        }

        //If an enemy is hit, damage it
        if (other.gameObject.TryGetComponent(out TopDownEnemy enemy) && launching)
        {
            if (_rb2D.linearVelocity.magnitude > 1f)
            {
                //Specific red enemy damage particles at point of contact
                Instantiate(enemyHitParticles, other.GetContact(0).point, Quaternion.identity);
                //Do damage to enemy
                enemy.TakeDamage(ballDamage);
                //Play hit sound
                PlaySoundRandomPitch(0.8f, 1.2f, hitSound);
            }
        }
    }

    public void TakeDamage(float damage)
    {
        //If the player has no health left, KILL THEM
        if (damageable && !dead)
        {
            //If they do have health, take some of it away
            playerHealth -= damage;
            playerHealth = Mathf.Clamp(playerHealth, 0f, playerMaxHealth);
            //Also update the health-bar
            _bars.UpdateHealthBar(playerHealth, playerMaxHealth);
            //Play Hurt sound
            PlaySoundRandomPitch(0.8f,1.2f, takeDamageSound);
        }
        
        if (playerHealth <= 0 && !dead)
        {
            Debug.Log("DEAD!");
            Die();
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
        _bars.UpdateHealthBar(playerHealth, playerMaxHealth);
    }
              
    //Pretty self-explanatory: Die
    private void Die()
    {
        //Upon death, activate the death screen and disable input
        launching = false;
        aimLine.enabled = false;
        dead = true;
        deathScreen.canvas.SetActive(true);
        deathScreen.SurvivedUpdate();
    }

    public void Upgrade(int upgradeID)
    {
        switch (upgradeID)
        {
            case 0:
                playerMaxHealth += 15;
                playerHealth += Mathf.CeilToInt(playerMaxHealth * 0.15f);
                break;
            case 1:
                ballDamage += 1;
                break;
            case 2:
                ballPower *= 1.15f;
                break;
            case 3:
                maxLaunches += 1;
                break;
            case 4:
                ballBounciness += .8f;
                bounceMaterial.bounciness = ballBounciness;
                _rb2D.sharedMaterial = null;
                _rb2D.sharedMaterial = bounceMaterial;
                break;
            case 5:
                ballFriction -= 0.25f;
                _rb2D.linearDamping = ballFriction;
                break;
            case 6:
                transform.localScale += new Vector3(0.25f,0.25f,0.25f);
                break;
            case 7:
                attackCooldown *= 0.8f;
                break;
        }
    }

    //A custom function for playing sounds with random pitches
    private void PlaySoundRandomPitch(float pitchMin, float pitchMax, AudioClip sound)
    {
        _audioSource.pitch = Random.Range(pitchMin, pitchMax);
        _audioSource.PlayOneShot(sound);
    }
}
