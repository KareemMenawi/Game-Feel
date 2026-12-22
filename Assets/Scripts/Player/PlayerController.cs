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

    private readonly bool _isGrounded = false;
    private bool _jumpRequested;
    private Vector2 _moveInput;
    private bool _doubleJumpAvailable;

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
    }

    private void OnDisable()
    {
        PlayerInput.MovementAction -= HandleMovementInput;
        PlayerInput.JumpAction -= OnJumpInput;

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

    private void HandleSpriteFlip()
    {
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        if (mousePosition.x < transform.position.x)
        {
            transform.eulerAngles = new Vector3(0f, -180f, 0f);
        }
        else
        {
            transform.eulerAngles = new Vector3(0f, 0f, 0f);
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
