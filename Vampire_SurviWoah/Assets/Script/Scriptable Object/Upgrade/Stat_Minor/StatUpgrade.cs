using UnityEngine;

[CreateAssetMenu(fileName = "NewStatUpgrade", menuName = "Upgrades/Stat Upgrade")]
public class StatUpgrade : UpgradeData
{
    [Header("Stat Bonus")]
    [SerializeField] private float addMoveSpeed;
    [SerializeField] private int addMaxHealth;
    [SerializeField] private float reduceAttackCooldown;
    [SerializeField] private float addIFrameDuration;
    [SerializeField] private float addItemPickUpRadius;
    [SerializeField] private int healAmount;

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
            if (health != null)
            {
                // Max HP
                if (addMaxHealth != 0)
                {
                    health.AddMaxHealth(addMaxHealth);
                }

                // Heal
                if (healAmount != 0)
                {
                    health.Heal(healAmount);
                }
            }

            // Player's cooldown upgrade
            PlayerWeaponsStats attack = player.GetComponent<PlayerWeaponsStats>();
            if (attack != null && reduceAttackCooldown != 0)
            {
                attack.cooldownReduction -= reduceAttackCooldown;

                if (attack.cooldownReduction < 0.1f) attack.cooldownReduction = 0.1f;
            }

            // Player's IFram duration
            if (health != null && addIFrameDuration != 0)
            {
                health.iFrameDuration += addIFrameDuration;
            }

            // Player's item pick up radius
            if (addItemPickUpRadius != 0)
            {
                Transform itemPickUp = player.transform.Find("ItemPickUp");

                if (itemPickUp != null)
                {
                    CircleCollider2D pickUpItemColider = itemPickUp.GetComponent<CircleCollider2D>();

                    if (pickUpItemColider != null)
                    {
                        pickUpItemColider.radius += addItemPickUpRadius;
                    }
                }
                else
                {
                    Debug.Log("Can't find ItemPickUp in player's child");
                }
            }
        }
    }
}
