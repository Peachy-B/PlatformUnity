using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class AirplaneController2D : MonoBehaviour
{
    [Header("비행기 데이터 에셋 (ScriptableObject)")]
    [SerializeField] private AirplaneDataSO planeData;

    [Header("지면 감지 설정")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Transform groundCheckPoint;
    [SerializeField] private float groundCheckRadius = 0.2f;

    private Rigidbody2D rb;
    private InputAction thrustAction;
    private InputAction pitchAction;

    private float currentSpeed;
    private bool isGrounded;
    private bool isThrusting;
    private float pitchInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        // 뉴 인풋 시스템: 코드 내장형 InputAction 생성
        thrustAction = new InputAction(name: "Thrust", type: InputActionType.Button, binding: "<Keyboard>/space");

        pitchAction = new InputAction(name: "Pitch", type: InputActionType.Value);
        pitchAction.AddCompositeBinding("1DAxis")
            .With("Positive", "<Keyboard>/upArrow")    // 위쪽 화살표: 기수 들기
            .With("Negative", "<Keyboard>/downArrow"); // 아래쪽 화살표: 기수 내리기
    }

    private void OnEnable()
    {
        thrustAction.Enable();
        pitchAction.Enable();
    }

    private void OnDisable()
    {
        thrustAction.Disable();
        pitchAction.Disable();
    }

    private void Start()
    {
        if (planeData == null)
        {
            Debug.LogError($"[{gameObject.name}] AirplaneDataSO가 할당되지 않았습니다! 인스펙터에서 데이터 에셋을 연결해주세요.");
            enabled = false;
            return;
        }

        currentSpeed = 0f;
        rb.gravityScale = 1f;
        rb.angularDamping = 2f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        // 이동과 회전 모두 부드럽게 보간되도록 강제 설정
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
    }

    private void Update()
    {
        // Update에서는 입력과 상태 체크, 속도 계산만 수행
        CheckGroundStatus();

        isThrusting = thrustAction.IsPressed();
        pitchInput = pitchAction.ReadValue<float>();

        HandleSpeed();
    }

    private void FixedUpdate()
    {
        // 물리 주기(FixedUpdate)에서 회전과 이동을 함께 처리해야 선회 시 떨림이 없음
        HandlePitchRotationPhysics();
        ApplyFlightPhysics();
    }

    private void CheckGroundStatus()
    {
        if (groundCheckPoint != null)
        {
            isGrounded = Physics2D.OverlapCircle(groundCheckPoint.position, groundCheckRadius, groundLayer);
        }
    }

    private void HandleSpeed()
    {
        if (isThrusting)
        {
            currentSpeed += planeData.acceleration * Time.deltaTime;
        }
        else
        {
            float decel = isGrounded ? planeData.dragOnGround : planeData.dragOnGround * 0.25f;
            currentSpeed -= decel * Time.deltaTime;
        }

        currentSpeed = Mathf.Clamp(currentSpeed, 0f, planeData.maxSpeed);
    }

    private void HandlePitchRotationPhysics()
    {
        if (!isGrounded || currentSpeed >= planeData.takeoffSpeed)
        {
            if (isGrounded && pitchInput < 0) return;

            float rotationAmount = pitchInput * planeData.pitchSpeed * Time.fixedDeltaTime;
            rb.MoveRotation(rb.rotation + rotationAmount);
        }
        else
        {
            // 저속 주행 시 수평 복귀도 물리 회전으로 부드럽게 처리
            float newAngle = Mathf.LerpAngle(rb.rotation, 0f, Time.fixedDeltaTime * 5f);
            rb.MoveRotation(newAngle);
        }
    }

    private void ApplyFlightPhysics()
    {
        Vector2 forwardVelocity = transform.right * currentSpeed;

        if (isGrounded && currentSpeed < planeData.takeoffSpeed)
        {
            rb.linearVelocity = new Vector2(forwardVelocity.x, rb.linearVelocity.y);
        }
        else
        {
            float speedRatio = Mathf.Clamp01(currentSpeed / planeData.takeoffSpeed);
            float liftSpeed = (currentSpeed >= planeData.takeoffSpeed) ? (planeData.liftPower * 2.5f) : (-5f * (1f - speedRatio));
            Vector2 finalVelocity = new Vector2(forwardVelocity.x, forwardVelocity.y + liftSpeed);

            if (isGrounded && finalVelocity.y < 0)
            {
                finalVelocity.y = 0f;
            }

            rb.linearVelocity = finalVelocity;
        }
    }
}
