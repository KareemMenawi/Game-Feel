using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    public FrameInput FrameInput {get; private set;}
    private InputSystem_Actions _playerInputActions;
    private InputAction _move;
    private InputAction _jump;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _playerInputActions = new();
        _jump = _playerInputActions.Player.Jump;
        _move = _playerInputActions.Player.Move;
    }
    private void Update()
    {
        FrameInput = GatherInput();
    }

   
    private void OnEnable()
    {
        _playerInputActions.Enable();
    }
    private void OnDisable()
    {
        _playerInputActions.Disable();
    }
    private FrameInput GatherInput()
    {
        return new FrameInput
        {
            Move = _move.ReadValue<Vector2>(), Jump = _jump.WasPressedThisFrame(),
        };
    }
}
public struct FrameInput
{
    public Vector2 Move;
    public bool Jump;
}
