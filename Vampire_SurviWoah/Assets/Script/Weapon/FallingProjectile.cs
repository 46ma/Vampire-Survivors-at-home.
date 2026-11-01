using UnityEngine;

public class FallingProjectile : MonoBehaviour
{
    public float fallSpeed = 15f;
    public GameObject zonePrefab;

    private Vector3 targetPos;
    private WeaponData weaponData;
    private int bonusDamage;
    private float bonusArea;

    public void Setup(Vector3 target, WeaponData data, int bDamage, float bArea)
    {
        targetPos = target;
        weaponData = data;
        bonusDamage = bDamage;
        bonusArea = bArea;
    }

    private void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, targetPos, fallSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, targetPos) < 0.05f)
        {
            if (zonePrefab != null)
            {
                GameObject zone = Instantiate(zonePrefab, targetPos, Quaternion.identity);
                DamageZone dz = zone.GetComponent<DamageZone>();
                if (dz != null) dz.Setup(weaponData, bonusDamage, bonusArea);
            }
            Destroy(gameObject);
        }
    }
}
