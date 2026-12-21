using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 6f;
    public float sprintSpeed = 9f;
    public float lookSpeed = 0.15f;
    public float jumpHeight = 2.5f;
    public float gravity = -19.62f;
    public float fallMultiplier = 2.2f;
    public float coyoteTime = 0.15f;
    public float jumpBufferTime = 0.15f;

    public Transform cameraTransform;

    private CharacterController controller;
    private float verticalRotation = 0f;
    private Vector3 velocity;
    private float coyoteCounter = 0f;
    private float jumpBufferCounter = 0f;
    private bool isCrouching;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;
        Vector2 mouseDelta = Mouse.current.delta.ReadValue();
        verticalRotation -= mouseDelta.y * lookSpeed;
        verticalRotation = Mathf.Clamp(verticalRotation, -80f, 80f);
        cameraTransform.localRotation = Quaternion.Euler(verticalRotation, 0f, 0f);
        transform.Rotate(0f, mouseDelta.x * lookSpeed, 0f);

        float x = (Keyboard.current.dKey.isPressed ? 1 : 0) - (Keyboard.current.aKey.isPressed ? 1 : 0);
        float z = (Keyboard.current.wKey.isPressed ? 1 : 0) - (Keyboard.current.sKey.isPressed ? 1 : 0);
        Vector3 inputDir = (transform.right * x + transform.forward * z).normalized;

        bool sprinting = Keyboard.current.leftShiftKey.isPressed && z > 0f;
        float currentSpeed = sprinting ? sprintSpeed : moveSpeed;
        Vector3 move = inputDir * currentSpeed;

        bool grounded = controller.isGrounded;

        if (grounded)
            coyoteCounter = coyoteTime;
        else
            coyoteCounter -= Time.deltaTime;

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
            jumpBufferCounter = jumpBufferTime;
        else
            jumpBufferCounter -= Time.deltaTime;

        if (coyoteCounter > 0f && jumpBufferCounter > 0f)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            coyoteCounter = 0f;
            jumpBufferCounter = 0f;
        }

        if (grounded && velocity.y < 0f)
            velocity.y = -2f;

        float currentGravity = velocity.y < 0f ? gravity * fallMultiplier : gravity;
        velocity.y += currentGravity * Time.deltaTime;

        controller.Move((move + Vector3.up * velocity.y) * Time.deltaTime);
    }
}