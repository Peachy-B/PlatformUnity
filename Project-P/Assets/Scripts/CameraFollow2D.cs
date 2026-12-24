using UnityEngine;

public class CameraFollow2D : MonoBehaviour
{
    [Header("추적 대상")]
    [SerializeField] private Transform target;

    [Header("카메라 설정")]
    [SerializeField] private Vector3 offset = new Vector3(4f, 1.5f, -10f);
    [SerializeField] private float smoothTime = 0.12f; // 반응 속도 (낮을수록 즉각 추적)

    private Vector3 currentVelocity = Vector3.zero;

    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition = target.position + offset;
        desiredPosition.y = Mathf.Max(desiredPosition.y, 0f);

        // Lerp 대신 SmoothDamp를 사용하여 선회/가속 시에도 일정한 감쇠로 부드럽게 추적
        transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref currentVelocity, smoothTime);
    }
}
