using UnityEngine;
using System.Collections;

public class DamageZone : MonoBehaviour
{
    [Header("Zone Settings")]
    public float baseRadius = 1.5f;
    public float duration = 4f;
    public float tickRate = 0.5f;

    [Header("Visual")]
    public Transform zoneVisual;

    private WeaponData weaponData;
    private int finalDamage;
    private float currentRadius;
    private Vector3 initialScale;

    private void Awake()
    {
        if (zoneVisual != null) initialScale = zoneVisual.localScale;
    }

    public void Setup(WeaponData data, int bDamage, float bArea)
    {
        weaponData = data;
        finalDamage = bDamage;
        currentRadius = baseRadius + bArea;

        if (zoneVisual != null)
        {
            float safeBaseRadius = Mathf.Max(baseRadius, 0.1f);
            float ratio = currentRadius / safeBaseRadius;
            zoneVisual.localScale = initialScale * ratio;
        }

        StartCoroutine(DamageTickRoutine());

        Destroy(gameObject, duration);
    }

    private IEnumerator DamageTickRoutine()
    {
        while (true)
        {
            Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(transform.position, currentRadius);
            foreach (Collider2D hit in hitEnemies)
            {
                if (hit.CompareTag("Enemy"))
                {
                    EnemyHealth enemyHp = hit.GetComponent<EnemyHealth>();
                    if (enemyHp != null)
                    {
                        enemyHp.TakeDamage(weaponData, transform.position, finalDamage);
                    }
                }
            }
            yield return new WaitForSeconds(tickRate);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, baseRadius);
    }
}
