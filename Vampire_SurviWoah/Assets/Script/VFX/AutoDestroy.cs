using UnityEngine;
using System.Collections;

public class AutoDestroy : MonoBehaviour
{
    [Header("Effect Settings")]
    [SerializeField] private float destroyTime = 0.5f;

    [Header("Pool Settings")]
    [SerializeField] private bool isEffectOnly = false;

    private void OnEnable()
    {
        if (isEffectOnly)
        {
            Destroy(gameObject, destroyTime);
        }
        else
        {
            StartCoroutine(DisableRoutine());
        }
    }

    private IEnumerator DisableRoutine()
    {
        yield return new WaitForSeconds(destroyTime);

        Destroy(gameObject);
    }

}
