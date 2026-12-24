using UnityEngine;

// 1. 적기 AI 스크립트
[RequireComponent(typeof(Rigidbody2D))]
public class EnemyAircraft2D : MonoBehaviour
{
    [Header("적기 스펙")]
    public float speed = 24f;
    public float turnSpeed = 75f;
    public float maxHealth = 45f;
    public float missileFireInterval = 5.5f;
    public float attackRange = 65f;

    [HideInInspector] public GameObject enemyMissilePrefab;

    private Rigidbody2D rb;
    private Transform playerTarget;
    private float currentHealth;
    private float fireTimer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        gameObject.tag = "Enemy";
    }

    private void Start()
    {
        currentHealth = maxHealth;
        fireTimer = Random.Range(2.5f, missileFireInterval);
        rb.gravityScale = 0f;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        var player = FindFirstObjectByType<PlayerCombat2D>();
        if (player != null) playerTarget = player.transform;
    }

    private void FixedUpdate()
    {
        if (playerTarget == null)
        {
            var player = FindFirstObjectByType<PlayerCombat2D>();
            if (player != null) playerTarget = player.transform;
            rb.linearVelocity = transform.right * speed;
            return;
        }

        Vector2 dir = ((Vector2)playerTarget.position - rb.position).normalized;
        float targetAngle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        float newAngle = Mathf.MoveTowardsAngle(rb.rotation, targetAngle, turnSpeed * Time.fixedDeltaTime);
        rb.MoveRotation(newAngle);
        rb.linearVelocity = transform.right * speed;

        fireTimer -= Time.fixedDeltaTime;
        float dist = Vector2.Distance(transform.position, playerTarget.position);
        if (fireTimer <= 0f && dist <= attackRange)
        {
            FireAtPlayer();
            fireTimer = missileFireInterval;
        }
    }

    private void FireAtPlayer()
    {
        if (enemyMissilePrefab == null || playerTarget == null) return;

        GameObject mObj = Instantiate(enemyMissilePrefab, transform.position + transform.right * 1.2f, transform.rotation);
        var missile = mObj.GetComponent<HomingMissile2D>();
        if (missile != null)
        {
            missile.ownerTag = "Enemy";
            missile.target = playerTarget;
            missile.speed = 40f;
            missile.turnSpeed = 120f;
        }
        PlayerCombat2D.ShowStatusMessage("경고! 적 유도 미사일 접근 중! [C: 플레어 / 급선회]");
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        if (currentHealth <= 0f)
        {
            PlayerCombat2D.AddScore(100);
            PlayerCombat2D.ShowStatusMessage("적기 격추! (+100점)");
            Destroy(gameObject);
        }
    }
}

// 2. 자동 적기 스포너 (출발 즉시 화면 전방 상공에 적기 생성)
public class EnemySpawner : MonoBehaviour
{
    [Header("스폰 설정")]
    public GameObject enemyPrefab;
    public GameObject missilePrefab;
    public float spawnInterval = 3.5f;
    public int maxEnemies = 4;
    public float spawnDistance = 22f; // 카메라 화면 안에 바로 나타나도록 설정

    private float timer = 0.5f;

    private void Update()
    {
        if (enemyPrefab == null) return;

        var player = FindFirstObjectByType<PlayerCombat2D>();
        if (player == null || !player.gameObject.activeInHierarchy) return;

        // 출발 버튼을 눌러 비행기 물리가 활성화된 상태인지 체크
        var rb = player.GetComponent<Rigidbody2D>();
        if (rb != null && !rb.simulated) return;

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            timer = spawnInterval;
            int currentCount = FindObjectsByType<EnemyAircraft2D>(FindObjectsSortMode.None).Length;
            if (currentCount < maxEnemies)
            {
                SpawnEnemy(player.transform);
            }
        }
    }

    private void SpawnEnemy(Transform playerTransform)
    {
        float randomY = Mathf.Clamp(playerTransform.position.y + Random.Range(2f, 10f), 4f, 50f);
        Vector3 spawnPos = new Vector3(playerTransform.position.x + spawnDistance, randomY, 0f);
        Quaternion spawnRot = Quaternion.Euler(0, 0, 180f);

        GameObject enemyObj = Instantiate(enemyPrefab, spawnPos, spawnRot);
        var enemyAI = enemyObj.GetComponent<EnemyAircraft2D>();
        if (enemyAI != null)
        {
            enemyAI.enemyMissilePrefab = missilePrefab;
        }
    }
}
