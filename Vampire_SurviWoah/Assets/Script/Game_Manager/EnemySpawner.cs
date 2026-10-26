using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private string enemyPoolTag = "Crow";
    [SerializeField] private float spawnInterval = 1f;
    [SerializeField] private float spawnOffset = 0.1f;

    private Camera mainCam;

    void Start()
    {
        mainCam = Camera.main;

        InvokeRepeating(nameof(SpawnEnemy), 1f, spawnInterval);
    }

    void SpawnEnemy()
    {
        Vector3 spawnPosition = GetRandomPositionOutsideCamera();

        PoolManager.Instance.SpawnFromPool(enemyPoolTag, spawnPosition, Quaternion.identity);
    }

    private Vector3 GetRandomPositionOutsideCamera()
    {
        // Random Pos
        int side = Random.Range(0, 4);
        Vector2 viewportPos = Vector2.zero;

        switch (side)
        {
            case 0: // Up (y more than 1)
                viewportPos = new Vector2(Random.value, 1f + spawnOffset);
                break;
            case 1: // Bottom (-y)
                viewportPos = new Vector2(Random.value, 0f - spawnOffset);
                break;
            case 2: // Left (x -)
                viewportPos = new Vector2(0f - spawnOffset, Random.value);
                break;
            case 3: // Right (x more than 1)
                viewportPos = new Vector2(1f + spawnOffset, Random.value);
                break;
        }

        Vector3 worldPos = mainCam.ViewportToWorldPoint(viewportPos);
        worldPos.z = 0f;

        return worldPos;
    }
}
