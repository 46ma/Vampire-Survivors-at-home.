using UnityEngine;

public class AttackHitbox : MonoBehaviour
{
    [SerializeField] private WeaponData weaponData;
    [HideInInspector] public int currentBonusDamage = 0;

    private Transform playerTransform;

    private void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            EnemyHealth enemyHealth = collision.GetComponent<EnemyHealth>();

            if (enemyHealth != null)
            {
                Vector3 sourcePos = playerTransform != null ? playerTransform.position : transform.position;

                enemyHealth.TakeDamage(weaponData , sourcePos , currentBonusDamage);
            }
        }
    }
}
