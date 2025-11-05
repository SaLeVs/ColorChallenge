using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SimulationScene : NetworkBehaviour
{
    public static SimulationScene Instance { get; private set; }
    
    [SerializeField] private Transform obstacleParents;

    public Scene SimulationUnityScene => _simulationScene;
    public PhysicsScene PhysicsScene => _physicsScene;
    
    private Scene _simulationScene;
    private PhysicsScene _physicsScene;

    public override void OnNetworkSpawn()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        
        if (!IsServer) return;
        
        CreatePhysicsScene();
    }

    private void CreatePhysicsScene()
    {
        Debug.Log("Creating simulation scene");
        _simulationScene = SceneManager.CreateScene("Simulation", new CreateSceneParameters(LocalPhysicsMode.Physics3D));
        _physicsScene = _simulationScene.GetPhysicsScene();

        foreach (Transform obstacleParent in obstacleParents)
        {
            var ghostObject = Instantiate(obstacleParent.gameObject, obstacleParent.position, obstacleParent.rotation);
            SceneManager.MoveGameObjectToScene(ghostObject, _simulationScene);
        }
    }

    
}
