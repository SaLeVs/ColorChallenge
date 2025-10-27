using System.Threading;
using System.Threading.Tasks;

public interface IActivity
{
    ActivityType Type { get; }
    Task ActivateAsync(CancellationToken token);
    Task DeactivateAsync(CancellationToken token);
}
