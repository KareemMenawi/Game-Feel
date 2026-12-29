using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class PoolManager : MonoBehaviour
{
    [SerializeField] private List<PoolObjectData> _poolObjects = new List<PoolObjectData>();

    // Maps a prefab reference to its specific ObjectPool
    private Dictionary<GameObject, ObjectPool<GameObject>> _pools = new Dictionary<GameObject, ObjectPool<GameObject>>();

    // Maps a spawned instance back to its original prefab so Release() knows which pool it belongs to
    private Dictionary<GameObject, GameObject> _instanceToPrefab = new Dictionary<GameObject, GameObject>();

    private void Awake()
    {
        InitializePools();
    }

    private void InitializePools()
    {
        foreach (PoolObjectData data in _poolObjects)
        {
            if (data.prefab == null || _pools.ContainsKey(data.prefab))
                continue;

            GameObject prefab = data.prefab;
            int count = data.amount;

            // Create a child container to keep the Hierarchy clean
            Transform poolParent = new GameObject($"{prefab.name}_Pool").transform;

            ObjectPool<GameObject> pool = new ObjectPool<GameObject>(
                createFunc: () =>
                {
                    GameObject obj = Instantiate(prefab, poolParent);
                    _instanceToPrefab[obj] = prefab;
                    return obj;
                },
                actionOnGet: obj => obj.SetActive(true),
                actionOnRelease: obj => obj.SetActive(false),
                actionOnDestroy: obj =>
                {
                    _instanceToPrefab.Remove(obj);
                    Destroy(obj);
                },
                collectionCheck: true,
                defaultCapacity: count,
                maxSize: Mathf.Max(count * 2, 10)
            );

            _pools.Add(prefab, pool);

            // Pre-warm the pool with the specified amount
            PrewarmPool(pool, count);
        }
    }

    private void PrewarmPool(ObjectPool<GameObject> pool, int amount)
    {
        if (amount <= 0) return;

        GameObject[] temp = new GameObject[amount];
        for (int i = 0; i < amount; i++)
        {
            temp[i] = pool.Get();
        }
        for (int i = 0; i < amount; i++)
        {
            pool.Release(temp[i]);
        }
    }

    public GameObject Get(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        if (!_pools.TryGetValue(prefab, out ObjectPool<GameObject> pool))
        {
            Debug.LogWarning($"[PoolManager] No pool registered for prefab '{prefab.name}'. Instantiating directly.");
            return Instantiate(prefab, position, rotation);
        }

        GameObject obj = pool.Get();
        obj.transform.SetPositionAndRotation(position, rotation);
        return obj;
    }

    public void Release(GameObject instance)
    {
        if (instance == null || !instance.activeSelf) return;

        if (_instanceToPrefab.TryGetValue(instance, out GameObject prefab) &&
            _pools.TryGetValue(prefab, out ObjectPool<GameObject> pool))
        {
            pool.Release(instance);
        }
        else
        {
            Debug.LogWarning($"[PoolManager] '{instance.name}' does not belong to any pool. Destroying instead.");
            Destroy(instance);
        }
    }
}

[Serializable]
public class PoolObjectData
{
    public GameObject prefab;
    public int amount;
}