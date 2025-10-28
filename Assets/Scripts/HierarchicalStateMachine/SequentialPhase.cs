using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;


public delegate Task PhaseStep(CancellationToken token);

public class SequentialPhase : ISequencer
{
    readonly List<PhaseStep> steps;
    readonly CancellationToken cancellationToken;
    private int _currentStepIndex = -1;
    private Task _currentTask;
    
    public bool IsDone { get; private set;  }
    
    public SequentialPhase(List<PhaseStep> steps, CancellationToken cancellationToken)
    {
        this.steps = steps;
        this.cancellationToken = cancellationToken;
    }

    public void Start() => Next();

    private void Next()
    {
        _currentStepIndex++;
        if (_currentStepIndex >= steps.Count)
        {
            IsDone = true;
            return;
        }
        _currentTask = steps[_currentStepIndex](cancellationToken);
    }
    
    public bool Update()
    {
        if (IsDone) return true;
        
        if (_currentTask == null || _currentTask.IsCompleted)
        {
            Next();
        }
        
        return IsDone;
    }

    public bool FixedUpdate()
    {
        if (IsDone) return true;
        
        if (_currentTask == null || _currentTask.IsCompleted)
        {
            Next();
        }
        
        return IsDone;
    }
}
