using UnityEngine;
using System.Collections;

public enum TargetingMode
{
    RandomEnemy,
    ClosestEnemy
}

public class RangedWeaponController : MonoBehaviour
{
    [Header("Weapon Settings")]
    public WeaponData weaponData;
    [HideInInspector] public int bonusDamage = 0;
    [HideInInspector] public float bonusCooldown = 0f;
    [HideInInspector] public int bonusProjectileCount = 0;

    [Header("Projectile Settings")]
    public GameObject projectilePrefab;
    public Transform firePoint;

    private PlayerWeaponsStats weaponStats;

    [Header("Visual")]
    public SpriteRenderer weaponSprite;

    public TargetingMode targetingMode = TargetingMode.ClosestEnemy;

    private void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) weaponStats = player.GetComponent<PlayerWeaponsStats>();

        if (weaponSprite == null) weaponSprite = GetComponent<SpriteRenderer>();

        StartCoroutine(ShootRoutine());
    }

    private IEnumerator ShootRoutine()
    {
        while (true)
        {
            float baseCd = weaponData != null ? weaponData.Cooldown : 1f;
            baseCd = Mathf.Max(baseCd - bonusCooldown, 0.1f);

            float actualCooldown = baseCd;
            if (weaponStats != null) actualCooldown = baseCd * (1f - weaponStats.cooldownReduction);
            actualCooldown = Mathf.Max(actualCooldown, 0.5f);

            yield return new WaitForSeconds(actualCooldown);

            int shotsToFire = 1 + bonusProjectileCount;

            for (int i = 0; i < shotsToFire; i++)
            {
                ShootTarget();

                if (shotsToFire > 1)
                    yield return new WaitForSeconds(0.1f);
            }
        }
    }

    private void ShootTarget()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        if (enemies.Length == 0) return;

        GameObject targetEnemy = null;

        if (targetingMode == TargetingMode.RandomEnemy)
        {
            targetEnemy = enemies[Random.Range(0, enemies.Length)];
        }
        else if (targetingMode == TargetingMode.ClosestEnemy)
        {
            float minDistance = Mathf.Infinity;
            Vector3 currentPos = transform.position;

            foreach (GameObject enemy in enemies)
            {
                float distance = Vector2.Distance(currentPos, enemy.transform.position);
                if (distance < minDistance)
                {
                    minDistance = distance;
                    targetEnemy = enemy;
                }
            }
        }

        if (targetEnemy == null) return;

        FaceTarget(targetEnemy.transform.position);

        if (projectilePrefab != null)
        {
            Vector3 spawnPos = firePoint != null ? firePoint.position : transform.position;
            GameObject proj = Instantiate(projectilePrefab, spawnPos, Quaternion.identity);

            IProjectile projectileScript = proj.GetComponent<IProjectile>();
            if (projectileScript != null)
            {
                projectileScript.Setup(targetEnemy.transform, weaponData, bonusDamage);
            }
        }
    }


    private void FaceTarget(Vector3 targetPos)
    {
        if (weaponSprite != null)
        {
            if (targetPos.x < transform.position.x)
            {
                weaponSprite.flipX = true;
            }
            else
            {
                weaponSprite.flipX = false;
            }
        }
    }
}
