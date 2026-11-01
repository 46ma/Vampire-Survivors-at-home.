using UnityEngine;
using System.Collections;

public class AuraWeaponController : MonoBehaviour
{
    [Header("Weapon Settings")]
    public WeaponData weaponData;
    [HideInInspector] public int bonusDamage = 0;
    [HideInInspector] public float bonusCooldown = 0f;
    [HideInInspector] public float bonusArea = 0;

    [Header("Aura Settings")]
    public float baseRadius = 2f;
    public float baseTickRate = 0.5f;

    [Header("Visual")]
    public Transform auraVisual;
    public GameObject hitVFXPrefab;

    private PlayerWeaponsStats weaponStats;
    private Vector3 initialVisualScale;

    private void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) weaponStats = player.GetComponent<PlayerWeaponsStats>();

        if (auraVisual != null) initialVisualScale = auraVisual.localScale;

        StartCoroutine(AuraDamageRoutine());
    }

    private IEnumerator AuraDamageRoutine()
    {
        while (true)
        {
            float currentTickRate = Mathf.Max(baseTickRate - bonusCooldown, 0.1f);
            if (weaponStats != null) currentTickRate *= (1f - weaponStats.cooldownReduction);
            currentTickRate = Mathf.Max(currentTickRate, 0.05f);

            float currentRadius = baseRadius + bonusArea;

            if (auraVisual != null)
            {
                float safeBaseRadius = Mathf.Max(baseRadius, 0.1f);
                float scaleRatio = currentRadius / safeBaseRadius;
                auraVisual.localScale = initialVisualScale * scaleRatio;
            }

            Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(transform.position, currentRadius);
            foreach (Collider2D hit in hitEnemies)
            {
                if (hit.CompareTag("Enemy"))
                {
                    EnemyHealth enemyHp = hit.GetComponent<EnemyHealth>();
                    if (enemyHp != null)
                    {
                        enemyHp.TakeDamage(weaponData, transform.position, bonusDamage);

                        if (hitVFXPrefab != null)
                        {
                            Instantiate(hitVFXPrefab, hit.transform.position, Quaternion.identity);
                        }
                    }
                }
            }

            yield return new WaitForSeconds(currentTickRate);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        float radius = baseRadius + bonusArea;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
