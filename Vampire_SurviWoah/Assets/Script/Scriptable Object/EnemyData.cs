using UnityEngine;

[CreateAssetMenu(fileName = "New enemy data" , menuName = "State/Enemy Data")]
public class EnemyData : ScriptableObject
{
    [Header("Base Stats")]
    [SerializeField] private int maxHp = 10;
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private int damageToPlayer = 10;

    // Read value only
    public int MaxHp => maxHp;
    public float MoveSpeed => moveSpeed;
    public int DamageToPlayer => damageToPlayer;
}
