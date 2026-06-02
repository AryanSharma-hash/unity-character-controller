using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Speeds")]
    [SerializeField] private float walkSpeed = 5.0f;
    [SerializeField] private float sprintSpeed = 8.0f;
    
    [Header("Physics & Jumping")]
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float jumpHeight = 1.5f;

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundDistance = 0.4f;
    [SerializeField] private LayerMask groundMask;

    private CharacterController controller;
    private Vector3 velocity;
    private bool isGrounded;

    void Start()
    {
        // Automatically get the CharacterController component
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        HandleMovement();
    }

    private void HandleMovement()
    {
        // 1. Ground Check
        // Checks if a small sphere at the 'groundCheck' position overlaps with the 'groundMask' layer
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);

        if (isGrounded && velocity.y < 0)
        {
            // Reset velocity, but keep a small downward force to keep the player snapped to slopes
            velocity.y = -2f; 
        }

        // 2. Get Input Axis (WASD / Left Stick)
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        // Calculate movement direction relative to the player's orientation
        Vector3 move = transform.right * x + transform.forward * z;

        // 3. Determine Speed (Sprinting)
        float currentSpeed = Input.GetKey(KeyCode.LeftShift) ? sprintSpeed : walkSpeed;

        // Move the character horizontally
        controller.Move(move * currentSpeed * Time.deltaTime);

        // 4. Jumping
        // Physics Formula for Jump Velocity: v = sqrt(h * -2 * g)
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        // 5. Apply Gravity
        // Gravity accumulates over time when falling: y = g * t
        velocity.y += gravity * Time.deltaTime;

        // Move the character vertically based on gravity/jumping
        // Multiplied by Time.deltaTime again because it's a velocity applied over time
        controller.Move(velocity * Time.deltaTime);
    }
}