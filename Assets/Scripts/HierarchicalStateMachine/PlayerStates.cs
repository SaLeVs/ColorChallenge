using UnityEngine;

public class PlayerStates : State
{
    //public readonly Grounded Grounded;
    //public readonly AirBorne Airborne;
    
    
    public PlayerStates(HierarchicalStateMachine stateMachine, State parent = null) : base(stateMachine, parent)
    {
        
    }
    
}
