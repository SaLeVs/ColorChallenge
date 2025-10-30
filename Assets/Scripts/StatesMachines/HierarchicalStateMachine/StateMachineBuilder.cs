using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

public class StateMachineBuilder
{
    private readonly State rootState;
    
    public StateMachineBuilder(State rootState)
    {
        this.rootState = rootState;
    }
    
    public HierarchicalStateMachine Build()
    {
        var stateMachine = new HierarchicalStateMachine(rootState);
        Wire(rootState, stateMachine, new HashSet<State>());
        return stateMachine;
    }
    
    private void Wire(State state, HierarchicalStateMachine stateMachine, HashSet<State> visitedStates)
    {
        if (stateMachine == null) return;
        if (!visitedStates.Add(state)) return;
        
        var flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy;
        var machineFields = typeof(State).GetField("stateMachine", flags);
        
        if (machineFields != null)
        {
            machineFields.SetValue(state, stateMachine);
        }

        foreach (var fld in state.GetType().GetFields(flags))
        {
            if (!typeof(State).IsAssignableFrom(fld.FieldType)) continue;
            if(fld.Name == "parent") continue;

            var childState = (State)fld.GetValue(state);
            if (childState == null) continue;
            
            if(!ReferenceEquals(childState.parent, state)) continue;
            
            Wire(childState, stateMachine, visitedStates);

        }
    }
}
