using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCombat2D : MonoBehaviour
{
    [Header("장착 무장 프리팹")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private GameObject missilePrefab;
    [SerializeField] private GameObject flarePrefab;

    [Header("전투 설정")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float flareCooldown = 5.0f;
    [SerializeField] private float lockOnRange = 85f;

    public float CurrentTurnRate { get; private set; }
    public static int Score { get; private set; } = 0;

    private Rigidbody2D rb;
    private float currentHealth;
    private float lastAngle;
    private float gunTimer;
    private float missileTimer;
    private float flareTimer;

    private float currentGunCooldown = 0.08f;
    private float currentMissileCooldown = 2.5f;
    private string equippedGunName = "표준 발칸포";
    private string equippedMissileName = "표준 미사일";

    private InputAction fireGunAction;
    private InputAction fireMissileAction;
    private InputAction deployFlareAction;

    private static string statusMessage = "";
    private static float statusMessageTimer = 0f;

    public static void AddScore(int points) => Score += points;

    public static void ShowStatusMessage(string msg)
    {
        statusMessage = msg;
        statusMessageTimer = 2.5f;
    }

    // 출발 전 무장 선택 매니저에서 선택한 프리팹을 장착할 때 호출
    public void EquipWeapons(GameObject selectedGun, GameObject selectedMissile)
    {
        if (selectedGun != null) bulletPrefab = selectedGun;
        if (selectedMissile != null) missilePrefab = selectedMissile;
        RefreshWeaponSpecs();
    }

    private void RefreshWeaponSpecs()
    {
        if (bulletPrefab != null)
        {
            var b = bulletPrefab.GetComponent<Bullet2D>();
            if (b != null)
            {
                currentGunCooldown = b.fireCooldown;
                equippedGunName = b.weaponName;
            }
        }
        if (missilePrefab != null)
        {
            var m = missilePrefab.GetComponent<HomingMissile2D>();
            if (m != null)
            {
                currentMissileCooldown = m.fireCooldown;
                equippedMissileName = m.weaponName;
            }
        }
    }

    private void Awake()
    {
        gameObject.tag = "Player";
        rb = GetComponent<Rigidbody2D>();

        fireGunAction = new InputAction("FireGun", InputActionType.Button, "<Keyboard>/z");
        fireMissileAction = new InputAction("FireMissile", InputActionType.Button, "<Keyboard>/x");
        deployFlareAction = new InputAction("DeployFlare", InputActionType.Button, "<Keyboard>/c");
    }

    private void OnEnable()
    {
        fireGunAction.Enable();
        fireMissileAction.Enable();
        deployFlareAction.Enable();
    }

    private void OnDisable()
    {
        fireGunAction.Disable();
        fireMissileAction.Disable();
        deployFlareAction.Disable();
    }

    private void Start()
    {
        currentHealth = maxHealth;
        lastAngle = transform.eulerAngles.z;
        RefreshWeaponSpecs();
    }

    private void Update()
    {
        float currentAngle = transform.eulerAngles.z;
        float deltaAngle = Mathf.Abs(Mathf.DeltaAngle(lastAngle, currentAngle));
        CurrentTurnRate = deltaAngle / Mathf.Max(Time.deltaTime, 0.0001f);
        lastAngle = currentAngle;

        gunTimer -= Time.deltaTime;
        missileTimer -= Time.deltaTime;
        flareTimer -= Time.deltaTime;
        if (statusMessageTimer > 0f) statusMessageTimer -= Time.deltaTime;

        if (fireGunAction.IsPressed() && gunTimer <= 0f)
        {
            FireGun();
            gunTimer = currentGunCooldown;
        }

        if (fireMissileAction.WasPressedThisFrame() && missileTimer <= 0f)
        {
            FireMissile();
            missileTimer = currentMissileCooldown;
        }

        if (deployFlareAction.WasPressedThisFrame() && flareTimer <= 0f)
        {
            DeployFlare();
            flareTimer = flareCooldown;
        }
    }

    private float GetCurrentForwardSpeed()
    {
        if (rb == null) return 0f;
        return Mathf.Max(0f, Vector2.Dot(rb.linearVelocity, transform.right));
    }

    private void FireGun()
    {
        if (bulletPrefab == null) return;
        Vector3 spawnPos = transform.position + transform.right * 1.4f;
        GameObject bulletObj = Instantiate(bulletPrefab, spawnPos, transform.rotation);
        var bullet = bulletObj.GetComponent<Bullet2D>();
        if (bullet != null)
        {
            bullet.ownerTag = "Player";
            bullet.shooterSpeed = GetCurrentForwardSpeed();
        }
    }

    private void FireMissile()
    {
        if (missilePrefab == null) return;
        Transform target = FindNearestEnemy();
        Vector3 spawnPos = transform.position + transform.right * 1.2f - transform.up * 0.3f;
        GameObject missileObj = Instantiate(missilePrefab, spawnPos, transform.rotation);
        var missile = missileObj.GetComponent<HomingMissile2D>();
        if (missile != null)
        {
            missile.ownerTag = "Player";
            missile.shooterSpeed = GetCurrentForwardSpeed();
            missile.target = target;
        }

        ShowStatusMessage(target != null ? $"[{equippedMissileName}] 락온 발사!" : $"[{equippedMissileName}] 직진 발사");
    }

    private void DeployFlare()
    {
        if (flarePrefab == null) return;
        Vector3 spawnPos = transform.position - transform.right * 0.9f;
        Instantiate(flarePrefab, spawnPos, transform.rotation);
        ShowStatusMessage("플레어 사출!");
    }

    private Transform FindNearestEnemy()
    {
        EnemyAircraft2D[] enemies = FindObjectsByType<EnemyAircraft2D>(FindObjectsSortMode.None);
        Transform bestTarget = null;
        float minDist = lockOnRange;

        foreach (var enemy in enemies)
        {
            Vector2 toEnemy = enemy.transform.position - transform.position;
            float dist = toEnemy.magnitude;
            if (dist < minDist && Vector2.Dot(transform.right, toEnemy.normalized) > -0.2f)
            {
                minDist = dist;
                bestTarget = enemy.transform;
            }
        }
        return bestTarget;
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        ShowStatusMessage($"피격! 남은 내구도: {Mathf.Max(0, currentHealth):F0}");
        if (currentHealth <= 0f)
        {
            ShowStatusMessage("기체 격추됨! 상단 '무장 다시 선택하기'로 재출격하세요.");
            gameObject.SetActive(false);
        }
    }

    private void OnGUI()
    {
        GUIStyle hudStyle = new GUIStyle(GUI.skin.box) { fontSize = 14, alignment = TextAnchor.MiddleLeft };
        GUIStyle alertStyle = new GUIStyle(GUI.skin.label) { fontSize = 18, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        alertStyle.normal.textColor = Color.yellow;

        string missileReady = missileTimer <= 0f ? "준비 완료 [X]" : $"{missileTimer:F1}s";
        string flareReady = flareTimer <= 0f ? "준비 완료 [C]" : $"{flareTimer:F1}s";
        string evadeState = CurrentTurnRate >= 135f ? "★ 고곡률 회피 기동 중!" : $"{CurrentTurnRate:F0} deg/s";

        string hudText = $"격추 점수: {Score} 점  |  내구도: {currentHealth:F0}/{maxHealth:F0}\n" +
                         $"기관총({equippedGunName}) [Z Hold]  |  미사일({equippedMissileName}): {missileReady}\n" +
                         $"플레어: {flareReady}  |  선회 곡률: {evadeState}";

        GUI.Box(new Rect(Screen.width - 480, 20, 460, 80), hudText, hudStyle);

        if (statusMessageTimer > 0f)
        {
            GUI.Label(new Rect(Screen.width * 0.5f - 220, 90, 440, 40), statusMessage, alertStyle);
        }
    }
}
