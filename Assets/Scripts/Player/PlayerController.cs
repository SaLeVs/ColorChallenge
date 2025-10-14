using Unity.Netcode;
using UnityEngine;

public class PlayerController : NetworkBehaviour
{
    [SerializeField] private Animator animator;
    private StateMachine stateMachine;
    
    public override void OnNetworkSpawn()
    {
        if (!IsOwner) return;
          
        stateMachine = new StateMachine();
        
        var LocomotionState = new walkState(this, animator);
        var JumpState = new JumpState(this, animator);
        
        
       // At(LocomotionState, JumpState, new FunctionPredicated(() => jump
    }

    private void At(IState from, IState target, IPredicated predicated)
    {
        stateMachine.AddTransition(from, target, predicated);
    }

    private void Any(IState from, IState target, IPredicated predicated)
    {
        stateMachine.AddAnyTransition(target, predicated);
    }
}
