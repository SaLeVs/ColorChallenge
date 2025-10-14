using Unity.Netcode;
using UnityEngine;

public abstract class BaseState : IState
{
    protected readonly PlayerController playerController;
    protected readonly Animator animator;
    
    protected static readonly int WalkHash = Animator.StringToHash("Walk");
    protected static readonly int RunHash = Animator.StringToHash("Run");
    protected static readonly int JumpHash = Animator.StringToHash("Jump");
    protected static readonly int DashHash = Animator.StringToHash("Dash");

    protected const float crossFadeDuration = 0.01f;
    
    
    protected BaseState(PlayerController playerController, Animator animator)
    {
        this.playerController = playerController;
        this.animator = animator;
    }
    
    public virtual void OnEnter() { }

    public virtual void OnUpdate() { }

    public virtual void OnFixedUpdate() { }

    public virtual void OnExit() { }
    
    public virtual void SetMovement(Vector2 movement) {}
    public virtual void SetSprinting(bool sprint) {}
    public virtual void RequestJump() {}
    
}
