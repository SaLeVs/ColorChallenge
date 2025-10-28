using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

public class ParallelPhase : ISequencer
{
    readonly List<PhaseStep> steps;
    readonly CancellationToken cancellationToken;
    private List<Task> _tasks;
    
    public bool IsDone { get; private set; }
    
    public ParallelPhase(List<PhaseStep> steps, CancellationToken cancellationToken)
    {
        this.steps = steps;
        this.cancellationToken = cancellationToken;
    }
    
    public void Start()
    {
        if(steps == null || steps.Count == 0)
        {
            IsDone = true;
            return;
        }
        
        _tasks = new List<Task>(steps.Count);
     
        for(int i = 0; i < steps.Count; i++)
        {
            _tasks.Add(steps[i](cancellationToken));
        }
    }

    public bool Update()
    {
        if (IsDone) return true;
        
        IsDone = _tasks == null || _tasks.TrueForAll(t => t.IsCompleted);
        return IsDone;
    }

    public bool FixedUpdate()
    {
        if (IsDone) return true;
        
        IsDone = _tasks == null || _tasks.TrueForAll(t => t.IsCompleted);
        return IsDone;
    }
}
