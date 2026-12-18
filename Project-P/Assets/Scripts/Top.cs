using UnityEngine;

public class Top : MonoBehaviour
{
    [Header("Top (Square) Animation Settings")]
    [Tooltip("엔진 진동 및 주행 바운스 세기")]
    public float bounceAmount = 0.03f;

    [Tooltip("진동 속도")]
    public float bounceFrequency = 18f;

    [Tooltip("가속 시 차체 상단이 앞뒤로 살짝 쏠리는 각도")]
    public float tiltAngle = 3f;

    private Vector3 initialLocalPos;
    private Quaternion initialLocalRot;
    private float timer;

    private void Awake()
    {
        initialLocalPos = transform.localPosition;
        initialLocalRot = transform.localRotation;
    }

    public void UpdatePart(float normalizedSpeed, float speedRatio)
    {
        float freq = Mathf.Lerp(8f, bounceFrequency, speedRatio);
        float amp = Mathf.Lerp(bounceAmount * 0.25f, bounceAmount, speedRatio);
        timer += Time.deltaTime * freq;

        float offsetY = Mathf.Sin(timer) * amp;
        transform.localPosition = initialLocalPos + new Vector3(0f, offsetY, 0f);

        float targetZ = -Mathf.Abs(normalizedSpeed) * tiltAngle;
        Quaternion targetRot = initialLocalRot * Quaternion.Euler(0f, 0f, targetZ);
        transform.localRotation = Quaternion.Lerp(transform.localRotation, targetRot, Time.deltaTime * 10f);
    }
}
