using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Bullet2D : MonoBehaviour
{
    [Header("기관총 무기 정보")]
    public string weaponName = "표준 발칸포";
    [TextArea] public string weaponDesc = "균형 잡힌 연사력과 데미지를 가진 기본 기관총";
    public float fireCooldown = 0.08f;

    [Header("탄환 물리 성능")]
    public float muzzleSpeed = 95f;
    public float damage = 15f;
    public float lifeTime = 2.0f;

    [HideInInspector] public float shooterSpeed = 0f;
    [HideInInspector] public string ownerTag = "Player";

    private void Start()
    {
        float finalSpeed = shooterSpeed + muzzleSpeed;
        GetComponent<Rigidbody2D>().linearVelocity = transform.right * finalSpeed;
        Destroy(gameObject, lifeTime);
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
