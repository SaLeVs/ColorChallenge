using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SimulationScene : NetworkBehaviour
{
    [SerializeField] private Transform obstacleParents;
    
    private Scene _simulationScene;
    private PhysicsScene _physicsScene;
    private GameObject _ghostObject;

    public override void OnNetworkSpawn()
    {
        CreatePhysicsScene();
    }

    private void CreatePhysicsScene()
    {
        _simulationScene = SceneManager.CreateScene("Simulation", new CreateSceneParameters(LocalPhysicsMode.Physics3D));
        _physicsScene = _simulationScene.GetPhysicsScene();

        foreach (Transform obstacleParent in obstacleParents)
        {
            _ghostObject = Instantiate(obstacleParent.gameObject, obstacleParent.transform.position, obstacleParent.rotation);
            SceneManager.MoveGameObjectToScene(_ghostObject, _simulationScene);
        }
    }
}
