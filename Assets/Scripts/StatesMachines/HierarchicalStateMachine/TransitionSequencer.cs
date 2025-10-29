using System;
using System.Collections.Generic;
using System.Threading;

public class TransitionSequencer
{
    public readonly HierarchicalStateMachine stateMachine;
    
    CancellationTokenSource _cancellationTokenSource;
    public readonly bool useSequential = true;
    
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

    static List<PhaseStep> GatherPhaseSteps(List<State> chain, bool deactivate)
    {
        var steps = new List<PhaseStep>();
        
        for(int i = 0; i < chain.Count; i++)
        {
            var activities = chain[i].Activities;
            
            for(int j = 0; j < activities.Count; j++)
            {
                var activity = activities[j];
                if (deactivate)
                {
                    if (activity.Type == ActivityType.Active)
                    {
                        steps.Add(token => activity.DeactivateAsync(token));
                    }
                }
                else
                {
                    if (activity.Type == ActivityType.Inactive)
                    {
                        steps.Add(token => activity.ActivateAsync(token));
                    }
                }
            }
        }

        return steps;
    }
    
    static List<State> StatesToExit(State from, State lca)
    {
        var states = new List<State>();
        
        for (var state = from; state != null && state != lca; state = state.parent)
        {
            states.Add(state);
        }
        
        return states;
    }
    
    static List<State> StatesToEnter(State to, State lca)
    {
        var stack = new Stack<State>();
        
        for (var state = to;  state != lca; state = state.parent)
        {
            stack.Push(state);
        }
        
        return new List<State>(stack);
    }
    
    private void BeginTransition(State from, State to)
    {
        if(_cancellationTokenSource == null)
        {
            _cancellationTokenSource = new CancellationTokenSource();
        }
        
        var lca = ComputeLastCommonAncestor(from, to);
        var exitChain = StatesToExit(from, lca);
        var enterChain = StatesToEnter(to, lca);
        
        var exitSteps = GatherPhaseSteps(exitChain, deactivate: true);
        
        _sequencer = useSequential ? new SequentialPhase(exitSteps, _cancellationTokenSource.Token) : new ParallelPhase(exitSteps, _cancellationTokenSource.Token);
        _sequencer.Start();

        _nextAction = () =>
        {
            stateMachine.ChangeState(from, to);
            
            var enterSteps = GatherPhaseSteps(enterChain, false);
            
            _sequencer = useSequential ? new SequentialPhase(enterSteps, _cancellationTokenSource.Token) : new ParallelPhase(enterSteps, _cancellationTokenSource.Token);
            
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
