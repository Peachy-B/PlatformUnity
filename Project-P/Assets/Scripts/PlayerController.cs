using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("이동 설정")]
    [SerializeField] private float moveSpeed = 6f;

    [Header("발사 설정")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireCooldown = 0.25f;

    private InputAction moveAction;
    private InputAction fireAction;
    private InputAction pointerAction;

    private Rigidbody2D rb;
    private Camera mainCamera;
    private Vector2 moveInput;
    private float nextFireTime;
    private float environmentSpeedMultiplier = 1.0f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        mainCamera = Camera.main;

        moveAction = new InputAction("Move", InputActionType.Value);
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");

        fireAction = new InputAction("Fire", InputActionType.Button, "<Mouse>/leftButton");
        pointerAction = new InputAction("Pointer", InputActionType.Value, "<Mouse>/position");

        fireAction.performed += OnFirePerformed;
    }

    public void SetEnvironmentSpeedMultiplier(float multiplier)
    {
        environmentSpeedMultiplier = multiplier;
    }

    private void OnEnable()
    {
        moveAction.Enable();
        fireAction.Enable();
        pointerAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
        fireAction.Disable();
        pointerAction.Disable();
    }

    private void Update()
    {
        moveInput = moveAction.ReadValue<Vector2>();
        AimAtMouse();
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = moveInput.normalized * (moveSpeed * environmentSpeedMultiplier);
    }

    private void AimAtMouse()
    {
        if (mainCamera == null) return;

        Vector2 screenPos = pointerAction.ReadValue<Vector2>();
        Vector3 worldPos = mainCamera.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, -mainCamera.transform.position.z));
        Vector2 direction = (Vector2)worldPos - (Vector2)transform.position;

        if (direction.sqrMagnitude > 0.001f)
        {
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }
    }

    private void OnFirePerformed(InputAction.CallbackContext context)
    {
        if (Time.time < nextFireTime || bulletPrefab == null) return;

        nextFireTime = Time.time + fireCooldown;
        Vector3 spawnPos = firePoint != null ? firePoint.position : transform.position;
        Instantiate(bulletPrefab, spawnPos, transform.rotation);
    }

    private void OnDestroy()
    {
        fireAction.performed -= OnFirePerformed;
        moveAction.Dispose();
        fireAction.Dispose();
        pointerAction.Dispose();
    }
}
