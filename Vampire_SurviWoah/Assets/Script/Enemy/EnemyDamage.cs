using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    [Header("Stats")]
    [SerializeField] private EnemyData enemyData;

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(enemyData.DamageToPlayer);
            }
        }
    }

}
