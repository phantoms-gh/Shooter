using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 6f;
    public float lookSpeed = 0.15f;
    public float jumpHeight = 2.5f;
    public Transform cameraTransform;
    public float gravity = -19.62f;

    private CharacterController controller;
    private float verticalRotation = 0f;
    private Vector3 velocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;
        if (PlayersDeath.Instance != null && PlayersDeath.Instance.IsGameOver) return;

        Vector2 mouseDelta = Mouse.current.delta.ReadValue();
        verticalRotation -= mouseDelta.y * lookSpeed;
        verticalRotation = Mathf.Clamp(verticalRotation, -80f, 80f);
        cameraTransform.localRotation = Quaternion.Euler(verticalRotation, 0f, 0f);
        transform.Rotate(0f, mouseDelta.x * lookSpeed, 0f);

        float x = (Keyboard.current.dKey.isPressed ? 1 : 0) - (Keyboard.current.aKey.isPressed ? 1 : 0);
        float z = (Keyboard.current.wKey.isPressed ? 1 : 0) - (Keyboard.current.sKey.isPressed ? 1 : 0);
        Vector3 move = (transform.right * x + transform.forward * z) * moveSpeed;

        if (controller.isGrounded && velocity.y < 0)
            velocity.y = -2f;

        if (controller.isGrounded && Keyboard.current.spaceKey.wasPressedThisFrame)
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

        velocity.y += gravity * Time.deltaTime;
        controller.Move((move + Vector3.up * velocity.y) * Time.deltaTime);
    }
}