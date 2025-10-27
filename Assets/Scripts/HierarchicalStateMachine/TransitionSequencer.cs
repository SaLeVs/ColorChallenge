using System;
using System.Collections.Generic;

public class TransitionSequencer
{
    public readonly HierarchicalStateMachine stateMachine;
    private ISequencer _sequencer;
    private Action _nextAction;
    
    (State from, State to)? pendingState;
    
    private State _lastFrom;
    private State _lastTo;
    
    public TransitionSequencer(HierarchicalStateMachine stateMachine)
    {
        this.stateMachine = stateMachine;
    }

    public void RequestTransition(State from, State to)
    {
        if (to == null || from == null) return;
        
        if(_sequencer != null)
        {
            pendingState = (from, to);
            return;
        }
        
        BeginTransition(from, to);
        
    }
    
    private void BeginTransition(State from, State to)
    {
        _sequencer = new NoopPhase();
        _sequencer.Start();

        _nextAction = () =>
        {
            stateMachine.ChangeState(from, to);
            _sequencer = new NoopPhase();
            _sequencer.Start();
        };
    }
    
    private void EndTransition()
    {
        _sequencer = null;

        if (pendingState.HasValue)
        {
            (State from, State to) pending = pendingState.Value;
            pendingState = null;
            
            BeginTransition(pending.from, pending.to);
        }
    }

    public void Tick(float deltaTime)
    {
        if (_sequencer != null)
        {
            if (_sequencer.Update())
            {
                if(_nextAction != null)
                {
                    var next = _nextAction;
                    _nextAction = null;
                    next();
                }
                else
                {
                    EndTransition();
                }
            }
            return; // while transitioning, don't run normal updates
        }
        stateMachine.InternalTick(deltaTime);
    }
    
    public void FixedTick(float fixedDeltaTime)
    {
        if (_sequencer != null)
        {
            if (_sequencer.FixedUpdate())
            {
                if(_nextAction != null)
                {
                    var next = _nextAction;
                    _nextAction = null;
                    next();
                }
                else
                {
                    EndTransition();
                }
            }
            return; // while transitioning, don't run normal updates
        }
        stateMachine.InternalFixedTick(fixedDeltaTime);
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
