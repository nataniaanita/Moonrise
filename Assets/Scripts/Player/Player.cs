using Cinemachine;
using UnityEngine;
using System.Collections;

public class Player : MonoBehaviour
{
    public Animator playerAnim;
    public Rigidbody playerRigid;
    public Transform playerTransform;
    public Transform cameraTransform;
    public PlayerStats playerStats;

    public float walkSpeed = 2f, runSpeed = 5f, rotateSpeed = 10f;
    public float gravity = 9.8f;
    public LayerMask groundLayer;

    private bool isWalking = false;
    private bool isGrounded;
    private bool isAiming = false;
    private Vector3 moveDirection = Vector3.zero;
    public CinemachineFreeLook playerFollowCamera;
    public CinemachineVirtualCamera playerAimCamera;


    public GameObject arrowPrefab;
    public Transform arrowSpawnPoint;
    private Transform bowTransform;


    void Start()
    {
        playerAnim.SetTrigger("Idle");

        if (playerRigid == null)
            playerRigid = GetComponent<Rigidbody>();

        if (cameraTransform == null)
            cameraTransform = Camera.main.transform;
    }

    void FixedUpdate()
    {
        if (UIManager.isUIOpen)
        {
            playerRigid.velocity = Vector3.zero;
            return;
        }

        HandleMovement();
        ApplyGravity();
    }

    void Update()
    {
        if (UIManager.isUIOpen)
            return;

        if (Input.GetKeyDown(KeyCode.LeftControl))
        {
            isWalking = !isWalking;
        }

        if (Input.GetKeyDown(KeyCode.K))
        {
            playerStats.TakeDamage(20);
        }

        HandleAiming();
        HandleAnimations();
    }

    void HandleAiming()
    {
        if (Inventory.instance.IsWeaponEquipped("BOW"))
        {
            if (bowTransform == null)
            {
                bowTransform = GameObject.FindWithTag("Bow")?.transform;
            }

            if (Input.GetMouseButtonDown(1))
            {
                isAiming = true;
                playerAnim.SetBool("Aiming", true);

                playerFollowCamera.enabled = false;
                playerAimCamera.Priority = 10;
            }
            else if (Input.GetMouseButtonUp(1))
            {
                isAiming = false;
                playerAnim.SetBool("Aiming", false);

                playerFollowCamera.enabled = true;
                playerAimCamera.Priority = 0;
            }

            if (isAiming && Input.GetMouseButtonDown(0))
            {
                StartCoroutine(ShootArrow());
            }
        }
    }

    IEnumerator ShootArrow()
    {
        Debug.Log("Shooting arrow...");

        playerAnim.SetBool("Shooting", true);
        GameObject arrow = Instantiate(arrowPrefab, arrowSpawnPoint.position, arrowSpawnPoint.rotation);
        Physics.IgnoreCollision(arrow.GetComponent<Collider>(), GetComponent<Collider>());
        Rigidbody arrowRb = arrow.GetComponent<Rigidbody>();
        arrowRb.AddForce(transform.forward * 25f, ForceMode.Impulse);

        yield return new WaitForSeconds(0.5f);

        playerAnim.SetBool("Shooting", false);
    }

    void HandleMovement()
    {
        float speed = isAiming ? walkSpeed * 0.5f : (isWalking ? walkSpeed : runSpeed);

        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        Transform activeCameraTransform = isAiming ? playerAimCamera.transform : Camera.main.transform;

        Vector3 forward = activeCameraTransform.forward;
        Vector3 right = activeCameraTransform.right;

        forward.y = 0;
        right.y = 0;
        forward.Normalize();
        right.Normalize();

        Vector3 desiredMoveDirection = forward * moveZ + right * moveX;

        if (desiredMoveDirection != Vector3.zero)
        {
            if (!isAiming)
            {
                // Kalau tidak sedang aiming, player bisa auto-rotate ke arah gerakan
                Quaternion targetRotation = Quaternion.LookRotation(desiredMoveDirection);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotateSpeed * Time.deltaTime);
            }
            else
            {
                // Kalau sedang aiming, player tetap menghadap depan tapi bisa strafe
                transform.rotation = Quaternion.Euler(0, activeCameraTransform.rotation.eulerAngles.y, 0);
            }
        }

        Vector3 movement = desiredMoveDirection * speed;
        movement.y = playerRigid.velocity.y;

        playerRigid.velocity = movement;
    }


    void ApplyGravity()
    {
        isGrounded = Physics.Raycast(transform.position, Vector3.down, 1.1f, groundLayer);

        if (!isGrounded)
        {
            playerRigid.velocity += Vector3.down * gravity * Time.fixedDeltaTime;
        }
    }

    void HandleAnimations()
    {


        if (playerRigid.velocity.magnitude > 0.1f)
        {
            if (isWalking)
            {
                SetAnimationState("Walk");
            }
            else
            {
                SetAnimationState("Run");
            }
        }
        else
        {
            SetAnimationState("Idle");
        }
    }

    void SetAnimationState(string state)
    {
        playerAnim.ResetTrigger("Idle");
        playerAnim.ResetTrigger("Walk");
        playerAnim.ResetTrigger("Run");

        playerAnim.SetTrigger(state);
    }

    public bool IsMoving()
    {
        return playerRigid.velocity.magnitude > 0.1f;
    }
}
