using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class CharacterScript : MonoBehaviour
{
    [Header("Speeds")]
    [Tooltip("Скорость ходьбы")]
    public float walkSpeed = 4f;
    [Tooltip("Скорость бега (ускорения)")]
    public float runSpeed = 8f;
    [Tooltip("Скорость при приседании")]
    public float crouchSpeed = 2f;
    [Tooltip("Насколько быстро мы сглаживаем ускорение")]
    [Range(1f, 20f)]
    public float acceleration = 10f;

    [Header("Crouch Settings")]
    [Tooltip("Высота CharacterController в стоячем положении")]
    public float standHeight = 2f;
    [Tooltip("Высота CharacterController в приседе")]
    public float crouchHeight = 1f;
    [Tooltip("Скорость перехода между высотами")]
    public float crouchTransitionSpeed = 8f;

    [Header("Gravity")]
    [Tooltip("Сила притяжения")]
    public float gravity = -9.81f;
    
    [Header("Mouse Look")]
    public float lookSpeed = 2f; 
    public float maximalLookAngle = 85f; 

    [Header("Camera")]
    public Camera playerCamera; 

    private CharacterController cc;
    private Vector3 currentVelocity = Vector3.zero;
    private float verticalVelocity = 0f;

    private float pitch = 0f; 

    void Awake()
    {
        cc = GetComponent<CharacterController>();
        cc.height = standHeight;
        cc.center = new Vector3(0, standHeight / 2f, 0);
        
        Cursor.lockState = CursorLockMode.Locked;

        if (playerCamera == null)
        {
            playerCamera = GetComponentInChildren<Camera>();
        }
    }

    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * lookSpeed;
        float mouseY = Input.GetAxis("Mouse Y") * lookSpeed;

        pitch -= mouseY;
        pitch = Mathf.Clamp(pitch, -maximalLookAngle, maximalLookAngle);

        playerCamera.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);

        transform.Rotate(Vector3.up * mouseX);

        float inputX = Input.GetAxisRaw("Horizontal");
        float inputZ = Input.GetAxisRaw("Vertical");
        Vector3 inputDir = new Vector3(inputX, 0, inputZ).normalized;

        bool isRunning = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
        bool isCrouching = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.C);

        float targetSpeed = walkSpeed;
        if (isRunning && !isCrouching) targetSpeed = runSpeed;
        if (isCrouching) targetSpeed = crouchSpeed;

        Vector3 targetVelocity = transform.TransformDirection(inputDir) * targetSpeed;

        currentVelocity = Vector3.Lerp(currentVelocity, targetVelocity, acceleration * Time.deltaTime);

        if (cc.isGrounded)
        {
            verticalVelocity = Mathf.Min(verticalVelocity, -1f);
        }
        else
        {
            verticalVelocity += gravity * Time.deltaTime;
        }

        Vector3 move = currentVelocity;
        move.y = verticalVelocity;

        cc.Move(move * Time.deltaTime);

        float desiredHeight = isCrouching ? crouchHeight : standHeight;
        cc.height = Mathf.Lerp(cc.height, desiredHeight, crouchTransitionSpeed * Time.deltaTime);
        cc.center = new Vector3(0, cc.height / 2f, 0);
    }
}