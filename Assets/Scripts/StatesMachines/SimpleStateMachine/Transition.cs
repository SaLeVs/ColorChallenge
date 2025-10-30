using UnityEngine;

public class Transition : ITransition
{
    public IState TargetState { get; }
    public IPredicated Condition { get; }
    
    public Transition(IState targetState, IPredicated condition)
    {
        TargetState = targetState;
        Condition = condition;
    }
}
