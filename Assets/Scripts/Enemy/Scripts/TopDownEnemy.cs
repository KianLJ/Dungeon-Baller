using System.Collections.Generic;
using UnityEngine;

public class TopDownEnemy : MonoBehaviour
{
    #region  Inital Variables
    private float _timer;
    private Vector2 _launchDirection;
    private Rigidbody2D _rb2D;
    private Transform _playerTransform;
    private Transform _hitPoint;
    private bool _dead;
    private EnemyHealthBar _healthBar;
    #endregion
    
    [Header("Health Values")]
    [SerializeField] private float enemyHealth = 5f;
    [SerializeField] private float enemyMaxHealth = 5f;
    [Header("Attacking Values")]
    [SerializeField] private bool launching = false;
    private float _launchTimer;
    [SerializeField] private  float launchPower = 100f;
    [SerializeField] private float knockBack = 100f;
    public float attackDamage = 1f;
    [SerializeField] private float minimumAttackSpeed;
    [SerializeField] private float maximumAttackSpeed;

    [Header("Other Values")] 
    [SerializeField] private ParticleSystem hitParticles;
    [SerializeField] private LootRoller lootRoller;
    //Delagate for the waveManager
    public delegate void OnDeathEvent();
    public static event OnDeathEvent OnDeath;
    [SerializeField] private bool faceDirection = false;
    
    private void Awake()
    {
        //Setting some initial variables
        _healthBar = GetComponentInChildren<EnemyHealthBar>();
        _healthBar.UpdateEnemyHealthBar(enemyHealth, enemyMaxHealth);
        _playerTransform =  GameObject.FindGameObjectWithTag("Player").transform;
        _rb2D = GetComponent<Rigidbody2D>();

        _launchTimer = Random.Range(minimumAttackSpeed, maximumAttackSpeed);
    }

    private void Update()
    {
        //Start increasing attack timer
        _timer += Time.deltaTime;
        //Find the launch direction of the player
        _launchDirection = Vector2.ClampMagnitude(_playerTransform.transform.position - _rb2D.transform.position, 0.1f);
        //Attempt to attack
        Attack();
        //Once slowed down enough, stop trying to deal damage
        if (_rb2D.linearVelocity.magnitude < 2f)
        {
            launching = false;
        }

    }

    private void Attack()
    {
        //If the timer has progressed enough, ATTACK!!!
        if (_timer > _launchTimer && !_dead && !launching)
        {
            //Zero out the velocity before attacking
            _rb2D.linearVelocity = Vector2.zero;
            //Launch in the direction of the player
            _rb2D.AddForce(_launchDirection * launchPower, ForceMode2D.Impulse);
            //Reset the timer and do damage
            _timer = 0f;
            launching = true;
        }

        if (faceDirection && _rb2D.linearVelocity != Vector2.zero)
        {
            float angle = Mathf.Atan2(_rb2D.linearVelocity.x, _rb2D.linearVelocity.y) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        }
    }

    public void TakeDamage(float damage)
    {
        //On hit by the player take damage
        enemyHealth -= damage;
        //Update the body to match
        _healthBar.UpdateEnemyHealthBar(enemyHealth, enemyMaxHealth);
        //If health is reduced enough, DIE!
        if (enemyHealth <= 0)
        {
            Death();
        }
        
    }
    private void Death()
    {
        //Spawn loot on death
        lootRoller.RollLoot();
        //Send out the signal to the wave manager that an enemy has died
        OnDeath();
        //Destroy the enemy from the game
        Destroy(gameObject);
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        //If the collision was with the player, deal damage to them!
        if (other.gameObject.TryGetComponent(out TopDownBallController player) && launching)
        {
            //But only if moving fast enough
            if (_rb2D.linearVelocity.magnitude > .01f)
            {
                Instantiate(hitParticles, other.GetContact(0).point, Quaternion.identity);
                //Make the player lose health!
                player.TakeDamage(attackDamage);
                player._rb2D.AddForce(_launchDirection * knockBack, ForceMode2D.Impulse);
            }
        }
    }
}
