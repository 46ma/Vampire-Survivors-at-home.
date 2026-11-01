using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    private EnemyData enemyData;

    private void Start()
    {
        EnemyHealth health = GetComponent<EnemyHealth>();

        if (health != null) enemyData = health.EnemyData;

    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (enemyData == null) return;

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
