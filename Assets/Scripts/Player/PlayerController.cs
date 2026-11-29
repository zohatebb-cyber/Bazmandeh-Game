
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float gravity = -20f;
    public float jumpHeight = 1.5f;

    [Header("Camera")]
    public Camera playerCamera;
    public float lookSensitivity = 0.15f;

    private CharacterController controller;
    private Vector3 velocity;
    private float cameraPitch;
    private Vector2 moveInput;
    private Vector2 lookInput;
    private int moveFinger = -1;
    private int lookFinger = -1;
    private Vector2 moveStart;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        if (playerCamera == null)
            playerCamera = GetComponentInChildren<Camera>();
    }

    void Update()
    {
        ReadTouchInput();

        float x = moveInput.x + Input.GetAxisRaw("Horizontal");
        float z = moveInput.y + Input.GetAxisRaw("Vertical");

        Vector3 move = transform.right * x +
                       transform.forward * z;

        controller.Move(move.normalized * moveSpeed * Time.deltaTime);

        if (controller.isGrounded && velocity.y < 0)
            velocity.y = -2f;

        if (controller.isGrounded && Input.GetButtonDown("Jump"))
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        if (playerCamera != null)
        {
            cameraPitch -= lookInput.y * lookSensitivity;
            cameraPitch = Mathf.Clamp(cameraPitch, -80f, 80f);
            playerCamera.transform.localRotation =
                Quaternion.Euler(cameraPitch, 0, 0);
        }
    }

    void ReadTouchInput()
    {
        moveInput = Vector2.zero;
        lookInput = Vector2.zero;

        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch t = Input.GetTouch(i);

            if (t.phase == TouchPhase.Began)
            {
                if (t.position.x < Screen.width * 0.5f &&
                    moveFinger == -1)
                {
                    moveFinger = t.fingerId;
                    moveStart = t.position;
                }
                else if (t.position.x >= Screen.width * 0.5f &&
                         lookFinger == -1)
                {
                    lookFinger = t.fingerId;
                }
            }

            if (t.fingerId == moveFinger)
            {
                moveInput = Vector2.ClampMagnitude(
                    (t.position - moveStart) / 90f, 1f);

                if (t.phase == TouchPhase.Ended ||
                    t.phase == TouchPhase.Canceled)
                    moveFinger = -1;
            }

            if (t.fingerId == lookFinger)
            {
                if (t.phase == TouchPhase.Moved)
                    lookInput = t.deltaPosition;

                if (t.phase == TouchPhase.Ended ||
                    t.phase == TouchPhase.Canceled)
                    lookFinger = -1;
            }
        }
    }
}
