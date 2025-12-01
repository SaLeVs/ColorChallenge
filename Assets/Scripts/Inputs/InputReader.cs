using System;
using UnityEngine;
using UnityEngine.InputSystem;
using static PlayerControls;

[CreateAssetMenu(fileName = "InputReader", menuName = "ScriptableObjects/InputReader", order = 1)]
public class InputReader : ScriptableObject, IPlayerActions 
{
    public PlayerControls Controls => _playerControls;
    
    public event Action<bool> OnShootEvent;
    public event Action<Vector2> OnMoveEvent;
    public event Action<bool> OnJumpEvent;  
    public event Action<bool> OnDashEvent;
    public event Action<bool> OnSprintEvent;
    public event Action<Vector2> OnCamMovementEvent;
    
    public event Action<bool> OnAimEvent;
    public event Action OnOptionsEvent;
    
    private PlayerControls _playerControls;
    
    public void Init()
    {
        if (_playerControls == null)
        {
            _playerControls = new PlayerControls();
            _playerControls.Player.SetCallbacks(this);
        }

        _playerControls.Player.Enable();
    }
    private void OnEnable()
    {
        Init();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        OnMoveEvent?.Invoke(context.ReadValue<Vector2>());
    }

    public void OnShoot(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            OnShootEvent?.Invoke(true);
        }
        else if (context.canceled)
        {
            OnShootEvent?.Invoke(false);
        }
    }

    public void OnDash(InputAction.CallbackContext context)
    {
        if(context.started)
        {
            OnDashEvent?.Invoke(true);
        }
        else if (context.canceled)
        {
            OnDashEvent?.Invoke(false);
        }
    }

    public void OnSprint(InputAction.CallbackContext context)
    {
        if (context.started || context.performed)
        {
            OnSprintEvent?.Invoke(true);
        }
        else if (context.canceled)
        {
            OnSprintEvent?.Invoke(false);
        }
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            OnJumpEvent?.Invoke(true);
        }
        else if (context.canceled)
        {
            OnJumpEvent?.Invoke(false); 
        }
    }

    public void OnCamMovement(InputAction.CallbackContext context)
    {
        OnCamMovementEvent?.Invoke(context.ReadValue<Vector2>());
    }

    public void OnAim(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            OnAimEvent?.Invoke(true);
        }
        else if (context.canceled)
        {
            OnAimEvent?.Invoke(false);
        }
    }

    public void OnOptions(InputAction.CallbackContext context)
    {
        OnOptionsEvent?.Invoke();
    }

    private void OnDisable()
    {
        if (_playerControls != null)
        {
            _playerControls.Player.Disable();
        }
    }
}
