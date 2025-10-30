public interface ITransition
{
    IState TargetState { get; }
    IPredicated Condition { get; }
}
