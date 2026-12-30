using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    public FrameInput FrameInput { get; private set; }
    private InputSystem_Actions _playerInputActions;
    public static event Action<Vector2> MovementAction;
    public static event Action JumpAction;
    public static event Action<Vector2, bool> LookAction;
    public static event Action<bool> FireAction;

    void Awake()
    {
        _playerInputActions = new();
    }
   

    private void OnEnable()
    {
        _playerInputActions.Enable();
        _playerInputActions.Player.Move.performed += OnMovementPerformed;
        _playerInputActions.Player.Move.canceled += OnMovementCanceled;
        _playerInputActions.Player.Jump.performed += OnJumpPreformed;
        _playerInputActions.Player.Look.performed += OnLookPerformed;
        _playerInputActions.Player.Attack.performed += OnFireActionPerformed;
        _playerInputActions.Player.Attack.canceled += OnFireActionCanceled;
    }
    private void OnDisable()
    {
        _playerInputActions.Disable();
        _playerInputActions.Player.Move.performed -= OnMovementPerformed;
        _playerInputActions.Player.Move.canceled -= OnMovementCanceled;
        _playerInputActions.Player.Jump.performed -= OnJumpPreformed;
        _playerInputActions.Player.Look.performed -= OnLookPerformed;
        _playerInputActions.Player.Attack.performed -= OnFireActionPerformed;
        _playerInputActions.Player.Attack.performed -= OnFireActionCanceled;
    }


    private void OnMovementPerformed(InputAction.CallbackContext value)
    {
        var vector2Value = value.ReadValue<Vector2>();
        MovementAction?.Invoke(vector2Value);
    }
    private void OnMovementCanceled(InputAction.CallbackContext context)
    {
        MovementAction?.Invoke(Vector2.zero);
    }
    private void OnJumpPreformed(InputAction.CallbackContext value)
    {
        JumpAction?.Invoke();
    }
    private void OnLookPerformed(InputAction.CallbackContext context)
    {
        bool isPointer = context.control.device is Pointer;
        LookAction?.Invoke(context.ReadValue<Vector2>(), isPointer);
    }
    private void OnFireActionPerformed(InputAction.CallbackContext context)
    {
        FireAction?.Invoke(true);
    }

    private void OnFireActionCanceled(InputAction.CallbackContext context)
    {
        FireAction?.Invoke(false);
    }
}
public struct FrameInput
{
    public Vector2 Move;
    public bool Jump;
}
