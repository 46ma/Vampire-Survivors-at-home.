using UnityEngine;
using System.Collections;
using TMPro;

public class HitEffect : MonoBehaviour
{
    [Header("Flash Settings")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Color flashColor = Color.red;
    [SerializeField] private float flashDuration = 0.1f;

    private Color originalColor;
    private Coroutine flashCoroutine;

    [Header("Damage Popup Settings")]
    [SerializeField] private string damagePoolTag = "DamageText";
    [SerializeField] private float popupHeightOffset = 1f;
    [SerializeField] private Color popupTextColor = Color.white;

    private void Awake()
    {
        if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        originalColor = spriteRenderer.color;
    }

    private void OnDisable()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.color = originalColor;
        }
    }

    public void Flash(int damageAmount = 0)
    {
        if (flashCoroutine != null) StopCoroutine(flashCoroutine);
        flashCoroutine = StartCoroutine(FlashRoutine());

        if (damageAmount > 0) ShowDamagePopup(damageAmount);
    }

    private IEnumerator FlashRoutine()
    {
        spriteRenderer.color = flashColor;

        yield return new WaitForSeconds(flashDuration);

        spriteRenderer.color = originalColor;
    }

    private void ShowDamagePopup(int damageAmount)
    {
        Vector3 spawnPosition = transform.position + new Vector3(0, popupHeightOffset, 0);

        GameObject popup = PoolManager.Instance.SpawnFromPool(damagePoolTag, spawnPosition, Quaternion.identity);

        if (popup != null)
        {
            DamagePopup popupScript = popup.GetComponent<DamagePopup>();
            if (popupScript != null)
            {
                popupScript.Setup(damageAmount, popupTextColor);
            }
        }
    }
}
