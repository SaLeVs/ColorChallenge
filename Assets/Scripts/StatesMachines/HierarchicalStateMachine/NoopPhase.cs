public class NoopPhase : ISequencer
{
    public bool IsDone { get; private set; }

    public void Start() => IsDone = true; // Immediately mark as done
    public bool Update() => IsDone;
    public bool FixedUpdate() => IsDone;
    
}
