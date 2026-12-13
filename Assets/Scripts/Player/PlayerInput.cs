using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    public FrameInput FrameInput { get; private set; }
    private InputSystem_Actions _playerInputActions;
    private InputAction _move;
    private InputAction _jump;
    public static event Action<Vector2> MovementAction;
    public static event Action JumpAction;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        _playerInputActions = new();
        //_jump = _playerInputActions.Player.Jump;
        //_move = _playerInputActions.Player.Move;
    }
    //private void Update()
    //{
    //    FrameInput = GatherInput();
    //}


    private void OnEnable()
    {
        _playerInputActions.Enable();
        _playerInputActions.Player.Move.performed += OnMovementPerformed;
        _playerInputActions.Player.Move.canceled += OnMovementCanceled;
        _playerInputActions.Player.Jump.performed += OnJumpPreformed;

    }
    private void OnDisable()
    {
        _playerInputActions.Disable();
        _playerInputActions.Player.Move.performed -= OnMovementPerformed;
        _playerInputActions.Player.Move.canceled -= OnMovementCanceled;
        _playerInputActions.Player.Jump.performed -= OnJumpPreformed;

    }
    //private FrameInput GatherInput()
    //{
    //    return new FrameInput
    //    {
    //        Move = _move.ReadValue<Vector2>(),
    //        Jump = _jump.WasPressedThisFrame(),
    //    };
    //}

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
}
public struct FrameInput
{
    public Vector2 Move;
    public bool Jump;
}
