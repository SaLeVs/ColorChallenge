using UnityEngine;

public class PlayerStates : State
{
    public readonly Grounded Grounded;
    public readonly AirBorne Airborne;
    
    private readonly PlayerStateData _playerStateData;
    
    
    
    public PlayerStates(HierarchicalStateMachine stateMachine, PlayerStateData data) : base(stateMachine, null)
    {
        _playerStateData = data;
        Grounded = new Grounded(stateMachine, this, _playerStateData);
        Airborne = new AirBorne(stateMachine, this, _playerStateData);
    }
    
}
