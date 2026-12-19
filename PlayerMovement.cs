using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public Transform playerCamera;
    public float moveSpeed = 4f;
    public float mouseSensitivity = 0.1f;

    public InputAction moveAction = new InputAction("Move", InputActionType.Value);
    public InputAction lookAction = new InputAction("Look", InputActionType.Value);

    private CharacterController controller;
    private float verticalSpeed;
    private float lookAngle;

    void OnEnable()
    {
        moveAction.Enable();
        lookAction.Enable();
    }

    void OnDisable()
    {
        moveAction.Disable();
        lookAction.Disable();
        SetCursor(false);
    }

    void Start()
    {
        controller = GetComponent<CharacterController>();
        SetCursor(true);
    }

    void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            SetCursor(false);
            return;
        }

        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            SetCursor(true);
        }

        if (Cursor.lockState != CursorLockMode.Locked)
            return;

        Vector2 look = lookAction.ReadValue<Vector2>() * mouseSensitivity;

        transform.Rotate(0f, look.x, 0f);
        lookAngle = Mathf.Clamp(lookAngle - look.y, -85f, 85f);
        playerCamera.localRotation = Quaternion.Euler(lookAngle, 0f, 0f);

        Vector2 moveInput = moveAction.ReadValue<Vector2>();

        Vector3 movement = transform.right * moveInput.x
                         + transform.forward * moveInput.y;

        movement = Vector3.ClampMagnitude(movement, 1f) * moveSpeed;

        if (controller.isGrounded && verticalSpeed < 0f)
            verticalSpeed = -2f;

        verticalSpeed += Physics.gravity.y * Time.deltaTime;
        movement.y = verticalSpeed;

        controller.Move(movement * Time.deltaTime);
    }

    void SetCursor(bool locked)
    {
        Cursor.lockState = locked
            ? CursorLockMode.Locked
            : CursorLockMode.None;

        Cursor.visible = !locked;
    }
}