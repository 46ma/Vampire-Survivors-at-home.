using UnityEngine;

public interface IProjectile
{
    void Setup(Transform targetEnemy, WeaponData data, int bonusDamage);
}
