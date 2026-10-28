using UnityEngine;
using System.Collections;

public class PlayerBasicAttack : MonoBehaviour
{
    [Header("Attack Settings")]
    public float attackCooldown = 3f;
    [SerializeField] private float attackDuration = 0.2f;

    [Header("Attack References")]
    [SerializeField] private GameObject slashObject;

    public bool isAttacking { get; private set; } = false;

    void Start()
    {
        if (slashObject != null)
        {
            slashObject.SetActive(false);
        }

        StartCoroutine(AttackRoutine());
    }

    private IEnumerator AttackRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(attackCooldown);

            isAttacking = true;

            slashObject.SetActive(true);

            yield return new WaitForSeconds(attackDuration);

            slashObject.SetActive(false);

            isAttacking = false;
        }
    }
}
