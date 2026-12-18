using UnityEngine;

public class Bottom : MonoBehaviour
{
    [Header("Bottom (Square) Suspension Settings")]
    [Tooltip("서스펜션 위아래 출렁임 크기")]
    public float suspensionBounce = 0.025f;

    [Tooltip("서스펜션 진동 속도")]
    public float suspensionFrequency = 16f;

    [Tooltip("속도에 따른 차체 눌림(Squash) 효과 크기")]
    public float squashAmount = 0.04f;

    private Vector3 initialLocalPos;
    private Vector3 initialLocalScale;
    private float timer;

    private void Awake()
    {
        initialLocalPos = transform.localPosition;
        initialLocalScale = transform.localScale;
    }

    public void UpdatePart(float normalizedSpeed, float speedRatio)
    {
        float freq = Mathf.Lerp(6f, suspensionFrequency, speedRatio);
        float amp = Mathf.Lerp(suspensionBounce * 0.2f, suspensionBounce, speedRatio);
        timer += Time.deltaTime * freq;

        float offsetY = Mathf.Cos(timer) * amp;
        transform.localPosition = initialLocalPos + new Vector3(0f, offsetY, 0f);

        float squash = speedRatio * squashAmount;
        Vector3 targetScale = new Vector3(
            initialLocalScale.x + squash,
            initialLocalScale.y - squash * 0.5f,
            initialLocalScale.z
        );
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.deltaTime * 10f);
    }
}
