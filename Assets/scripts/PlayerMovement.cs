using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 2D platformer controller.
/// - Physics runs in FixedUpdate; input callbacks only record intent.
/// - Coyote time + jump buffering for forgiving, responsive jumps.
/// - Variable jump height (releasing the button early cuts the jump).
/// - Supports a gravity direction (+1 normal, -1 flipped) so other components
///   (e.g. GravityFlip) can reuse the same controller in different level mechanics.
/// </summary>
// NOTE: the class name stays lower-case because the PlayerInput events in the
// scenes are bound to "playerMovement". Renaming it would break those bindings.
[RequireComponent(typeof(Rigidbody2D))]
public class playerMovement : MonoBehaviour
{
    public Animator animator;
    public Rigidbody2D rb;

    [Header("Movement")]
    public float moveSpeed = 5f;

    [Header("Jumping")]
    public float jumpForce = 10f;
    [Tooltip("Vertical velocity is multiplied by this when jump is released while still rising.")]
    [Range(0f, 1f)] public float jumpCutMultiplier = 0.5f;
    [Tooltip("Seconds after walking off a ledge during which a jump is still allowed.")]
    public float coyoteTime = 0.1f;
    [Tooltip("Seconds a jump press is remembered before landing.")]
    public float jumpBufferTime = 0.12f;

    [Header("GroundCheck")]
    public Transform groundCheckPos;
    public Vector2 groundCheckSize = new Vector2(0.5f, 0.05f);
    public LayerMask groundLayer;

    [Header("Gravity")]
    public float baseGravity = 2f;
    public float maxFallSpeed = 18f;
    public float fallGravityMultiplier = 2f;

    /// <summary>True while the ground check overlaps the ground layer.</summary>
    public bool IsGrounded { get; private set; }

    /// <summary>+1 = normal gravity, -1 = flipped (walking on the ceiling).</summary>
    public float GravityDirection => gravityDirection;

    public bool InputEnabled => inputEnabled;

    const float Never = float.NegativeInfinity;

    float moveInput;
    float gravityDirection = 1f;
    float lastGroundedTime = Never;
    float lastJumpPressedTime = Never;
    bool jumpHeld;
    bool inputEnabled = true;
    bool facingRight = true;
    Collider2D bodyCollider;

    void Awake()
    {
        if (rb == null) rb = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<Collider2D>();
    }

    void Update()
    {
        float effectiveInput = inputEnabled ? moveInput : 0f;

        if (animator != null)
            animator.SetFloat("speed", Mathf.Abs(effectiveInput));

        HandleDirection(effectiveInput);
    }

    void FixedUpdate()
    {
        IsGrounded = CheckGrounded();
        if (IsGrounded) lastGroundedTime = Time.time;

        float effectiveInput = inputEnabled ? moveInput : 0f;
        rb.linearVelocity = new Vector2(effectiveInput * moveSpeed, rb.linearVelocity.y);

        TryConsumeJump();
        ApplyGravity();
    }

    // ---------------------------------------------------------------- Input

    public void Move(InputAction.CallbackContext context)
    {
        // Always store the raw value so movement resumes correctly after input is re-enabled.
        moveInput = context.ReadValue<Vector2>().x;
    }

    public void Jump(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            jumpHeld = true;
            if (inputEnabled && !PauseMenu.IsPaused)
                lastJumpPressedTime = Time.time;
        }
        else if (context.canceled)
        {
            jumpHeld = false;
            CutJump();
        }
    }

    // ---------------------------------------------------------------- Public API

    public void SetInputEnabled(bool enabled)
    {
        inputEnabled = enabled;
        if (!enabled) lastJumpPressedTime = Never;
    }

    /// <summary>Sets gravity to +1 (normal) or -1 (flipped) and flips the sprite vertically.</summary>
    public void SetGravityDirection(float direction)
    {
        float newDirection = direction >= 0f ? 1f : -1f;
        if (newDirection != gravityDirection)
        {
            gravityDirection = newDirection;

            // Mirroring the scale would also mirror the collider around the pivot.
            // If the pivot is at the feet, the body would end up inside the floor,
            // so shift the transform to keep the collider centre where it was.
            Vector3 centerBefore = ColliderCenter();

            Vector3 scale = transform.localScale;
            scale.y = Mathf.Abs(scale.y) * gravityDirection;
            transform.localScale = scale;

            transform.position += centerBefore - ColliderCenter();
            rb.position = transform.position;
        }

        // Leaving the surface: no coyote jump from the old floor.
        lastGroundedTime = Never;
        ApplyGravity();
    }

    /// <summary>Moves the player instantly and clears any momentum / buffered input.</summary>
    public void Teleport(Vector2 position)
    {
        rb.position = position;
        transform.position = position;
        rb.linearVelocity = Vector2.zero;
        lastGroundedTime = Never;
        lastJumpPressedTime = Never;
    }

    // ---------------------------------------------------------------- Internals

    void TryConsumeJump()
    {
        bool jumpBuffered = Time.time - lastJumpPressedTime <= jumpBufferTime;
        bool withinCoyote = Time.time - lastGroundedTime <= coyoteTime;
        if (!jumpBuffered || !withinCoyote) return;

        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce * gravityDirection);
        lastJumpPressedTime = Never;
        lastGroundedTime = Never;

        // A buffered tap that was already released should still give a short hop.
        if (!jumpHeld) CutJump();
    }

    void CutJump()
    {
        // "Up" is relative to the current gravity direction.
        bool rising = rb.linearVelocity.y * gravityDirection > 0f;
        if (rising)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * jumpCutMultiplier);
    }

    void ApplyGravity()
    {
        float relativeVelocityY = rb.linearVelocity.y * gravityDirection; // > 0 means moving "up"
        bool falling = relativeVelocityY < 0f;

        rb.gravityScale = baseGravity * (falling ? fallGravityMultiplier : 1f) * gravityDirection;

        if (falling && relativeVelocityY < -maxFallSpeed)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, -maxFallSpeed * gravityDirection);
    }

    void HandleDirection(float input)
    {
        if (input > 0f && !facingRight) Flip();
        else if (input < 0f && facingRight) Flip();
    }

    void Flip()
    {
        facingRight = !facingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1f;
        transform.localScale = scale;
    }

    Vector3 ColliderCenter()
    {
        if (bodyCollider == null) return transform.position;
        return transform.TransformPoint(bodyCollider.offset);
    }

    bool CheckGrounded()
    {
        if (groundCheckPos == null) return false;
        return Physics2D.OverlapBox(groundCheckPos.position, groundCheckSize, 0f, groundLayer);
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheckPos == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(groundCheckPos.position, groundCheckSize);
    }
}
