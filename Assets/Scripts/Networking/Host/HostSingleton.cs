using System.Threading.Tasks;
using Unity.Netcode;
using UnityEngine;

public class HostSingleton : MonoBehaviour
{
    public HostGameManager GameManager { get; private set; }
    private static HostSingleton _instance;
    
    public static HostSingleton Instance
    {
        get
        {
            if (_instance != null) { return _instance; }

            _instance = FindAnyObjectByType<HostSingleton>();

            if (_instance == null)
            {
                return null;
            }

            return _instance;
        }
    }

    private void Start()
    {
        DontDestroyOnLoad(gameObject);
    }

    public void CreateHost(NetworkObject playerPrefab)
    {
        GameManager = new HostGameManager(playerPrefab);
    }
    
    private void OnDestroy()
    {
        GameManager?.Dispose();
    }

    public void StartHost()
    {
        throw new System.NotImplementedException();
    }
}