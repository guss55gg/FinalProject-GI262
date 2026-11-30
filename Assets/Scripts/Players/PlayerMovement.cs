using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Animator))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private Rigidbody rb;
    [SerializeField] private Animator animator;

    [Header("Camera")]
    [SerializeField] private Transform cameraTransform;

    [Header("Movement Settings")]
    [SerializeField] private float speed = 5f;
    [SerializeField] private float rotationSpeed = 10f;

    [Header("Combat")]
    [SerializeField] private WeaponHitbox weaponHitbox;

    private Vector2 moveInput;
    private Vector3 moveDirection;

    private readonly int isMovingParam =
        Animator.StringToHash("IsMoving");

    private readonly int attackParam =
        Animator.StringToHash("Attack");

    void Start()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody>();

        if (animator == null)
            animator = GetComponent<Animator>();

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;
        rb.constraints = RigidbodyConstraints.FreezeRotation;

        rb.interpolation = RigidbodyInterpolation.Interpolate;

        animator.applyRootMotion = false;

        animator.Play("Idle", 0, 0f);
    }

    void Update()
    {
        ReadInput();
        UpdateMoveDirection();
        UpdateAnimation();
        HandleAttack();
    }

    void FixedUpdate()
    {
        Move();
        Look();
    }

    void ReadInput()
    {
        moveInput = Vector2.zero;

        if (Keyboard.current == null)
            return;

        if (Keyboard.current.wKey.isPressed)
            moveInput.y += 1;

        if (Keyboard.current.sKey.isPressed)
            moveInput.y -= 1;

        if (Keyboard.current.aKey.isPressed)
            moveInput.x -= 1;

        if (Keyboard.current.dKey.isPressed)
            moveInput.x += 1;

        moveInput = Vector2.ClampMagnitude(moveInput, 1f);
    }

    void UpdateMoveDirection()
    {
        Vector3 input = new Vector3(moveInput.x, 0f, moveInput.y);
        if (cameraTransform != null)
            input = Quaternion.Euler(0f, cameraTransform.eulerAngles.y, 0f) * input;

        moveDirection = input;
    }

    void Move()
    {
        Vector3 newPosition = rb.position
            + moveDirection * speed * Time.fixedDeltaTime;

        rb.MovePosition(newPosition);
    }

    void Look()
    {
        if (moveDirection.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(moveDirection);

            rb.MoveRotation(
                Quaternion.Slerp(
                    rb.rotation,
                    targetRotation,
                    rotationSpeed * Time.fixedDeltaTime
                )
            );
        }
    }

    void UpdateAnimation()
    {
        bool isMoving = moveInput.sqrMagnitude > 0.01f;

        animator.SetBool(isMovingParam, isMoving);
    }

    void HandleAttack()
    {
        if (Mouse.current == null)
            return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            animator.SetTrigger(attackParam);
        }
    }

    public void EnableWeaponHitbox()
    {
        weaponHitbox.EnableHitbox();
    }

    public void DisableWeaponHitbox()
    {
        weaponHitbox.DisableHitbox();
    }
}