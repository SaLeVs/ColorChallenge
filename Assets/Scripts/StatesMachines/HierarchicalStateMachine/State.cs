using System.Collections.Generic;
using UnityEngine;

public abstract class State
{
    public readonly HierarchicalStateMachine stateMachine;
    public readonly State parent;
    public State activeChild;
    public List<IActivity> activities = new List<IActivity>();
    public IReadOnlyList<IActivity> Activities => activities;
    
    protected State(HierarchicalStateMachine stateMachine, State parent = null)
    {
        this.stateMachine = stateMachine;
        this.parent = parent;
    }
    
    public void AddActivity(IActivity activity)
    {
        if (activity == null) return;
        
        activities.Add(activity);
    }

    protected virtual State GetInitialState() => null;
    protected virtual State GetTransition() => null;

    protected virtual void OnEnter() { }
    protected virtual void OnExit() { }
    protected virtual void OnUpdate(float deltaTime) {  }
    protected virtual void OnFixedUpdate(float fixedDeltaTime) { }
    
    internal void Enter()
    {
        if (parent != null)
        {
            parent.activeChild = this;
        }

        OnEnter();
    
        State initialState = GetInitialState();
        if (initialState != null)
        {
            initialState.Enter();
        }
    }

    
    internal void Exit()
    {
        if (activeChild != null)
        {
            activeChild.Exit();
        }
        
        activeChild = null;
        OnExit();
    }
    
    internal void Update(float deltaTime)
    {
        State state = GetTransition();
        
        if (state != null)
        {
            stateMachine.transitionSequencer.RequestTransition(this, state);
            return;
        }

        if (activeChild != null)
        {
            activeChild.Update(deltaTime);
        }
        OnUpdate(deltaTime);
    }
    
    internal void FixedUpdate(float fixedDeltaTime)
    {
        State state = GetTransition();
        
        if (state != null)
        {
            stateMachine.transitionSequencer.RequestTransition(this, state);
            return;
        }

        if (activeChild != null)
        {
            activeChild.FixedUpdate(fixedDeltaTime);
        }
        OnFixedUpdate(fixedDeltaTime);
    }

    public State Leaf()
    {
        State state = this;
        
        while (state.activeChild != null)
        {
            state = state.activeChild;
        }

        return state;
    }

    public IEnumerable<State> PathToRoot()
    {
        for (State state = this; state != null; state = state.parent)
        {
            yield return state;
        }
    }
}
