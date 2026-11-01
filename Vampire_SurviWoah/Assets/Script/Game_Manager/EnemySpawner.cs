using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[System.Serializable]
public class LevelSpawnRule
{
    public string enemyPoolTag;
    public int minLevel = 1;
    public int maxLevel = 10;
    public int enemiesPerSpawn = 1;
}

public class EnemySpawner : MonoBehaviour
{
    [Header("Spawn Rules")]
    public List<LevelSpawnRule> spawnRules;

    [Header("Spawn frequency Settings")]
    public float baseSpawnInterval = 2f;
    public float minSpawnInterval = 0.1f;
    public float intervalDecreasePerLevel = 0.1f;

    [Header("Spawn Position")]
    [SerializeField] private float spawnOffset = 0.1f;

    private Camera mainCam;

    void Start()
    {
        mainCam = Camera.main;

        StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        while (true)
        {
            int currentLevel = GetPlayerLevel();

            // Spawn frequency
            float currentInterval = baseSpawnInterval - ((currentLevel - 1) * intervalDecreasePerLevel);
            currentInterval = Mathf.Max(currentInterval, minSpawnInterval);

            yield return new WaitForSeconds(currentInterval);

            SpawnEnemiesForCurrentLevel(currentLevel);
        }
    }

    private void SpawnEnemiesForCurrentLevel(int level)
    {
        foreach (LevelSpawnRule rule in spawnRules)
        {
            if (level >= rule.minLevel && level <= rule.maxLevel)
            {
                for (int i = 0; i < rule.enemiesPerSpawn; i++)
                {
                    Vector3 spawnPosition = GetRandomPositionOutsideCamera();
                    PoolManager.Instance.SpawnFromPool(rule.enemyPoolTag, spawnPosition, Quaternion.identity);
                }
            }
        }
    }

    private int GetPlayerLevel()
    {
        if (LevelManager.Instance != null)
        {
            return LevelManager.Instance.GetCurrentLevel();
        }
        return 1;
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
