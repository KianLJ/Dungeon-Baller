using UnityEngine;
using UnityEngine.InputSystem;
using Vector2 = UnityEngine.Vector2;
using Vector3 = UnityEngine.Vector3;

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
    //Stops the player from repeatedly launching the ball
    private bool _launchable = true;

    #endregion

    [Header("Ball Parameters")]
    //The amoun the ball bounces off of enemies and walls
    [SerializeField] private float ballBounciness = 0.75f;
    //The rate at which the ball slows down during a launch
    [SerializeField] private float ballFriction = 10f;
    //The initial speed of the ball launch
    [SerializeField] private float ballPower = 500f;
    
    private void Awake()
    {
        _launchAction = InputSystem.actions.FindAction("Attack");
        _rb2D = GetComponent<Rigidbody2D>();
        _physMaterial2D = _rb2D.sharedMaterial;
        
        _physMaterial2D.bounciness = ballBounciness;
    }
    

    private void Update()
    {
        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Vector2 worldPosition = Camera.main.ScreenToWorldPoint(new Vector3(mousePosition.x, mousePosition.y));
        
        _launchDirection = Vector2.ClampMagnitude(worldPosition - _rb2D.position, 0.1f);

        if (_launchAction.WasPressedThisFrame() && _launchable)   
        {
            LaunchBall();   
        }

        if (_rb2D.linearVelocity.magnitude > 0.001f)
        {
            _rb2D.linearVelocity -= _rb2D.linearVelocity.normalized * (ballFriction * Time.deltaTime);
        }
        else
        {
            _launchable = true;
        }
    }

    private void LaunchBall()
    {
        _rb2D.AddForce(_launchDirection * ballPower, ForceMode2D.Impulse);
        _launchable = false;
    }
}
