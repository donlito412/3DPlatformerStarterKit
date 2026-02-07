using UnityEngine;

/// <summary>
/// PlatformerPlayer - Complete 3D Platformer Character Controller
/// Part of the 3D Platformer Starter Kit
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlatformerPlayer : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 8f;
    public float acceleration = 50f;
    public float deceleration = 40f;
    public float airControl = 0.4f;
    
    [Header("Jumping")]
    public float jumpForce = 12f;
    public float doubleJumpForce = 10f;
    public float wallJumpForce = 10f;
    public float wallJumpSideForce = 8f;
    public float gravity = -30f;
    public float coyoteTime = 0.15f;
    public float jumpBufferTime = 0.1f;
    
    [Header("Wall Mechanics")]
    public float wallSlideSpeed = -2f;
    public float wallCheckDistance = 0.6f;
    public LayerMask wallMask = ~0;
    
    [Header("Ground Check")]
    public float groundCheckRadius = 0.3f;
    public LayerMask groundMask = ~0;
    public Transform groundCheck;
    
    [Header("Stats")]
    public int maxLives = 3;
    public int currentLives = 3;
    public int score = 0;
    
    // Private variables
    private CharacterController controller;
    private Vector3 velocity;
    private Vector3 moveDirection;
    private bool isGrounded;
    private bool wasGrounded;
    private bool canDoubleJump;
    private bool isWallSliding;
    private Vector3 wallNormal;
    
    private float coyoteTimer;
    private float jumpBufferTimer;
    private float lastGroundedY;
    
    // Events
    public System.Action<int> OnScoreChanged;
    public System.Action<int> OnLivesChanged;
    public System.Action OnPlayerDeath;
    public System.Action OnCheckpointReached;
    
    private Vector3 respawnPosition;
    private Quaternion respawnRotation;
    
    void Start()
    {
        controller = GetComponent<CharacterController>();
        
        if (groundCheck == null)
        {
            GameObject gc = new GameObject("GroundCheck");
            gc.transform.parent = transform;
            gc.transform.localPosition = new Vector3(0, -1f, 0);
            groundCheck = gc.transform;
        }
        
        respawnPosition = transform.position;
        respawnRotation = transform.rotation;
        currentLives = maxLives;
    }
    
    void Update()
    {
        CheckGround();
        HandleTimers();
        HandleMovement();
        HandleJump();
        HandleWallSlide();
        ApplyGravity();
        MoveCharacter();
    }
    
    void CheckGround()
    {
        wasGrounded = isGrounded;
        isGrounded = Physics.CheckSphere(groundCheck.position, groundCheckRadius, groundMask);
        
        if (isGrounded && !wasGrounded)
        {
            // Just landed
            canDoubleJump = true;
            velocity.y = -2f;
        }
        
        if (isGrounded)
        {
            lastGroundedY = transform.position.y;
            coyoteTimer = coyoteTime;
        }
    }
    
    void HandleTimers()
    {
        if (coyoteTimer > 0) coyoteTimer -= Time.deltaTime;
        if (jumpBufferTimer > 0) jumpBufferTimer -= Time.deltaTime;
    }
    
    void HandleMovement()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        
        Vector3 inputDir = new Vector3(horizontal, 0, vertical).normalized;
        
        // Get camera forward/right
        Camera cam = Camera.main;
        if (cam != null)
        {
            Vector3 camForward = cam.transform.forward;
            Vector3 camRight = cam.transform.right;
            camForward.y = 0;
            camRight.y = 0;
            camForward.Normalize();
            camRight.Normalize();
            
            inputDir = camRight * horizontal + camForward * vertical;
            inputDir = Vector3.ClampMagnitude(inputDir, 1f);
        }
        
        float accel = isGrounded ? acceleration : acceleration * airControl;
        float decel = isGrounded ? deceleration : deceleration * airControl;
        
        if (inputDir.magnitude > 0.1f)
        {
            moveDirection = Vector3.MoveTowards(moveDirection, inputDir * moveSpeed, accel * Time.deltaTime);
            
            // Rotate towards movement
            Quaternion targetRot = Quaternion.LookRotation(inputDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, 10f * Time.deltaTime);
        }
        else
        {
            moveDirection = Vector3.MoveTowards(moveDirection, Vector3.zero, decel * Time.deltaTime);
        }
    }
    
    void HandleJump()
    {
        if (Input.GetButtonDown("Jump"))
        {
            jumpBufferTimer = jumpBufferTime;
        }
        
        bool canJump = coyoteTimer > 0 || isGrounded;
        
        if (jumpBufferTimer > 0 && canJump)
        {
            Jump(jumpForce);
            coyoteTimer = 0;
            jumpBufferTimer = 0;
        }
        else if (jumpBufferTimer > 0 && canDoubleJump && !isGrounded)
        {
            Jump(doubleJumpForce);
            canDoubleJump = false;
            jumpBufferTimer = 0;
        }
        else if (jumpBufferTimer > 0 && isWallSliding)
        {
            WallJump();
            jumpBufferTimer = 0;
        }
        
        // Variable jump height
        if (Input.GetButtonUp("Jump") && velocity.y > 0)
        {
            velocity.y *= 0.5f;
        }
    }
    
    void Jump(float force)
    {
        velocity.y = force;
    }
    
    void WallJump()
    {
        velocity.y = wallJumpForce;
        moveDirection = wallNormal * wallJumpSideForce;
        isWallSliding = false;
        canDoubleJump = true;
    }
    
    void HandleWallSlide()
    {
        if (isGrounded)
        {
            isWallSliding = false;
            return;
        }
        
        RaycastHit hit;
        if (Physics.Raycast(transform.position, transform.forward, out hit, wallCheckDistance, wallMask))
        {
            if (velocity.y < 0 && Input.GetAxisRaw("Vertical") > 0)
            {
                isWallSliding = true;
                wallNormal = hit.normal;
                velocity.y = Mathf.Max(velocity.y, wallSlideSpeed);
            }
            else
            {
                isWallSliding = false;
            }
        }
        else
        {
            isWallSliding = false;
        }
    }
    
    void ApplyGravity()
    {
        if (!isGrounded)
        {
            velocity.y += gravity * Time.deltaTime;
        }
    }
    
    void MoveCharacter()
    {
        Vector3 move = moveDirection + Vector3.up * velocity.y;
        controller.Move(move * Time.deltaTime);
    }
    
    public void AddScore(int amount)
    {
        score += amount;
        OnScoreChanged?.Invoke(score);
    }
    
    public void TakeDamage()
    {
        currentLives--;
        OnLivesChanged?.Invoke(currentLives);
        
        if (currentLives <= 0)
        {
            Die();
        }
        else
        {
            Respawn();
        }
    }
    
    public void Die()
    {
        OnPlayerDeath?.Invoke();
        // Reset to last checkpoint or restart level
        Respawn();
        currentLives = maxLives;
        OnLivesChanged?.Invoke(currentLives);
    }
    
    public void Respawn()
    {
        controller.enabled = false;
        transform.position = respawnPosition;
        transform.rotation = respawnRotation;
        velocity = Vector3.zero;
        moveDirection = Vector3.zero;
        controller.enabled = true;
    }
    
    public void SetCheckpoint(Vector3 position, Quaternion rotation)
    {
        respawnPosition = position;
        respawnRotation = rotation;
        OnCheckpointReached?.Invoke();
    }
    
    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
        
        Gizmos.color = Color.blue;
        Gizmos.DrawRay(transform.position, transform.forward * wallCheckDistance);
    }
}
