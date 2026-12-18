using UnityEngine;

public class FrontWheel : MonoBehaviour
{
    [Header("FrontWheel (Circle) Settings")]
    [Tooltip("바퀴 회전 배율")]
    public float rotationMultiplier = 180f;

    [Tooltip("주행 시 노면 요철을 타는 미세한 바운스")]
    public float bumpAmount = 0.02f;

    private Vector3 initialLocalPos;
    private float bumpTimer;

    private void Awake()
    {
        initialLocalPos = transform.localPosition;
    }

    public void UpdatePart(float currentSpeed, int facingDirection)
    {
        float effectiveSpeed = currentSpeed * facingDirection;
        transform.Rotate(0f, 0f, -effectiveSpeed * rotationMultiplier * Time.deltaTime);

        float absSpeed = Mathf.Abs(currentSpeed);
        if (absSpeed > 0.05f)
        {
            bumpTimer += Time.deltaTime * absSpeed * 5f;
            float offsetY = Mathf.Abs(Mathf.Sin(bumpTimer)) * bumpAmount;
            transform.localPosition = initialLocalPos + new Vector3(0f, offsetY, 0f);
        }
        else
        {
            transform.localPosition = Vector3.Lerp(transform.localPosition, initialLocalPos, Time.deltaTime * 10f);
        }
    }
}
