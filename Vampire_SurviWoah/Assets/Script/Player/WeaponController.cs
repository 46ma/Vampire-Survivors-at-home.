using System.Collections;
using UnityEngine;

public class WeaponController : MonoBehaviour
{
    [Header("Weapon Settings")]
    public WeaponData weaponData;
    [HideInInspector] public int bonusDamage = 0;
    [HideInInspector] public float bonusCooldown = 0f;
    [HideInInspector] public int bonusProjectileCount = 0;

    [Header("References")]
    public GameObject[] hitboxObjects;

    [Header("Attack Timing")]
    public float attackDuration = 0.2f;

    public bool isAttacking { get; private set; } = false;
    private PlayerWeaponsStats weaponStats;

    private void Start()
    {
        if (hitboxObjects != null)
        {
            foreach (GameObject box in hitboxObjects)
            {
                if (box != null) box.SetActive(false);
            }
        }

        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            weaponStats = player.GetComponent<PlayerWeaponsStats>();
        }

        StartCoroutine(AttackRoutine());
    }

    private IEnumerator AttackRoutine()
    {
        while (true)
        {
            float baseCd = weaponData != null ? weaponData.Cooldown : 1f;
            baseCd = Mathf.Max(baseCd - bonusCooldown, 0.1f);

            float actualCooldown = baseCd;

            if (weaponStats != null)
            {
                actualCooldown = baseCd * (1f - weaponStats.cooldownReduction);
            }

            actualCooldown = Mathf.Max(actualCooldown, 0.5f);

            yield return new WaitForSeconds(actualCooldown);

            int boxesToOpen = 1;
            if (hitboxObjects != null)
            {
                boxesToOpen = Mathf.Min(1 + bonusProjectileCount, hitboxObjects.Length);
            }

            isAttacking = true;

            for (int i = 0; i < boxesToOpen; i++)
            {
                if (hitboxObjects[i] != null)
                {
                    AttackHitbox hitbox = hitboxObjects[i].GetComponent<AttackHitbox>();
                    if (hitbox != null)
                    {
                        hitbox.currentBonusDamage = bonusDamage;
                    }

                    hitboxObjects[i].SetActive(true);
                }
            }

            yield return new WaitForSeconds(attackDuration);

            for (int i = 0; i < boxesToOpen; i++)
            {
                if (hitboxObjects[i] != null) hitboxObjects[i].SetActive(false);
            }

            isAttacking = false;
        }
    }
}