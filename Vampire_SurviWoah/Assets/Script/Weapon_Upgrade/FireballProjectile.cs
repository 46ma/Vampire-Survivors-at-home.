using UnityEngine;

public class FireballProjectile : MonoBehaviour , IProjectile
{
    [Header("Settings")]
    public float speed = 5f;
    public float explosionRadius = 2f;
    public GameObject explosionEffect;

    private Transform target;
    private WeaponData weaponData;
    private int currentBonusDamage;

    public void Setup(Transform targetEnemy, WeaponData data, int bonusDamage)
    {
        target = targetEnemy;
        weaponData = data;
        currentBonusDamage = bonusDamage;
    }

    private void Update()
    {
        if (target == null || !target.gameObject.activeInHierarchy)
        {
            Explode();
            return;
        }

        transform.position = Vector3.MoveTowards(transform.position, target.position, speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, target.position) < 0.2f)
        {
            Explode();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            Explode();
        }
    }

    private void Explode()
    {
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(transform.position, explosionRadius);

        foreach (Collider2D enemyCollider in hitEnemies)
        {
            if (enemyCollider.CompareTag("Enemy"))
            {
                EnemyHealth health = enemyCollider.GetComponent<EnemyHealth>();
                if (health != null)
                {
                    health.TakeDamage(weaponData, transform.position, currentBonusDamage);
                }
            }
        }

        if (explosionEffect != null)
        {
            Instantiate(explosionEffect, transform.position, Quaternion.identity);
        }

        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}
