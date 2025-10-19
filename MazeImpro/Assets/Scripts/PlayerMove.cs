using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    public static PlayerMove Instance { get; private set; }

    [Header("Camera & Movement")]
    [SerializeField] Transform playerCamera;
    [SerializeField][Range(0f, 0.5f)] float mouseSmoothTime = 0.03f;
    [SerializeField] bool cursorLock = true;
    [SerializeField] float mouseSensitivity = 3.5f;
    [SerializeField] public float baseSpeed = 6.0f;
    [SerializeField][Range(0f, 0.5f)] float moveSmoothTime = 0.3f;
    [SerializeField] float gravity = -30f;
    [SerializeField] Transform groundCheck;
    [SerializeField] LayerMask groundLayer;

    [Header("Jumping")]
    [SerializeField] float jumpHeight = 6f;
    float velocityY;
    bool isGrounded;

    [Header("Combat")]
    [SerializeField] public float maxHealth = 100f;
    float currentHealth;
    [SerializeField] public float damage = 20f;
    [SerializeField] float attackRange = 2f;

    // Сглаживание
    Vector2 currentMouseDelta, currentMouseVel;
    Vector2 currentDir, currentDirVel;
    float cameraPitch;
    CharacterController controller;

    public float CurrentHealth
    {
        get => currentHealth;
        set => currentHealth = Mathf.Clamp(value, 0f, maxHealth);
    }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            if (!PlayerPrefs.HasKey(GameSaver.Key_MaxHP))
                currentHealth = maxHealth;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        controller = GetComponent<CharacterController>();

        if (cursorLock)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        // **НИКОГДА** здесь не перезаписываем currentHealth = maxHealth;
    }

    void Update()
    {
        HandleMouse();
        HandleMovement();
        if (Input.GetButtonDown("Fire1"))
            Attack();
    }

    void HandleMouse()
    {
        Vector2 target = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));
        currentMouseDelta = Vector2.SmoothDamp(currentMouseDelta, target, ref currentMouseVel, mouseSmoothTime);

        cameraPitch -= currentMouseDelta.y * mouseSensitivity;
        cameraPitch = Mathf.Clamp(cameraPitch, -90f, 90f);
        playerCamera.localEulerAngles = Vector3.right * cameraPitch;

        transform.Rotate(Vector3.up * currentMouseDelta.x * mouseSensitivity);
    }

    void HandleMovement()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, 0.2f, groundLayer);

        Vector2 targetDir = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized;
        currentDir = Vector2.SmoothDamp(currentDir, targetDir, ref currentDirVel, moveSmoothTime);

        if (isGrounded && velocityY < 0f)
            velocityY = -2f;

        velocityY += gravity * Time.deltaTime;

        Vector3 move = (transform.forward * currentDir.y + transform.right * currentDir.x) * baseSpeed;
        move.y = velocityY;
        controller.Move(move * Time.deltaTime);

        if (isGrounded && Input.GetButtonDown("Jump"))
            velocityY = Mathf.Sqrt(jumpHeight * -2f * gravity);
    }

    public void IncreaseHealth(float amt)
    {
        maxHealth += amt;
        CurrentHealth = maxHealth;
        Debug.Log($"MaxHP+{amt}. New MaxHP={maxHealth}, CurrHP={CurrentHealth}");
    }
    public void IncreaseSpeed(float amt)
    {
        baseSpeed += amt;
        Debug.Log($"Speed+{amt}. New Speed={baseSpeed}");
    }
    public void IncreaseDamage(float amt)
    {
        damage += amt;
        Debug.Log($"Damage+{amt}. New Damage={damage}");
    }

    public void TakeDamage(float amt)
    {
        CurrentHealth -= amt;
        Debug.Log($"Took{amt}. CurrHP={CurrentHealth}");
        if (CurrentHealth <= 0f) Die();
    }

    void Die()
    {
        Debug.Log("Player died");
    }

    void Attack()
    {
        if (Physics.Raycast(playerCamera.position, playerCamera.forward, out var hit, attackRange))
        {
            var mon = hit.collider.GetComponent<MonsterMove>();
            if (mon != null)
            {
                mon.TakeDamage(damage);
                Debug.Log("Hit monster");
            }
        }
    }
}