using UnityEngine;

public abstract class State : MonoBehaviour
{
    public readonly HierarchicalStateMachine stateMachine;
    public readonly State parent;
    public State activeChild;
    
    protected State(HierarchicalStateMachine stateMachine, State parent = null)
    {
        this.stateMachine = stateMachine;
        this.parent = parent;
    }

    protected virtual State GetInitialState() => null;
    protected virtual State GetTransition() => null;

    protected virtual void OnEnter() { }
    protected virtual void OnExit() { }
    protected virtual void OnUpdate(float deltaTime) {  }
    protected virtual void OnFixedUpdate() { }
    
    internal void Enter()
    {
        if (parent != null)
        {
            parent.activeChild = this;
            OnEnter();
            
            State initialState = GetInitialState();

            if (initialState != null)
            {
                initialState.Enter();
            }
        }
    }

    internal void Exit()
    {
        if (activeChild != null)
        {
            activeChild.OnExit();
            activeChild = null;
            OnExit();
        }
    }
    
    internal void Update(float deltaTime)
    {
        OnUpdate(deltaTime);

        if (activeChild != null)
        {
            activeChild.Update(deltaTime);
        }
    }
}
