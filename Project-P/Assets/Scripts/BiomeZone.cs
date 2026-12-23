using UnityEngine;

[RequireComponent(typeof(Collider2D), typeof(SpriteRenderer))]
public class BiomeZone : MonoBehaviour
{
    [Header("구역 환경 설정")]
    [SerializeField] private MovementHabitat zoneHabitat = MovementHabitat.Desert;
    [SerializeField] private float playerSpeedMultiplier = 1.0f;

    private void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // 플레이어가 구역에 들어왔을 때 이동 속도 보정 적용
        if (other.CompareTag("Player") && other.TryGetComponent<PlayerController>(out var player))
        {
            player.SetEnvironmentSpeedMultiplier(playerSpeedMultiplier);
        }

        // 초식동물이 구역에 들어왔을 때 지형 적응/감속 판정
        if (other.TryGetComponent<Herbivore>(out var herbivore))
        {
            herbivore.OnEnterBiome(zoneHabitat);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") && other.TryGetComponent<PlayerController>(out var player))
        {
            player.SetEnvironmentSpeedMultiplier(1.0f);
        }

        if (other.TryGetComponent<Herbivore>(out var herbivore))
        {
            herbivore.OnExitBiome();
        }
    }
}
