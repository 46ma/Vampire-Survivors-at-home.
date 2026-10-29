using System.Collections;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Stats")]
    [SerializeField] private EnemyData enemyData;
    private int currentHp;

    [Header("Visual Effects")]
    [SerializeField] private HitEffect hitEffect;
    [SerializeField] private float deathFadeTime;

    [Header("Ref")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    private EnemyMovement enemyMovement;
    private Collider2D enemyCollider;

    [Header("Drop Settings")]
    [SerializeField] private string expOrb = "EXP01";

    private void Awake()
    {
        enemyMovement = GetComponent<EnemyMovement>();

        if (hitEffect == null) hitEffect = GetComponent<HitEffect>();

        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();

        enemyCollider = GetComponent<Collider2D>();
    }

    private void OnEnable()
    {
        if (enemyData != null)
        {
            currentHp = enemyData.MaxHp;
        }
        if (spriteRenderer != null)
        {
            Color resetColor = spriteRenderer.color;
            resetColor.a = 1f;
            spriteRenderer.color = resetColor;
        }

        if (enemyCollider != null) enemyCollider.enabled = true;
    }

    public void TakeDamage(WeaponData weapon, Vector3 sourcePosition , int bonusDamage = 0)
    {
        int finalDamage = weapon.Damage + bonusDamage;

        currentHp -= finalDamage;

        // Play flash effect
        if (hitEffect != null) hitEffect.Flash(finalDamage);

        if (weapon.KnockbackForce > 0 && enemyMovement != null)
        {
            enemyMovement.ApplyKnockback(weapon.KnockbackForce, weapon.KnockbackDuration, sourcePosition);
        }

        if (currentHp <= 0) Die();
    }
    
    private void Die()
    {
        if (enemyCollider != null) enemyCollider.enabled = false;
        StartCoroutine(DieFade());
    }

    IEnumerator DieFade()
    {
        WaitForEndOfFrame wait = new WaitForEndOfFrame();
        float time = 0, originalAlpha = spriteRenderer.color.a;

        while (time < deathFadeTime)
        {
            yield return wait;
            time += Time.deltaTime;

            spriteRenderer.color = new Color(spriteRenderer.color.r, spriteRenderer.color.g, spriteRenderer.color.b, (1 - (time / deathFadeTime)) * originalAlpha);
        }

        gameObject.SetActive(false);
        if (expOrb != null) PoolManager.Instance.SpawnFromPool(expOrb, transform.position, Quaternion.identity);
    }
}
