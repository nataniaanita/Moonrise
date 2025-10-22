using UnityEngine;

public class SpectatorCamera : MonoBehaviour
{
    public float moveSpeed = 40f;
    public float fastMoveMultiplier = 2f;
    public float mouseSensitivity = 5f;

    private float rotationX = 0f;
    private float rotationY = 0f;
    private bool isCursorLocked = true;

    void Start()
    {
        LockCursor(true); // Kunci kursor saat game dimulai
    }

    void Update()
    {
        HandleMovement();
        HandleMouseLook();
        HandleCursorLockToggle();
    }

    void HandleMovement()
    {
        float speedMultiplier = Input.GetKey(KeyCode.LeftShift) ? fastMoveMultiplier : 1f;

        Vector3 moveDirection = new Vector3(
            Input.GetAxis("Horizontal"), // A/D atau Arrow Left/Right
            0,
            Input.GetAxis("Vertical")  // W/S atau Arrow Up/Down
        );

        // Tambahkan kontrol naik/turun (Q = turun, E = naik)
        if (Input.GetKey(KeyCode.Q)) moveDirection.y -= 1;
        if (Input.GetKey(KeyCode.E)) moveDirection.y += 1;

        transform.position += transform.TransformDirection(moveDirection) * moveSpeed * speedMultiplier;
    }

    void HandleMouseLook()
    {
        if (!isCursorLocked) return;

        rotationX += Input.GetAxis("Mouse X") * mouseSensitivity;
        rotationY -= Input.GetAxis("Mouse Y") * mouseSensitivity;
        rotationY = Mathf.Clamp(rotationY, -90f, 90f);

        transform.rotation = Quaternion.Euler(rotationY, rotationX, 0);
    }

    void HandleCursorLockToggle()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            isCursorLocked = !isCursorLocked;
            LockCursor(isCursorLocked);
        }
    }

    void LockCursor(bool shouldLock)
    {
        Cursor.lockState = shouldLock ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !shouldLock;
    }
}
