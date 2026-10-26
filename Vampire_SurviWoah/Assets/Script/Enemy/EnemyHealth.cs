using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int maxHp = 10;
    private int currentHp;

    [Header("Visual Effects")]
    [SerializeField] private HitEffect hitEffect;

    private void OnEnable()
    {
        currentHp = maxHp;
    }

    public void TakeDamage(int damage)
    {
        currentHp -= damage;

        // Play flash effect
        if (hitEffect != null) hitEffect.Flash();

        if (currentHp <= 0) Die();
    }
    
    private void Die()
    {
        gameObject.SetActive(false);
    }
}
