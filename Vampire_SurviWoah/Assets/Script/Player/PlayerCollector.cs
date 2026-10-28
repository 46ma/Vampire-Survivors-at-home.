using UnityEngine;

public class PlayerCollector : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Collectible collectible = collision.GetComponent<Collectible>();

        if (collectible != null)
        {
            collectible.StartCollecting(transform.parent);
        }
    }
}
