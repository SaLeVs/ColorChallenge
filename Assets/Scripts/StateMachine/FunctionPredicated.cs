using System;

public class FunctionPredicated : IPredicated
{
    readonly Func<bool> predicateFunction;
    
    public FunctionPredicated(Func<bool> predicateFunction)
    {
        this.predicateFunction = predicateFunction;
    }
    
    public bool Predicate()
    {
        return predicateFunction.Invoke();
    }
}
