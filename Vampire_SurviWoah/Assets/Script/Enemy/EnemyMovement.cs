using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [Header("Stats")]
    [SerializeField] private EnemyData enemyData;

    private Transform playerTarget;
    private Rigidbody2D rb;

    [Header("Flip setting")]
    [SerializeField]private bool isFacingRight = true;

    // Knockback
    private float knockbackTimer;
    private Vector2 knockbackVelocity;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTarget = player.transform;
        }
    }

    void FixedUpdate()
    {
        if (knockbackTimer > 0)
        {
            knockbackTimer -= Time.fixedDeltaTime;
            rb.linearVelocity = knockbackVelocity;
        }
        else if (playerTarget != null && enemyData != null)
        {
            Vector2 direction = (playerTarget.position - transform.position).normalized;
            rb.linearVelocity = direction * enemyData.MoveSpeed;
            FlipController(direction);
        }

    }

    private void FlipController(Vector2 direction)
    {
        if ((direction.x > 0 && !isFacingRight) || (direction.x < 0 && isFacingRight))
        {
            isFacingRight = !isFacingRight;

            Vector3 currentScale = transform.localScale;
            currentScale.x *= -1;
            transform.localScale = currentScale;
        }
    }

    public void ApplyKnockback(float force, float duration, Vector3 sourcePosition)
    {
        knockbackTimer = duration;

        Vector2 direction = (transform.position - sourcePosition).normalized;

        knockbackVelocity = direction * force;
    }
}
