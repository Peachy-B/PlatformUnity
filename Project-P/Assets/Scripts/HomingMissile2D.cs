using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class HomingMissile2D : MonoBehaviour
{
    [Header("미사일 무기 정보")]
    public string weaponName = "표준 단거리 미사일";
    [TextArea] public string weaponDesc = "빠른 재장전과 준수한 유도력을 가진 기본 미사일";
    public float fireCooldown = 2.5f;

    [Header("미사일 성능")]
    public float speed = 65f;
    public float turnSpeed = 160f;
    public float damage = 60f;
    public float lifeTime = 6f;

    [Header("회피 판정 조건")]
    public float flareDetectRadius = 15f;
    public float highGEvadeAngularSpeed = 135f;

    [HideInInspector] public float shooterSpeed = 0f;
    [HideInInspector] public Transform target;
    [HideInInspector] public string ownerTag = "Player";

    private Rigidbody2D rb;
    private bool isGuidanceLost = false;
    private float actualSpeed;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        actualSpeed = Mathf.Max(speed, shooterSpeed + 35f);
        Destroy(gameObject, lifeTime);
    }

    private void FixedUpdate()
    {
        if (!isGuidanceLost && target != null)
        {
            CheckEvadeConditions();
        }

        if (!isGuidanceLost && target != null)
        {
            Vector2 dir = ((Vector2)target.position - rb.position).normalized;
            float targetAngle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            float newAngle = Mathf.MoveTowardsAngle(rb.rotation, targetAngle, turnSpeed * Time.fixedDeltaTime);
            rb.MoveRotation(newAngle);
        }

        rb.linearVelocity = transform.right * actualSpeed;
    }

    private void CheckEvadeConditions()
    {
        Flare2D[] flares = FindObjectsByType<Flare2D>(FindObjectsSortMode.None);
        foreach (var flare in flares)
        {
            if (Vector2.Distance(transform.position, flare.transform.position) <= flareDetectRadius)
            {
                LoseGuidance("플레어 기만 성공!");
                return;
            }
        }

        float distToTarget = Vector2.Distance(transform.position, target.position);
        if (distToTarget < 22f)
        {
            var playerCombat = target.GetComponent<PlayerCombat2D>();
            if (playerCombat != null && playerCombat.CurrentTurnRate >= highGEvadeAngularSpeed)
            {
                LoseGuidance("고곡률 급선회 회피 성공!");
            }
        }
    }

    private void LoseGuidance(string reason)
    {
        isGuidanceLost = true;
        target = null;
        var sr = GetComponent<SpriteRenderer>();
        if (sr != null) sr.color = Color.gray;

        if (ownerTag == "Enemy")
        {
            PlayerCombat2D.ShowStatusMessage(reason);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(ownerTag)) return;

        var enemy = other.GetComponentInParent<EnemyAircraft2D>();
        if (enemy != null && ownerTag == "Player")
        {
            enemy.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }

        var player = other.GetComponentInParent<PlayerCombat2D>();
        if (player != null && ownerTag == "Enemy")
        {
            player.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}
