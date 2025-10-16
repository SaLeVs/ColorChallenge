using System;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.VisualScripting;
using UnityEngine;

public class StateMachine : NetworkBehaviour
{
    StateNode currentStateNode;
    Dictionary<Type, StateNode> stateNodes = new();
    HashSet<ITransition> anyTransitions = new();

    public void Update()
    {
        var transition = GetTransition();
        if (transition != null)
        {
            ChangeState(transition.TargetState);
        }
        
        currentStateNode.state?.OnUpdate();
    }
    
    public void FixedUpdate()
    {
        currentStateNode.state?.OnFixedUpdate();
    }

    public void SetState(IState state)
    {
        currentStateNode = stateNodes[state.GetType()];
        currentStateNode.state?.OnEnter();
    }
    
    private void ChangeState(IState newState)
    {
        if (newState == currentStateNode.state) return;
        
        var previousState = currentStateNode.state;
        var nextState = stateNodes[newState.GetType()].state;
        
        previousState.OnExit();
        nextState.OnEnter();
        
        currentStateNode = stateNodes[newState.GetType()];
    }

    ITransition GetTransition()
    {
        foreach (var transition in anyTransitions)
        {
            if(transition.Condition.Predicate())
            {
                return transition;
            }
        }
        
        foreach (var transition in currentStateNode.Transitions)
        {
            if(transition.Condition.Predicate())
            {
                return transition;
            }
        }
        
        return null;
    }
    
    public void AddTransition(IState from, IState target, IPredicated condition)
    {
        GetOrAddNode(from).AddTransition(GetOrAddNode(target).state, condition);
    }
    
    public void AddAnyTransition(IState target, IPredicated condition)
    {
        anyTransitions.Add(new Transition(GetOrAddNode(target).state, condition));
    }

    StateNode GetOrAddNode(IState state)
    {
        var node = stateNodes.GetValueOrDefault(state.GetType());

        if (node == null)
        {
            node = new StateNode(state);
            stateNodes.Add(state.GetType(), node);
        }

        return node;
    }
    
    private class StateNode
    {
        public IState state;
        public HashSet<ITransition> Transitions { get; }
        
        public StateNode(IState state)
        {
            this.state = state;
            Transitions = new HashSet<ITransition>();
        }
        
        public void AddTransition(IState targetState, IPredicated condition)
        {
            Transitions.Add(new Transition(targetState, condition));
        }
    }
    
}
