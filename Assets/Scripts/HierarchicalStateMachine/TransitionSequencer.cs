using System.Collections.Generic;

public class TransitionSequencer
{
    public readonly HierarchicalStateMachine stateMachine;
    
    public TransitionSequencer(HierarchicalStateMachine stateMachine)
    {
        this.stateMachine = stateMachine;
    }

    public void RequestTransition(State from, State to)
    {
        stateMachine.ChangeState(from, to);
    }

    public static State ComputeLastCommonAncestor(State from, State to)
    {
        var allParents = new HashSet<State>();
        
        for(var state = from; state != null; state = state.parent)
        {
            allParents.Add(state);
        }
        
        for(var state = to; state != null; state = state.parent)
        {
            if (allParents.Contains(state))
            {
                return state;
            }
        }

        return null;
    }
}
