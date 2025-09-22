using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f; // Speed of player movement
    [SerializeField] private float jumpForce = 15f; // Force applied when jumping
    [SerializeField] private LayerMask groundLayer; // Layer mask to identify ground
    [SerializeField] private Transform groundCheck; // Position to check if the player is grounded
    private Animator animator; // Reference to the Animator component
    private bool isGrounded; // Flag to check if the player is on the ground
    private Rigidbody2D rb; // Reference to the Rigidbody2D component
    private GameManager gameManager; // Reference to the GameManager component
    private AudioManager audioManager; // Reference to the AudioManager component

    private void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        gameManager = FindAnyObjectByType<GameManager>();
        audioManager = FindAnyObjectByType<AudioManager>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (gameManager.IsGameOver()||gameManager.IsWinGame()) { return; }
        HandleMovement();
        HandleJump();
        UpdateAnimations();
    }

    private void HandleMovement()
    {
        float moveInput = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
        if (moveInput > 0)
        {
            transform.localScale = new Vector3(1, 1, 1); // Face right
        }
        else if (moveInput < 0)
        {
            transform.localScale = new Vector3(-1, 1, 1); // Face left
        }
    }

    private void HandleJump()
    {   
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer); //0.2f is the radius of the circle
        if (Input.GetButtonDown("Jump")&&isGrounded)
        {
            audioManager.PlayJumpSound();
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
        
    }

    private void UpdateAnimations()
    {
        bool isRunning = Mathf.Abs(rb.linearVelocity.x) > 0.1f; // Player is running if horizontal velocity is significant
        bool isJumping = !isGrounded; // Player is in the air if not grounded
        animator.SetBool("isRunning", isRunning);
        animator.SetBool("isJumping", isJumping);
    }
}
