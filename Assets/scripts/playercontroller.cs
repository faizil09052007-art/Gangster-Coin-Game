using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    private CharacterController controller;
    private Animator animator;
    private AudioSource audioSource;
    private Camera mainCam;

    [SerializeField] private AudioClip coincollectSound;

    [Header("Movement Settings")]
    [SerializeField] private float walkSpeed = 3f;
    [SerializeField] private float runSpeed = 6f;
    [SerializeField] private float rotationSmoothTime = 0.1f;

    [Header("Gravity & Jump")]
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float jumpHeight = 1.5f;
    [SerializeField] private LayerMask jumpableLayer;
    [SerializeField] private float groundCheckDistance = 0.4f;
    [SerializeField] private Transform groundCheckPoint;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI ScoreTextObject;
    [SerializeField] private Image healthFGImage;

    [Header("Game Manager")]
    [SerializeField] private gameManager GameManager;

    private Vector3 velocity;
    private float rotationVelocity;
    private bool isGrounded;

    private int score = 0;

    private float maxHealth = 100f;
    private float currentHealth = 100f;

    [SerializeField] private float damageCooldown = 1f;
    private float nextDamageTime;

    private void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        mainCam = Camera.main;

        score = 0;
        currentHealth = maxHealth;

        if (ScoreTextObject != null)
        {
            ScoreTextObject.text = "Score: " + score;
        }

        if (healthFGImage != null)
        {
            healthFGImage.fillAmount = 1f;
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        HandleMovement();
    }

    private void HandleMovement()
    {
        // Ground Check
        if (groundCheckPoint != null)
        {
            isGrounded = Physics.CheckSphere(
                groundCheckPoint.position,
                groundCheckDistance,
                jumpableLayer
            );
        }
        else
        {
            isGrounded = controller.isGrounded;
        }

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        // W A S D
        float x = 0f;
        float z = 0f;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed)
                x = -1f;

            if (Keyboard.current.dKey.isPressed)
                x = 1f;

            if (Keyboard.current.wKey.isPressed)
                z = 1f;

            if (Keyboard.current.sKey.isPressed)
                z = -1f;
        }

        Vector3 direction = new Vector3(x, 0, z).normalized;

        // E = Run
        bool isRunning = Keyboard.current != null &&
                          Keyboard.current.shiftKey.isPressed;

        float speed = isRunning ? runSpeed : walkSpeed;

        // Movement
        if (direction.magnitude > 0.1f)
        {
            float targetAngle =
                Mathf.Atan2(direction.x, direction.z) *
                Mathf.Rad2Deg +
                mainCam.transform.eulerAngles.y;

            float angle = Mathf.SmoothDampAngle(
                transform.eulerAngles.y,
                targetAngle,
                ref rotationVelocity,
                rotationSmoothTime
            );

            transform.rotation = Quaternion.Euler(
                0f,
                angle,
                0f
            );

            Vector3 moveDirection =
                Quaternion.Euler(0f, targetAngle, 0f) *
                Vector3.forward;

            controller.Move(
                moveDirection.normalized *
                speed *
                Time.deltaTime
            );
        }

        // Animation
        if (animator != null)
        {
            animator.SetFloat(
                "Speed",
                direction.magnitude * speed,
                0.1f,
                Time.deltaTime
            );
        }

        // Q = Jump
        if (Keyboard.current != null &&
            Keyboard.current.spaceKey.wasPressedThisFrame &&
            isGrounded)
        {
            velocity.y = Mathf.Sqrt(
                jumpHeight * -2f * gravity
            );

            if (animator != null)
            {
                animator.SetTrigger("Jump");
            }
        }

        // Gravity
        velocity.y += gravity * Time.deltaTime;

        controller.Move(
            velocity * Time.deltaTime
        );
    }

    // Coin
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("coins"))
        {
            score++;

            if (ScoreTextObject != null)
            {
                ScoreTextObject.text = "Score: " + score;
                
            }
            if (audioSource != null && coincollectSound != null)
    {
        audioSource.PlayOneShot(coincollectSound);
    }
            if (GameManager != null)
            {
                GameManager.GameWin(score);
            }

            Debug.Log("Score: " + score);

            Destroy(other.gameObject);
        }
        if (other.gameObject.CompareTag("AIEnemy"))
{
    currentHealth = 0f;

    if (healthFGImage != null)
    {
        healthFGImage.fillAmount = 0f;
    }

    Debug.Log("AI Enemy Caught Player - Health = 0");

    GameManager.GameOver();
}
    }

    // Enemy
private void OnControllerColliderHit(ControllerColliderHit hit)
{
    // Normal Enemy
    if (hit.gameObject.CompareTag("enemys"))
    {
        if (Time.time >= nextDamageTime)
        {
            currentHealth -= 20f;

            if (currentHealth < 0)
            {
                currentHealth = 0;
            }

            if (healthFGImage != null)
            {
                healthFGImage.fillAmount = currentHealth / maxHealth;
            }

            Debug.Log("Normal Enemy Hit - Health = " + currentHealth);

            nextDamageTime = Time.time + damageCooldown;

            if (currentHealth <= 0)
            {
                GameManager.GameOver();
            }
        }
    }

    // AI Enemy
    // AI Enemy

    }
}