using UnityEngine;
using UnityEngine.InputSystem;

public class Car : MonoBehaviour
{
    [Header("Movement Settings")]
    [Tooltip("자동차의 X축 이동 속도")]
    public float moveSpeed = 5f;

    [Header("Input Settings")]
    [Tooltip("비워두면 A/D, 좌우 화살표, 게임패드 스틱이 자동으로 설정됩니다.")]
    public InputAction moveAction;

    private Rigidbody2D rb;
    private float moveX;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        // 인스펙터에서 별도로 바인딩하지 않은 경우 기본 좌우 이동 입력 자동 구성
        if (moveAction == null || moveAction.bindings.Count == 0)
        {
            moveAction = new InputAction("Move", InputActionType.Value);

            moveAction.AddCompositeBinding("1DAxis")
                .With("Negative", "<Keyboard>/a")
                .With("Positive", "<Keyboard>/d");

            moveAction.AddCompositeBinding("1DAxis")
                .With("Negative", "<Keyboard>/leftArrow")
                .With("Positive", "<Keyboard>/rightArrow");

            moveAction.AddBinding("<Gamepad>/leftStick/x");
            moveAction.AddBinding("<Gamepad>/dpad/x");
        }
    }

    private void OnEnable()
    {
        moveAction?.Enable();
    }

    private void OnDisable()
    {
        moveAction?.Disable();
    }

    private void Update()
    {
        moveX = moveAction != null ? moveAction.ReadValue<float>() : 0f;

        if (rb == null)
        {
            transform.Translate(Vector2.right * moveX * moveSpeed * Time.deltaTime);
        }
    }

    private void FixedUpdate()
    {
        if (rb != null)
        {
            rb.linearVelocity = new Vector2(moveX * moveSpeed, rb.linearVelocity.y);
        }
    }
}
