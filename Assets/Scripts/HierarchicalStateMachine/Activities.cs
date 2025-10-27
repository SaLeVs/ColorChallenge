using System.Threading;
using System.Threading.Tasks;

public abstract class Activity : IActivity
{
    public ActivityType Type { get; protected set; } = ActivityType.Inactive;
    
    public virtual async Task ActivateAsync(CancellationToken token)
    {
        if (Type != ActivityType.Inactive) return;
        Type = ActivityType.Activating;
        await Task.CompletedTask;
        Type = ActivityType.Active;
    }

    public virtual async Task DeactivateAsync(CancellationToken token)
    {
        if( Type != ActivityType.Active) return;
        Type = ActivityType.Deactivating;
        await Task.CompletedTask;
        Type = ActivityType.Inactive;
    }
}

public enum ActivityType
{
    Inactive,
    Activating,
    Active,
    Deactivating
}
