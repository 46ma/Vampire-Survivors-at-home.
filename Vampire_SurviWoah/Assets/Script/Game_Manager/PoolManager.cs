using UnityEngine;
using System.Collections.Generic;
using Unity.Mathematics;

// Bullet setting
[System.Serializable]
public class Pool
{
    [SerializeField] public string poolTag;
    [SerializeField] public int initialSize;
    public GameObject prefab;
}

public class PoolManager : MonoBehaviour
{
    public static PoolManager Instance { get; private set; }

    [Header("Pool setting")]
    public List<Pool> pools;
    private Dictionary<string, Queue<GameObject>> poolDictinory;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // Create bullet stock.
        poolDictinory = new Dictionary<string, Queue<GameObject>>();

        foreach (Pool pool in pools)
        {
            Queue<GameObject> objectPool = new Queue<GameObject>();

            GameObject poolParent = new GameObject(pool.poolTag + "_Pool");

            poolParent.transform.SetParent(this.transform);

            for (int i = 0; i < pool.initialSize; i++)
            {
                GameObject obj = Instantiate(pool.prefab);
                obj.SetActive(false);
                obj.transform.SetParent(poolParent.transform);
                objectPool.Enqueue(obj);
            }

            poolDictinory.Add(pool.poolTag, objectPool);
        }
    }

    public GameObject SpawnFromPool(string tag, Vector3 pos, Quaternion rotation)
    {
        if (!poolDictinory.ContainsKey(tag))
        {
            return null;
        }

        Queue<GameObject> queue = poolDictinory[tag];
        GameObject objectToSpawn = queue.Dequeue();

        if (objectToSpawn == null)
        {
            return null;
        }

        if (objectToSpawn.activeSelf)
        {
            GameObject newObj = Instantiate(objectToSpawn);
            newObj.transform.SetParent(objectToSpawn.transform.parent);
            queue.Enqueue(objectToSpawn);
            objectToSpawn = newObj;
        }

        objectToSpawn.transform.position = pos;
        objectToSpawn.transform.rotation = rotation;
        objectToSpawn.SetActive(true);

        queue.Enqueue(objectToSpawn);

        return objectToSpawn;
    }
}
