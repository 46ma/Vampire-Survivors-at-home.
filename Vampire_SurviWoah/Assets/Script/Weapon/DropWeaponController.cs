using UnityEngine;
using System.Collections;

public class DropWeaponController : MonoBehaviour
{
    [Header("Weapon Settings")]
    public WeaponData weaponData;
    [HideInInspector] public int bonusDamage = 0;
    [HideInInspector] public float bonusCooldown = 0f;
    [HideInInspector] public float bonusArea = 0f;
    [HideInInspector] public int bonusProjectileCount = 0;

    [Header("Drop Settings")]
    public GameObject fallingPrefab;

    private PlayerWeaponsStats weaponStats;
    private Camera mainCam;

    private void Start()
    {
        mainCam = Camera.main;
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) weaponStats = player.GetComponent<PlayerWeaponsStats>();

        StartCoroutine(DropRoutine());
    }

    private IEnumerator DropRoutine()
    {
        while (true)
        {
            float baseCd = weaponData != null ? weaponData.Cooldown : 2f;
            baseCd = Mathf.Max(baseCd - bonusCooldown, 0.1f);
            float actualCooldown = baseCd;
            if (weaponStats != null) actualCooldown *= (1f - weaponStats.cooldownReduction);
            actualCooldown = Mathf.Max(actualCooldown, 0.5f);

            yield return new WaitForSeconds(actualCooldown);

            int drops = 1 + bonusProjectileCount;
            for (int i = 0; i < drops; i++)
            {
                SpawnDrop();
                yield return new WaitForSeconds(0.2f);
            }
        }
    }

    private void SpawnDrop()
    {
        if (fallingPrefab == null) return;

        Vector2 viewportPos = new Vector2(Random.Range(0.1f, 0.9f), Random.Range(0.1f, 0.9f));
        Vector3 targetPos = mainCam.ViewportToWorldPoint(viewportPos);
        targetPos.z = 0f;

        Vector3 spawnPos = mainCam.ViewportToWorldPoint(new Vector2(viewportPos.x, 1.2f));
        spawnPos.z = 0f;

        GameObject drop = Instantiate(fallingPrefab, spawnPos, Quaternion.identity);
        FallingProjectile proj = drop.GetComponent<FallingProjectile>();
        if (proj != null)
        {
            proj.Setup(targetPos, weaponData, bonusDamage, bonusArea);
        }
    }
}
