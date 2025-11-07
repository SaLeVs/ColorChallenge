using System.Collections;
using Sortify;
using UnityEngine;

public class PooledObjectsLifetime : MonoBehaviour
{
    [BetterHeader("Settings")]
    [SerializeField] private float destroyDelay = 1f;
    
    private WaitForSeconds _destroyTime;
    private Coroutine _destroyRoutine;
    
    private void Awake()
    {
        _destroyTime = new WaitForSeconds(destroyDelay);
    }

    private void OnEnable()
    {
        _destroyRoutine = StartCoroutine(DestroyAfterDelay());
    }

    private IEnumerator DestroyAfterDelay()
    {
        yield return _destroyTime;
        ObjectPoolManager.ReturnObjectToPool(gameObject);
    }
    
    private void OnDisable()
    {
        if (_destroyRoutine != null)
        {
            StopCoroutine(_destroyRoutine);
            _destroyRoutine = null;
        }
    }
}
