using UnityEngine;

public class Coin : MonoBehaviour
{
    [Header("회전 및 크기 변화 설정")]
    public float rotateSpeed = 120f;
    public float pulseSpeed = 3.5f;
    public float pulseAmount = 0.2f; // 기본 크기 대비 ±20% 변동

    [Header("점수 설정")]
    public int scoreValue = 10;

    private Vector3 initialScale;

    void Start()
    {
        initialScale = transform.localScale;
    }

    void Update()
    {
        // 1. 혼자서 Y축 기준으로 계속 회전
        transform.Rotate(Vector3.up * rotateSpeed * Time.deltaTime, Space.World);

        // 2. 크기가 작아졌다 커졌다 반복 (Sin 파형 활용)
        float scaleMultiplier = 1f + Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;
        transform.localScale = initialScale * scaleMultiplier;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (GameManager.instance != null)
            {
                GameManager.instance.AddScore(scoreValue);
            }
            Destroy(gameObject);
        }
    }
}
