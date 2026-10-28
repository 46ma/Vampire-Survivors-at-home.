using UnityEngine;

public class ExpGem : Collectible
{
    [Header("Gem Settings")]
    [SerializeField] private int expValue = 100;

    protected override void OnCollect()
    {
        if (LevelManager.Instance != null) LevelManager.Instance.AddEXP(expValue);
    }
}
