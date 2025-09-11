using UnityEngine;

public class Movement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    
    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer = 1;
    
    private Rigidbody2D rb;
    private bool isGrounded;
    private float horizontalInput;
    private SpriteRenderer spriteRenderer;
    private PlayerState playerState;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        playerState = GetComponent<PlayerState>();
        
        // Create ground check if it doesn't exist
        if (groundCheck == null)
        {
            GameObject groundCheckObj = new GameObject("GroundCheck");
            groundCheckObj.transform.SetParent(transform);
            groundCheckObj.transform.localPosition = new Vector3(0, -0.5f, 0);
            groundCheck = groundCheckObj.transform;
        }

        // Start facing left
        if (spriteRenderer != null)
        {
            spriteRenderer.flipX = true;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (playerState != null && playerState.IsMovementLocked())
        {
            horizontalInput = 0f;
        }
        else
        {
            // Get horizontal input (A/D keys)
            horizontalInput = Input.GetAxisRaw("Horizontal");
        }
        
        // Check if player is grounded
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        
        // Jump input (Space key)
        if ((playerState == null || !playerState.IsMovementLocked()) && Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            Jump();
        }
    }
    
    void FixedUpdate()
    {
        // Apply horizontal movement
        Move();
    }
    
    void Move()
    {
        if (playerState != null && playerState.IsMovementLocked())
        {
            return; // do not override knockback while injured
        }
        // Set horizontal velocity while preserving vertical velocity
        Vector2 velocity = rb.linearVelocity;
        velocity.x = horizontalInput * moveSpeed;
        rb.linearVelocity = velocity;

        // Flip facing direction based on movement
        if (spriteRenderer != null)
        {
            if (horizontalInput > 0.01f)
            {
                spriteRenderer.flipX = true; // facing right
            }
            else if (horizontalInput < -0.01f)
            {
                spriteRenderer.flipX = false; // facing left
            }
        }
    }
    
    void Jump()
    {
        // Apply upward force for jumping
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
    }
    
    // Visualize ground check in editor
    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = isGrounded ? Color.green : Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}
