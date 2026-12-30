using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance;

    [SerializeField] private float _jumpStrength = 7f;
    [SerializeField] private Transform _feetTransform;
    [SerializeField] private Vector2 _groundCheck;
    [SerializeField] private LayerMask _groundLayer;
    [SerializeField] private float _extraGravity = 700f;
    [SerializeField] private float _gravityDelay;

    private float _timeInAir;

    private bool _jumpRequested;
    private Vector2 _moveInput;
    private bool _doubleJumpAvailable;

    private Vector2 _mouseScreenPos;
    private Vector2 _gamepadAimDir = Vector2.right;
    private bool _isUsingPointer = true;

    private Locomotion locomotion;
    private Rigidbody2D _rigidBody;

    public static Action OnPlayerJump;

    public void Awake() {
        if (Instance == null) { Instance = this; }

        _rigidBody = GetComponent<Rigidbody2D>();
        locomotion = GetComponent<Locomotion>();
    }
    private void OnEnable()
    {
        PlayerInput.MovementAction += HandleMovementInput;
        PlayerInput.JumpAction += OnJumpInput;
        PlayerInput.LookAction += HandleLookInput;
    }

    private void OnDisable()
    {
        PlayerInput.MovementAction -= HandleMovementInput;
        PlayerInput.JumpAction -= OnJumpInput;
        PlayerInput.LookAction -= HandleLookInput;
    }

    private void HandleMovementInput(Vector2 input)
    {
        _moveInput = input;
    }
   
    private void Update()
    {
        HandleSpriteFlip();
        Movement();
        CheckGravity();
    }
    private void FixedUpdate()
    {
        HandleJump();
        ExtraGravity();
    }

    private void OnJumpInput()
    {
        _jumpRequested = true;
    }
    public bool IsFacingRight()
    {
        return transform.eulerAngles.y == 0;
    }


    private void Movement() {

        locomotion.SetCurrentDirection(_moveInput.x);
    }

    private void HandleJump()
    {
        if (!_jumpRequested) return;

        if (CheckGrounded())
        {
            _doubleJumpAvailable = true;
            ApplyJumpForce();
        }
        else if (_doubleJumpAvailable)
        {
            _doubleJumpAvailable = false;
            ApplyJumpForce();
        }

        _jumpRequested = false;
    }

    private void ApplyJumpForce()
    {
        _rigidBody.linearVelocity = Vector2.zero;
        _timeInAir = 0;
        _rigidBody.AddForce(Vector2.up * _jumpStrength, ForceMode2D.Impulse);
        OnPlayerJump?.Invoke();
    }
    private void HandleLookInput(Vector2 lookValue, bool isPointer)
    {
        _isUsingPointer = isPointer;

        if (isPointer)
        {
            _mouseScreenPos = lookValue;
        }
        else if (lookValue.sqrMagnitude > 0.01f)
        {
            // Only update when the stick is pushed so releasing it keeps your facing direction
            _gamepadAimDir = lookValue;
        }
    }
    private void HandleSpriteFlip()
    {
        float aimX;

        if (_isUsingPointer)
        {
            Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(_mouseScreenPos);
            aimX = mouseWorldPos.x - transform.position.x;
        }
        else
        {
            aimX = _gamepadAimDir.x;
        }

        if (Mathf.Abs(aimX) > 0.01f)
        {
            transform.eulerAngles = aimX < 0f
                ? new Vector3(0f, -180f, 0f)
                : new Vector3(0f, 0f, 0f);
        }
    } 

    private bool CheckGrounded()
    {
        Collider2D isGrounded = Physics2D.OverlapBox(_feetTransform.position, _groundCheck, 0f, _groundLayer);
        return isGrounded;
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(_feetTransform.position, _groundCheck);
    }
    private void CheckGravity()
    {
        if (!CheckGrounded())
        {
            _timeInAir += Time.deltaTime;
        }
        else
        {
            _timeInAir = 0;
        }
    }

    private void ExtraGravity()
    {
        if (_timeInAir > _gravityDelay)
        {
            _rigidBody.AddForce(new Vector2(0, _extraGravity * Time.deltaTime * -1));
        }
    }
}
