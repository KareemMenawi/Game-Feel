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


    private readonly bool _isGrounded = false;
    private bool _jumpRequested;
    private Vector2 _moveInput;

    private Locomotion locomotion;
    private Rigidbody2D _rigidBody;

    public void Awake() {
        if (Instance == null) { Instance = this; }

        _rigidBody = GetComponent<Rigidbody2D>();
        locomotion = GetComponent<Locomotion>();
    }
    private void OnEnable()
    {
        PlayerInput.MovementAction += HandleMovementInput;
        //PlayerInput.JumpAction += Jump;
        PlayerInput.JumpAction += OnJumpInput;
    }

    private void OnDisable()
    {
        PlayerInput.MovementAction -= HandleMovementInput;
        // PlayerInput.JumpAction -= Jump;
        PlayerInput.JumpAction -= OnJumpInput;

    }

    private void HandleMovementInput(Vector2 input)
    {
        _moveInput = input;
    }
   
    private void Update()
    {
       // GatherInput();
        Jump();
        HandleSpriteFlip();
        Movement();
    }


    private void OnJumpInput()
    {
        _jumpRequested = true;
    }
    public bool IsFacingRight()
    {
        return transform.eulerAngles.y == 0;
    }

    //private void GatherInput()
    //{
    //    _movement = new Vector2(_moveInput.x * _moveSpeed, _rigidBody.linearVelocityY);
    //}

    private void Movement() {

        locomotion.SetCurrentDirection(_moveInput.x);
    }

    private void Jump()
    {
        if (_jumpRequested && CheckGrounded())
        {
            _rigidBody.AddForce(Vector2.up * _jumpStrength, ForceMode2D.Impulse);
        }

        // Reset every physics step so a mid-air press doesn't fire automatically upon landing
        _jumpRequested = false;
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
}
