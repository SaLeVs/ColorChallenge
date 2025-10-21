using UnityEngine;

public class TransitionSequencer
{
    public readonly HierarchicalStateMachine stateMachine;
    
    public TransitionSequencer(HierarchicalStateMachine stateMachine)
    {
        this.stateMachine = stateMachine;
    }

    public void RequestTransition(State from, State to) { }
}
