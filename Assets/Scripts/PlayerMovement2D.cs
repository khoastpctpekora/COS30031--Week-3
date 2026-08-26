// Assets/Scripts/PlayerMovement2D.cs
// File hoàn chỉnh theo trang Unity 6.3 LTS của môn (Module 03).
// Gắn vào Player GameObject, cần:
//   Rigidbody2D  -> Body Type = Dynamic, Gravity Scale = 0, Freeze Rotation Z = ON
//   CapsuleCollider2D (offset xuống chân)
//   Layer = Player, Tag = Player
//
// 3 điểm quyết định jump chạy đúng mọi lần:
//   1. LATCH cú bấm trong Update() — FixedUpdate có thể không chạy frame đó.
//   2. XÓA latch vô điều kiện — nếu không, cú bấm giữa không trung sẽ kích hoạt
//      ngay khi vừa tiếp đất (game như "có ý thức riêng").
//   3. Ghi linearVelocity ĐÚNG MỘT LẦN — walk và jump cùng ghi cả vector sẽ
//      xóa lẫn nhau; ai thắng phụ thuộc script execution order (gần như không ai để ý).
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement2D : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float jumpSpeed = 9f;
    [SerializeField] private float gravity = 25f;
    [SerializeField] private LayerMask groundLayer;
    // Độ dài tia kiểm tra đất. PHẢI dài hơn nửa chiều cao collider của nhân vật.
    // Nhân vật cao (collider Size Y = 2) -> để ~1.1. Nếu jump chỉ chạy đôi lúc,
    // đây là con số cần chỉnh.
    [SerializeField] private float groundCheckDistance = 1.1f;

    // Kéo Player/Move và Player/Jump từ InputSystem_Actions vào 2 ô này.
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
        _body.gravityScale = 0f;          // gravity bên dưới là của TA, giống Godot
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
        // Input mỗi frame. Chốt cú bấm: FixedUpdate có thể không chạy frame này.
        _input = moveAction.action.ReadValue<Vector2>().x;
        _jumpQueued |= jumpAction.action.WasPressedThisFrame();
    }

    private void FixedUpdate()
    {
        // Tia ngắn hướng xuống, chỉ test layer Ground. Phải vượt quá đáy collider:
        // nửa chiều cao của nó, cộng một chút.
        _isGrounded = Physics2D.Raycast(
            transform.position, Vector2.down, groundCheckDistance, groundLayer).collider != null;

        _velocity.x = _input * moveSpeed;

        if (_isGrounded && _velocity.y <= 0f)
        {
            _velocity.y = 0f;             // đang đứng nghỉ, không gia tốc lún vào sàn
        }
        else
        {
            _velocity.y -= gravity * Time.fixedDeltaTime;
        }

        if (_jumpQueued && _isGrounded)
        {
            _velocity.y = jumpSpeed;      // SET nó. AddForce ở đây không có tác dụng.
        }
        _jumpQueued = false;              // xóa dù có dùng hay không

        // x và y gán cùng nhau, một lần. Ghi cả vector chỉ từ input di chuyển
        // chính là thứ xóa mất cú nhảy ngay trong step nó bắt đầu.
        _body.linearVelocity = _velocity;
    }
}
