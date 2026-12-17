using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("추적 대상")]
    public Transform target; // Player 오브젝트 연결

    [Header("카메라 위치 및 부드러움 설정")]
    public Vector3 offset = new Vector3(0f, 8f, -7f);
    public float smoothSpeed = 8f;

    void LateUpdate()
    {
        if (target == null) return;

        // 목표 위치 계산 후 부드럽게 이동
        Vector3 desiredPosition = target.position + offset;
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);

        // 항상 플레이어를 바라보도록 각도 유지
        transform.LookAt(target.position + Vector3.up * 0.5f);
    }
}
