using UnityEngine;
using System.Collections;

public class PlayerBasicAttack : MonoBehaviour
{
    [Header("Attack Settings")]
    [SerializeField] private float attackCooldown = 1.5f;
    [SerializeField] private float attackDuration = 0.2f;

    [Header("Attack References")]
    [SerializeField] private GameObject slashObject;
    void Start()
    {
        slashObject.SetActive(false);
        StartCoroutine(AttackRoutine());
    }

    private IEnumerator AttackRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(attackCooldown);

            slashObject.SetActive(true);

            yield return new WaitForSeconds(attackDuration);

            slashObject.SetActive(false);
        }
    }
}
