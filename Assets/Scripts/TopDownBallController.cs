using System;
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

    #endregion

    [Header("Ball Parameters")]
    //The speed at which the ball launches
    [SerializeField]
    private float ballSpeed = 10f;
    [SerializeField]
    private float ballMaxSpeed = 100f;
    [SerializeField]
    private float ballBounciness = 0.75f;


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
        _rb2D.position = mousePosition;
        //_launchDirection = mousePosition - _rb2D.position; 
        
        if (_launchAction.IsPressed())
        {
            _rb2D.AddForce(_launchDirection, ForceMode2D.Impulse);
        }
    }
}
