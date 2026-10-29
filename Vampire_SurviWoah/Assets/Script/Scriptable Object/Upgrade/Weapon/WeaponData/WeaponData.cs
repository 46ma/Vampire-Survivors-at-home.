using UnityEngine;

[CreateAssetMenu(fileName = "New Weapon Data", menuName = "Stats/Weapon Data")]
public class WeaponData : ScriptableObject
{
    [Header("Base Stats")]
    [SerializeField] private int damage = 5;
    [SerializeField] private float cooldown = 3f;

    [Header("Knockback Settings")]
    [SerializeField] private float knockbackForce = 5f;
    [SerializeField] private float knockbackDuration = 0.2f;

    public int Damage => damage;
    public float KnockbackForce => knockbackForce;
    public float KnockbackDuration => knockbackDuration;
    public float Cooldown => cooldown;
}
