
public interface ISequencer
{
    bool IsDone { get; }
    void Start();
    bool Update();
    bool FixedUpdate();

}
