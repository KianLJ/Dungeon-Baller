using UnityEngine;
using UnityEngine.InputSystem;
// ReSharper disable All

/// <summary>
/// A class to control the top-down character.
/// Implements the player controls for moving and shooting.
/// Updates the player animator so the character animates based on input.
/// </summary>
public class TopDownCharacterController : MonoBehaviour
{
    #region Framework Variables

    //The inputs that we need to retrieve from the input system.
    private InputAction _mMoveAction;
    private InputAction _mAttackAction;

    //The components that we need to edit to make the player move smoothly.
    private Animator _mAnimator;
    private Rigidbody2D _mRigidbody;
    
    //The direction that the player is moving in.
    private Vector2 _mPlayerDirection;
   

    [Header("Movement parameters")]
    //The speed at which the player moves
    [SerializeField] private float mPlayerSpeed = 200f;
    //The maximum speed the player can move
    [SerializeField] private float mPlayerMaxSpeed = 1000f;

    #endregion

    /// <summary>
    /// When the script first initialises this gets called.
    /// Use this for grabbing components and setting up input bindings.
    /// </summary>
    private void Awake()
    {
        //bind movement inputs to variables
        _mMoveAction = InputSystem.actions.FindAction("Move");
        _mAttackAction = InputSystem.actions.FindAction("Attack");
        
        //get components from Character game object so that we can use them later.
        _mAnimator = GetComponent<Animator>();
        _mRigidbody = GetComponent<Rigidbody2D>();
    }

    /// <summary>
    /// When a fixed update loop is called, it runs at a constant rate, regardless of pc performance.
    /// This ensures that physics are calculated properly.
    /// </summary>
    private void FixedUpdate()
    {
        //clamp the speed to the maximum speed for if the speed has been changed in code.
        float speed = mPlayerSpeed > mPlayerMaxSpeed ? mPlayerMaxSpeed : mPlayerSpeed;
        
        //apply the movement to the character using the clamped speed value.
        _mRigidbody.linearVelocity = _mPlayerDirection * (speed * Time.fixedDeltaTime);
    }
    
    /// <summary>
    /// When the update loop is called, it runs every frame.
    /// Therefore, this will run more or less frequently depending on performance.
    /// Used to catch changes in variables or input.
    /// </summary>
    void Update()
    {
        // store any movement inputs into m_playerDirection - this will be used in FixedUpdate to move the player.
        _mPlayerDirection = _mMoveAction.ReadValue<Vector2>();
        
        // ~~ handle animator ~~
        // Update the animator speed to ensure that we revert to idle if the player doesn't move.
        _mAnimator.SetFloat("Speed", _mPlayerDirection.magnitude);
        
        // If there is movement, set the directional values to ensure the character is facing the way they are moving.
        if (_mPlayerDirection.magnitude > 0)
        {
            _mAnimator.SetFloat("Horizontal", _mPlayerDirection.x);
            _mAnimator.SetFloat("Vertical", _mPlayerDirection.y);
        }

        // check if an attack has been triggered.
        if (_mAttackAction.IsPressed())
        {
            // just log that an attack has been registered for now
            // we will look at how to do this in future sessions.
            Debug.Log("Attack!");
        }
    }
}
