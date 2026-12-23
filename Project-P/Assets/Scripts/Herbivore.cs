using UnityEngine;

public enum MovementHabitat
{
    Land,
    Air,
    Water,
    Desert,
    Ice
}

public enum ReactionBehavior
{
    Flee,
    DefensiveCounterAttack,
    TerritorialAggro
}

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D), typeof(SpriteRenderer))]
public class Herbivore : MonoBehaviour
{
    [Header("1. 개체 기본 정보")]
    [SerializeField] protected string speciesName = "오리지널 초식동물";
    [SerializeField] protected int maxHealth = 3;
    [SerializeField] protected int scoreValue = 10;

    [Header("2. 서식지 및 이동 형태 (땅 / 공중 / 물 / 사막 / 얼음)")]
    [SerializeField] protected MovementHabitat habitat = MovementHabitat.Land;
    [SerializeField] protected float wanderSpeed = 1.8f;
    [SerializeField] protected float activeSpeed = 4.8f;
    [SerializeField] protected float detectRadius = 5.5f;
    [SerializeField] private float wanderInterval = 2.5f;

    [Tooltip("얼음 서식지 관성 미끄러짐 정도 (값이 작을수록 많이 미끄러짐)")]
    [SerializeField] private float iceTraction = 2.2f;
    [Tooltip("공중/물 서식지의 부유(출렁임) 진폭과 속도")]
    [SerializeField] private float floatAmplitude = 0.25f;
    [SerializeField] private float floatFrequency = 3.0f;

    [Header("3. 성향 및 반격 전투 설정")]
    [SerializeField] protected ReactionBehavior behavior = ReactionBehavior.Flee;
    [SerializeField] protected int attackDamage = 1;
    [SerializeField] protected float attackRange = 1.2f;
    [SerializeField] protected float attackCooldown = 1.2f;

    protected Rigidbody2D rb;
    protected Collider2D col;
    protected SpriteRenderer sr;
    protected Transform playerTransform;

    protected int currentHealth;
    protected bool isProvoked;
    private float biomeSpeedMultiplier = 1.0f;
    private bool onIceFloor;
    private Vector2 wanderDirection;
    private float wanderTimer;
    private float nextAttackTime;
    private float floatSeed;

    public string GetSpeciesName() => speciesName;
    public MovementHabitat GetHabitat() => habitat;
    public ReactionBehavior GetBehavior() => behavior;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        sr = GetComponent<SpriteRenderer>();

        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        currentHealth = maxHealth;
        floatSeed = Random.Range(0f, 10f);

        ApplyHabitatPhysics();
    }

    protected virtual void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }
        PickNewWanderDirection();
    }

    protected virtual void ApplyHabitatPhysics()
    {
        switch (habitat)
        {
            case MovementHabitat.Air:
                col.isTrigger = true;
                sr.sortingOrder = 10;
                break;
            case MovementHabitat.Water:
                col.isTrigger = false;
                sr.sortingOrder = 2;
                break;
            case MovementHabitat.Desert:
                wanderSpeed *= 0.85f;
                sr.sortingOrder = 2;
                break;
            case MovementHabitat.Ice:
                onIceFloor = true;
                sr.sortingOrder = 2;
                break;
            case MovementHabitat.Land:
            default:
                col.isTrigger = false;
                sr.sortingOrder = 2;
                break;
        }
    }

    public void OnEnterBiome(MovementHabitat zoneHabitat)
    {
        if (habitat == MovementHabitat.Air)
        {
            biomeSpeedMultiplier = 1.0f;
            return;
        }

        biomeSpeedMultiplier = (habitat == zoneHabitat) ? 1.0f : 0.6f;
        onIceFloor = (habitat == MovementHabitat.Ice || zoneHabitat == MovementHabitat.Ice);
    }

    public void OnExitBiome()
    {
        biomeSpeedMultiplier = 1.0f;
        onIceFloor = (habitat == MovementHabitat.Ice);
    }

    protected virtual void FixedUpdate()
    {
        Vector2 desiredVelocity = CalculateDesiredVelocity() * biomeSpeedMultiplier;

        if ((habitat == MovementHabitat.Air || habitat == MovementHabitat.Water) && desiredVelocity.sqrMagnitude > 0.01f)
        {
            Vector2 perp = new Vector2(-desiredVelocity.y, desiredVelocity.x).normalized;
            float wave = Mathf.Sin((Time.time + floatSeed) * floatFrequency) * floatAmplitude;
            desiredVelocity += perp * wave;
        }

        if (onIceFloor)
        {
            rb.linearVelocity = Vector2.Lerp(rb.linearVelocity, desiredVelocity, iceTraction * Time.fixedDeltaTime);
        }
        else
        {
            rb.linearVelocity = desiredVelocity;
        }
    }

    protected virtual Vector2 CalculateDesiredVelocity()
    {
        if (playerTransform != null)
        {
            float distance = Vector2.Distance(transform.position, playerTransform.position);

            bool shouldAttack = (behavior == ReactionBehavior.DefensiveCounterAttack && isProvoked && distance <= detectRadius * 1.4f)
                             || (behavior == ReactionBehavior.TerritorialAggro && distance <= detectRadius);

            if (shouldAttack)
            {
                return ChaseAndAttackPlayer(distance);
            }

            if (distance <= detectRadius)
            {
                return GetFleeVelocity();
            }
        }

        return GetWanderVelocity();
    }

    protected virtual Vector2 ChaseAndAttackPlayer(float distance)
    {
        Vector2 toPlayer = ((Vector2)playerTransform.position - (Vector2)transform.position).normalized;

        if (distance <= attackRange)
        {
            TryAttackPlayer();
            return Vector2.zero;
        }

        return toPlayer * activeSpeed;
    }

    protected virtual void TryAttackPlayer()
    {
        if (Time.time < nextAttackTime || playerTransform == null) return;

        nextAttackTime = Time.time + attackCooldown;
        if (playerTransform.TryGetComponent<PlayerHealth>(out var playerHealth))
        {
            playerHealth.TakeDamage(attackDamage, speciesName);
        }
    }

    protected virtual Vector2 GetFleeVelocity()
    {
        Vector2 fleeDir = ((Vector2)transform.position - (Vector2)playerTransform.position).normalized;
        return fleeDir * activeSpeed;
    }

    protected virtual Vector2 GetWanderVelocity()
    {
        wanderTimer -= Time.fixedDeltaTime;
        if (wanderTimer <= 0f)
        {
            PickNewWanderDirection();
        }
        return wanderDirection * wanderSpeed;
    }

    private void PickNewWanderDirection()
    {
        wanderTimer = wanderInterval;
        wanderDirection = Random.value > 0.25f ? Random.insideUnitCircle.normalized : Vector2.zero;
    }

    public virtual void TakeDamage(int amount)
    {
        currentHealth -= amount;
        isProvoked = true;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    protected virtual void Die()
    {
        Debug.Log($"[{speciesName}] 사냥 완료! (+{scoreValue}점)");
        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = behavior == ReactionBehavior.Flee ? Color.yellow : Color.red;
        Gizmos.DrawWireSphere(transform.position, detectRadius);

        if (behavior != ReactionBehavior.Flee)
        {
            Gizmos.color = new Color(1f, 0.3f, 0f, 0.8f);
            Gizmos.DrawWireSphere(transform.position, attackRange);
        }
    }
}
