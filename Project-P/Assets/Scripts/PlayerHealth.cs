using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 5;
    private int currentHealth;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int amount, string attackerName)
    {
        currentHealth = Mathf.Max(0, currentHealth - amount);
        Debug.Log($"플레이어 피격! 공격자: [{attackerName}], 피해량: {amount}, 남은 체력: {currentHealth}/{maxHealth}");

        if (currentHealth <= 0)
        {
            Debug.Log("플레이어가 쓰러졌습니다!");
        }
    }
}
