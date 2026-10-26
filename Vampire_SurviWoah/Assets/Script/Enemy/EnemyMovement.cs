using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [Header("Speed Settings")]
    [SerializeField] private float moveSpeed = 2f;

    private Transform playerTarget;
    private Rigidbody2D rb;

    [Header("Flip setting")]
    [SerializeField]private bool isFacingRight = true;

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
        if (playerTarget != null)
        {
            Vector2 direction = (playerTarget.position - transform.position).normalized;

            rb.linearVelocity = direction * moveSpeed;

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
}
