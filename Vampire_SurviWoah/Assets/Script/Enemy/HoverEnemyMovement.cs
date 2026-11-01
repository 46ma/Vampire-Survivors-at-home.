using UnityEngine;
using System.Collections;

public class HoverEnemyMovement : MonoBehaviour
{
    [Header("Hover Settings")]
    public EnemyData enemyData;
    [SerializeField] private float waitTime = 2f;

    private Camera mainCam;
    private Vector3 worldTarget;
    private bool isWaiting = false;

    private bool isKnockedBack = false;
    private Rigidbody2D rb;

    private void Awake()
    {
        mainCam = Camera.main;
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        isWaiting = false;
        PickNewTarget();
    }

    private void Update()
    {
        if (mainCam == null || isKnockedBack) return;

        float currentSpeed = (enemyData != null) ? enemyData.MoveSpeed : 2f;

        transform.position = Vector3.MoveTowards(transform.position, worldTarget, currentSpeed * Time.deltaTime);

        if (!isWaiting && Vector3.Distance(transform.position, worldTarget) < 0.5f)
        {
            StartCoroutine(WaitRoutine());
        }
    }

    public void ApplyKnockback(float force, float duration, Vector3 sourcePosition)
    {
        if (rb == null) return;

        isKnockedBack = true;

        Vector2 direction = (transform.position - sourcePosition).normalized;
        rb.linearVelocity = Vector2.zero;
        rb.AddForce(direction * force, ForceMode2D.Impulse);

        StartCoroutine(KnockbackRoutine(duration));
    }

    private IEnumerator KnockbackRoutine(float duration)
    {
        yield return new WaitForSeconds(duration);
        if (rb != null) rb.linearVelocity = Vector2.zero;
        isKnockedBack = false;
    }

    private void PickNewTarget()
    {
        if (mainCam == null) return;

        Vector2 viewportTarget = new Vector2(Random.Range(0.1f, 0.9f), Random.Range(0.1f, 0.9f));
        worldTarget = mainCam.ViewportToWorldPoint(viewportTarget);
        worldTarget.z = 0f;
    }

    private IEnumerator WaitRoutine()
    {
        isWaiting = true;
        yield return new WaitForSeconds(waitTime);
        PickNewTarget();
        isWaiting = false;
    }
}
