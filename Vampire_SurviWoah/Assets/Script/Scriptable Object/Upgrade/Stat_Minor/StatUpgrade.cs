using UnityEngine;

[CreateAssetMenu(fileName = "NewStatUpgrade", menuName = "Upgrades/Stat Upgrade")]
public class StatUpgrade : UpgradeData
{
    [Header("Stat Bonus")]
    public float addMoveSpeed;
    public int addMaxHealth;
    public float reduceAttackCooldown;

    public override void ApplyUpgrade(GameObject player)
    {
        if (player != null)
        {
            // Player's Speed Upgrade
            PlayerMovement movement = player.GetComponent<PlayerMovement>();
            if (movement != null && addMoveSpeed != 0)
            {
                movement.moveSpeed += addMoveSpeed;
            }

            // Player's Health upgrade
            PlayerHealth health = player.GetComponent<PlayerHealth>();
            if (health != null && addMaxHealth != 0)
            {
                health.maxHP += addMaxHealth;
            }

            // Player's cooldown upgrade
            PlayerBasicAttack attack = player.GetComponent<PlayerBasicAttack>();
            if (attack != null && reduceAttackCooldown != 0)
            {
                attack.attackCooldown -= reduceAttackCooldown;

                if (attack.attackCooldown < 0.1f) attack.attackCooldown = 0.1f;
            }
        }
    }
}
