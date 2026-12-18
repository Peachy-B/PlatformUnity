using UnityEngine;

public class Window : MonoBehaviour
{
    [Header("Window (Triangle) Effect Settings")]
    [Tooltip("차체 흔들림에 반응하는 미세 지연 진동")]
    public float rattleAmount = 0.015f;

    [Tooltip("주행 속도에 따른 유리창 반짝임(명도 변화) 사용 여부")]
    public bool enableGlint = true;

    private Vector3 initialLocalPos;
    private SpriteRenderer spriteRenderer;
    private Color initialColor;
    private float timer;

    private void Awake()
    {
        initialLocalPos = transform.localPosition;
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            initialColor = spriteRenderer.color;
        }
    }

    public void UpdatePart(float normalizedSpeed, float speedRatio)
    {
        timer += Time.deltaTime * Mathf.Lerp(10f, 22f, speedRatio);
        float rattleY = Mathf.Sin(timer - 0.5f) * rattleAmount * speedRatio;
        transform.localPosition = initialLocalPos + new Vector3(0f, rattleY, 0f);

        if (enableGlint && spriteRenderer != null)
        {
            float glint = (Mathf.Sin(Time.time * 4f) * 0.5f + 0.5f) * 0.15f * speedRatio;
            spriteRenderer.color = Color.Lerp(initialColor, Color.white, glint);
        }
    }
}
