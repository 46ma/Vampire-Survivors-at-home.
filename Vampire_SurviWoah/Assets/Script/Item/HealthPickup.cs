using UnityEngine;

public class HealthPickup : Collectible
{
    [Header("Heal Settings")]
    public int healAmount = 50;
    protected override void OnCollect()
    {
        if (playerTarget != null)
        {
            PlayerHealth playerHealth = playerTarget.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.Heal(healAmount);
            }
        }
    }
}
