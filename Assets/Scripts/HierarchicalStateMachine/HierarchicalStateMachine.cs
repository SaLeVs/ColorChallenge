
public class HierarchicalStateMachine
{
    public readonly State rootState;
    public readonly TransitionSequencer transitionSequencer;
    
    public HierarchicalStateMachine(State rootState)
    {
        this.rootState = rootState;
        transitionSequencer = new TransitionSequencer(this);
    }
}
