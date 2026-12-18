using UnityEngine;

public class BackWheel : MonoBehaviour
{
    [Header("BackWheel (Circle) Settings")]
    [Tooltip("바퀴 회전 배율")]
    public float rotationMultiplier = 180f;

    [Tooltip("출발 시 뒷바퀴 스쿼트(눌림) 정도")]
    public float squatAmount = 0.02f;

    private Vector3 initialLocalPos;

    private void Awake()
    {
        initialLocalPos = transform.localPosition;
    }

    public void UpdatePart(float currentSpeed, int facingDirection)
    {
        float effectiveSpeed = currentSpeed * facingDirection;
        transform.Rotate(0f, 0f, -effectiveSpeed * rotationMultiplier * Time.deltaTime);

        float speedRatio = Mathf.Clamp01(Mathf.Abs(currentSpeed) / 5f);
        Vector3 targetPos = initialLocalPos + new Vector3(0f, squatAmount * speedRatio, 0f);
        transform.localPosition = Vector3.Lerp(transform.localPosition, targetPos, Time.deltaTime * 12f);
    }
}
