
using System.Collections.Generic;
using UnityEngine;

public class HierarchicalStateMachine
{
    public readonly State rootState;
    public readonly TransitionSequencer transitionSequencer;

    private bool started;

    public HierarchicalStateMachine(State rootState)
    {
        this.rootState = rootState;
        transitionSequencer = new TransitionSequencer(this);
    }
    
    public void Start()
    {
        if (started) return;
        
        started = true;
        rootState.Enter();
    }
    
    public void Tick(float deltaTime)
    {
        if (!started)
        {
            Start();
        }
        
        InternalTick(deltaTime);
    }
    public void FixedTick(float fixedDeltaTime)
    {
        if (!started)
        {
            Start();
        }
        
        InternalFixedTick(fixedDeltaTime);
    }
    
    internal void InternalTick(float deltaTime) => rootState.Update(deltaTime);
    internal void InternalFixedTick(float fixedDeltaTime) => rootState.FixedUpdate(fixedDeltaTime);
    
    
    public void ChangeState(State from, State to)
    {
        if (from == to || from == null || to == null) return;
        
        State lastCommonAncestor = TransitionSequencer.ComputeLastCommonAncestor(from, to);

        for (State state = from; state != lastCommonAncestor; state = state.parent)
        {
            state.Exit();
        }
        
        var stack = new Stack<State>();
        
        for (State state = to; state != lastCommonAncestor; state = state.parent)
        {
            stack.Push(state);
        }
        while (stack.Count > 0)
        {
            stack.Pop().Enter();
            Debug.Log("Entered State: " + to.GetType().Name);
        }
    }
    
}
