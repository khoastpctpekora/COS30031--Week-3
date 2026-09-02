
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement2D : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float jumpSpeed = 9f;
    [SerializeField] private float gravity = 25f;
    [SerializeField] private LayerMask groundLayer;
    
    [SerializeField] private float groundCheckDistance = 1.1f;

    
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference jumpAction;

    private Rigidbody2D _body;
    private Vector2 _velocity;
    private float _input;
    private bool _jumpQueued;
    private bool _isGrounded;

    private void Awake()
    {
        _body = GetComponent<Rigidbody2D>();
        _body.freezeRotation = true;
        _body.gravityScale = 0f;          
    }

    private void OnEnable()
    {
        moveAction.action.Enable();
        jumpAction.action.Enable();
    }

    private void OnDisable()
    {
        moveAction.action.Disable();
        jumpAction.action.Disable();
    }

    private void Update()
    {
        
        _input = moveAction.action.ReadValue<Vector2>().x;
        _jumpQueued |= jumpAction.action.WasPressedThisFrame();
    }

    private void FixedUpdate()
    {
      
        _isGrounded = Physics2D.Raycast(
            transform.position, Vector2.down, groundCheckDistance, groundLayer).collider != null;

        _velocity.x = _input * moveSpeed;

        if (_isGrounded && _velocity.y <= 0f)
        {
            _velocity.y = 0f;            
        }
        else
        {
            _velocity.y -= gravity * Time.fixedDeltaTime;
        }

        if (_jumpQueued && _isGrounded)
        {
            _velocity.y = jumpSpeed;      
        }
        _jumpQueued = false;             

        _body.linearVelocity = _velocity;
    }
}
