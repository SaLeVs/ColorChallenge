using System;
using System.Threading.Tasks;
using UnityEngine;

public class ClientSingleton : MonoBehaviour
{
    private static ClientSingleton _instance;
    
    private ClientGameManager _clientGameManager;
    
    public static ClientSingleton Instance
    {
        get
        {
            if (_instance != null) { return _instance; }

            _instance = FindAnyObjectByType<ClientSingleton>();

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

    public async Task CreateClient()
    {
        _clientGameManager = new ClientGameManager();
        await _clientGameManager.InitAsync();
    }
}
