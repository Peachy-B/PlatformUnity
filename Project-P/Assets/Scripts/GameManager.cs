using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("스폰 설정 (오리지널 및 바리에이션 프리팹 등록)")]
    [SerializeField] private GameObject[] animalPrefabs;
    [SerializeField] private Vector2 spawnAreaMin = new Vector2(-8f, -4.5f);
    [SerializeField] private Vector2 spawnAreaMax = new Vector2(8f, 4.5f);
    [SerializeField] private int initialSpawnCount = 8;
    [SerializeField] private float respawnInterval = 3f;

    public int Score { get; private set; }
    private float spawnTimer;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        for (int i = 0; i < initialSpawnCount; i++)
        {
            SpawnRandomAnimal();
        }
    }

    private void Update()
    {
        spawnTimer += Time.deltaTime;
        if (spawnTimer >= respawnInterval)
        {
            spawnTimer = 0f;
            SpawnRandomAnimal();
        }
    }

    public void SpawnRandomAnimal()
    {
        if (animalPrefabs == null || animalPrefabs.Length == 0) return;

        int index = Random.Range(0, animalPrefabs.Length);
        Vector2 randomPos = new Vector2(
            Random.Range(spawnAreaMin.x, spawnAreaMax.x),
            Random.Range(spawnAreaMin.y, spawnAreaMax.y)
        );

        Instantiate(animalPrefabs[index], randomPos, Quaternion.identity);
    }

    public void AddScore(int points, string speciesName)
    {
        Score += points;
        Debug.Log($"[{speciesName}] 사냥 성공! (+{points}점) | 현재 총점: {Score}");
    }
}
