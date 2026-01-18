using UnityEngine;

public class TopDownEnemy : MonoBehaviour
{
    [Header("Health Values")]
    [SerializeField] private float enemyHealth = 5f;
    [SerializeField] private float enemyMaxHealth = 5f;
    private EnemyHealthBar _healthBar;
    [Header("Attacking Values")]
    [SerializeField] private bool launching = false;
    [SerializeField] private float launchTimer = 2f;
    [SerializeField] private  float launchPower = 100f;
    private Vector2 _launchDirection;
    public float attackDamage = 1f;
    [Header("Other Values")]
    private float _timer;
    private Rigidbody2D _rb2D;
    private Transform _playerTransform;
    private Transform _hitPoint;
    [SerializeField] private ParticleSystem hitParticles;
    [SerializeField] private SpriteRenderer damageFlash;
    [SerializeField] private GameObject experienceGem;
    
    private bool _dead;

    private void Awake()
    {
        _healthBar = GetComponentInChildren<EnemyHealthBar>();
        _healthBar.UpdateEnemyHealthBar(enemyHealth, enemyMaxHealth);
        _playerTransform =  GameObject.FindGameObjectWithTag("Player").transform;
        _rb2D = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        _timer += Time.deltaTime;
        _launchDirection = Vector2.ClampMagnitude(_playerTransform.transform.position - _rb2D.transform.position, 0.1f);
        Attack();
        if (_rb2D.linearVelocity.magnitude < 3)
        {
            launching = false;
        }

    }

    private void Attack()
    {
        if (_timer > launchTimer && !_dead && !launching)
        {
            _rb2D.linearVelocity = Vector2.zero;
            _rb2D.AddForce(_launchDirection * launchPower, ForceMode2D.Impulse);
            _timer = 0f;
            launching = true;
        }
    }

    public void TakeDamage(float damage)
    {
        enemyHealth -= damage;
        _healthBar.UpdateEnemyHealthBar(enemyHealth, enemyMaxHealth);
        
        if (enemyHealth <= 0)
        {
            Death();
        }
        
    }
    private void Death()
    {
        Instantiate(experienceGem, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.TryGetComponent(out TopDownBallController player) && launching)
        {
            Instantiate(hitParticles, other.GetContact(0).point, Quaternion.identity);
            Debug.Log("Player Hit!");
            player.TakeDamage(attackDamage);
            
            //player.GetComponent<Rigidbody2D>().AddForce(Vector2.Reflect(player.GetComponent<Rigidbody2D>().linearVelocity, other.GetContact(0).point.normalized) * 2, ForceMode2D.Impulse);
        }
    }
}
