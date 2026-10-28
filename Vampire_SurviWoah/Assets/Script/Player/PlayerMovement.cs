using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement setting")]
    [SerializeField] private float moveSpeed = 5f;
    private Rigidbody2D rb;
    private Vector2 moveInput;

    // Animation
    private Animator anim;

    // Ref
    private PlayerBasicAttack basicAttack;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        basicAttack = GetComponent<PlayerBasicAttack>();
    }

    private void Update()
    {
        if (basicAttack != null && basicAttack.isAttacking) return;
        FlipCharacter();
    }

    void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    void FixedUpdate()
    {
        rb.linearVelocity = moveInput.normalized * moveSpeed;

        bool isMoving = moveInput != Vector2.zero;
        anim.SetBool("isWalking", isMoving);
    }

    private void FlipCharacter()
    {
        if (moveInput.x != 0)
        {
            Vector3 currentScale = transform.localScale;

            currentScale.x = moveInput.x > 0 ? Mathf.Abs(currentScale.x) : -Mathf.Abs(currentScale.x);

            transform.localScale = currentScale;
        }
    }
}
