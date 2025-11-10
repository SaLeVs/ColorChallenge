using UnityEngine;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine.Pool;

public class ObjectPoolManager : MonoBehaviour
{
    private GameObject _poolParentRoot;
    private static GameObject _gameObjectsPoolHolder;
    
    
    private static Dictionary<GameObject, ObjectPool<GameObject>> _objectPools;
    private static Dictionary<GameObject, GameObject> _instanceToPrefabMap;
    
    
    public enum PoolType
    {
        GameObjects,
        
    }
    public static PoolType PollingType;

    private void Awake()
    {
        _objectPools = new Dictionary<GameObject, ObjectPool<GameObject>>();
        _instanceToPrefabMap = new Dictionary<GameObject, GameObject>();

        InitializeHolders();
    }
    
    private void InitializeHolders()
    {
        _poolParentRoot = new GameObject("Object pools");
        
        _gameObjectsPoolHolder = new GameObject("Game Objects pool");
        _gameObjectsPoolHolder.transform.SetParent(_poolParentRoot.transform);
    }

    private static void CreatePool(GameObject prefab, Vector3 position, Quaternion rotation, PoolType poolType = PoolType.GameObjects)
    {
        ObjectPool<GameObject> pool = new ObjectPool<GameObject>(
            createFunc: () => CreateObject(prefab, position, rotation, poolType),
            actionOnGet: OnGetObject,
            actionOnRelease: OnReleaseObject,
            actionOnDestroy: OnDestroyObject
        );
        
        _objectPools.Add(prefab, pool);
    }

    private static GameObject CreateObject(GameObject prefab, Vector3 position, Quaternion rotation, PoolType poolType = PoolType.GameObjects)
    {
        prefab.SetActive(false);
        GameObject obj = Instantiate(prefab, position, rotation);
        prefab.SetActive(true);
        
        if (!obj.TryGetComponent(out NetworkObject networkObject))
        {
            GameObject parentObject = SetParentObject(poolType);
            obj.transform.SetParent(parentObject.transform);
        }

        return obj;
    }
    
    private static void OnGetObject(GameObject obj)
    {
        
    }

    private static void OnReleaseObject(GameObject obj)
    {
        obj.SetActive(false);
    }
    
    private static void OnDestroyObject(GameObject obj)
    {
        if (_instanceToPrefabMap.ContainsKey(obj))
        {
            _instanceToPrefabMap.Remove(obj);
        }
    }
    
    public void ReturnToPool(GameObject obj, PoolType poolType = PoolType.GameObjects)
    {
        ReturnObjectToPool(obj, poolType);
    }

    
    private static GameObject SetParentObject(PoolType poolType)
    {
        switch (poolType)
        {
            case PoolType.GameObjects:
                return _gameObjectsPoolHolder;
            default:
                return null;
        }
    }
    
    private static T SpawnObject<T>(GameObject obj, Vector3 position, Quaternion rotation, PoolType poolType = PoolType.GameObjects) where T : Object
    {
        if (!_objectPools.ContainsKey(obj))
        {
            CreatePool(obj, position, rotation, poolType);
        }
        
        GameObject objPool = _objectPools[obj].Get();
 
        if (objPool != null)
        {
            if (!_instanceToPrefabMap.ContainsKey(objPool))
            {
                _instanceToPrefabMap.Add(objPool, obj);    
            }
            
            objPool.transform.position = position;
            objPool.transform.rotation = rotation;
            objPool.SetActive(true);

            if (typeof(T) == typeof(GameObject))
            {
                return objPool as T;
            }
            T component = objPool.GetComponent<T>();
            
            if (component == null)
            {
                Debug.LogError($"Object {obj.name} doesn't have component of type {typeof(T)}");
                return null;
            }
            return component;
        }
        return null;
    }

    public static T SpawnObject<T>(T typePrefab, Vector3 position, Quaternion rotation, PoolType poolType = PoolType.GameObjects) where T : Component
    {
        return SpawnObject<T>(typePrefab.gameObject, position, rotation, poolType);
    }

    public static GameObject SpawnObject(GameObject obj, Vector3 position, Quaternion rotation,
        PoolType poolType = PoolType.GameObjects)
    {
        return SpawnObject<GameObject>(obj, position, rotation, poolType);
    }
    public static void ReturnObjectToPool(GameObject obj, PoolType poolType = PoolType.GameObjects)
    {
        if (_instanceToPrefabMap.TryGetValue(obj, out GameObject prefab))
        {
            GameObject parentObject = SetParentObject(poolType);

            if (obj.transform.parent != parentObject.transform && !obj.TryGetComponent(out NetworkObject networkObject))
            {
                obj.transform.SetParent(parentObject.transform);
            }

            if (_objectPools.TryGetValue(prefab, out ObjectPool<GameObject> pool))
            {
                pool.Release(obj);
            }
        }
        else
        {
            Debug.LogWarning($"Trying to return a object that is not pooled: {obj.name}");
        }
    }
}
