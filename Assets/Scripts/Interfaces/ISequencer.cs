
public interface ISequencer
{
    public bool IsDone { get; }
    public void Start();
    public bool Update();

}
