using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Setting")]
    public int maxHP = 100;
    [SerializeField] private int currentHP;

    [Header("I-Frames")]
    public float iFrameDuration = 0.1f;
    private bool isInvulnerable = false;

    [Header("Visual Effects")]
    [SerializeField] private HitEffect hitEffect;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private float flashInterval = 0.1f;

    [Header("UI")]
    [SerializeField] private Image healthBarFill;

    void Start()
    {
        currentHP = maxHP;
        UpdateHelthBar();
    }

    public void AddMaxHealth(int amount)
    {
        maxHP += amount;
        currentHP += amount;

        UpdateHelthBar();
    }


    public void TakeDamage(int damage)
    {
        if (isInvulnerable) return;

        isInvulnerable = true;
        currentHP -= damage;
        UpdateHelthBar();

        if (hitEffect != null) hitEffect.Flash(damage);

        if (currentHP <= 0)
        {
            Die();
        }
        else
        {
            StartCoroutine(InvulnerabilityRoutine());
        }
    }

    private IEnumerator InvulnerabilityRoutine()
    {
        Coroutine flashingCoroutine = StartCoroutine(FlashingRoutine());

        yield return new WaitForSeconds(iFrameDuration);

        StopCoroutine(flashingCoroutine);

        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = true;
        }

        isInvulnerable = false;
    }

    private IEnumerator FlashingRoutine()
    {
        while (true)
        {
            if (spriteRenderer != null)
            {
                spriteRenderer.enabled = !spriteRenderer.enabled;
            }

            yield return new WaitForSeconds(flashInterval);
        }
    }

    public void Heal(int healAmount)
    {
        currentHP += healAmount;

        if (currentHP > maxHP)
        {
            currentHP = maxHP;
        }

        UpdateHelthBar();
    }

    private void Die()
    {
        gameObject.SetActive(false);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.GameOver();
        }
    }

    private void UpdateHelthBar()
    {
        if (healthBarFill != null) healthBarFill.fillAmount = (float)currentHP / maxHP;
    }
}
