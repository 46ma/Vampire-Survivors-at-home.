using UnityEngine;

public abstract class Collectible : MonoBehaviour
{
    [Header("Collectible setting")]
    [SerializeField] protected float moveSpeed = 8f;

    protected bool isCollected = false;
    protected Transform playerTarget;

    // Reset from pool
    protected virtual void OnEnable()
    {
        isCollected = false;
        playerTarget = null;
    }

    public virtual void StartCollecting(Transform player)
    {
        if (!isCollected)
        {
            isCollected =true;
            playerTarget = player;
        }
    }

    protected void Update()
    {
        if (isCollected && playerTarget != null)
        {
            transform.position = Vector3.MoveTowards(transform.position, playerTarget.position, moveSpeed * Time.deltaTime);
        }
    }

    protected abstract void OnCollect();

    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        if (isCollected && collision.CompareTag("Player"))
        {
            OnCollect();
            gameObject.SetActive(false);
        }
    }
}

