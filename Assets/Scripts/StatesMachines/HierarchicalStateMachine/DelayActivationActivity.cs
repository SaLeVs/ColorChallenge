using System;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

public class DelayActivationActivity : Activity
{
    public float delaySeconds = 1f;
    
    public override async Task ActivateAsync(CancellationToken token)
    {
        await Task.Delay(TimeSpan.FromSeconds(delaySeconds), token);
        await base.ActivateAsync(token);
    }
}
